using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Controllers
{
    /// <summary>
    /// Controller of the trainer: training with control matches, matches of chosen opponents, the weights file and
    /// the replay of the last games. Works with the view through <see cref="ITrainerView"/>; the availability of
    /// actions depends on <see cref="TrainerMode"/>. Training and matches run in a background task.
    /// After every completed training game its weights become the active model and the game becomes the last training
    /// game for the replay; the view gets the progress only every N games and after the last one.
    /// A pause takes effect between finished training games: after the game that is being played and, when that game
    /// completes a control interval, after its control point; the cancellation token is cancelled only by
    /// <see cref="Stop"/> and <see cref="Close"/>. During a match the progress is shown after every
    /// max(1, games / 100)-th game and after the last one.
    /// </summary>
    public sealed class TrainerController
    {
        /// <summary>
        /// Search depth of LearnedPlayer in the control matches.
        /// </summary>
        public const int ControlDepth = 1;

        private const int OpponentRandom = 0;
        private const int OpponentGreedy = 1;
        private const int OpponentAlphaBeta = 2;
        private const int MaxDepth = 6;

        private static readonly string[] OpponentNames = { "Random", "Greedy", "AlphaBeta", "Learned" };

        private readonly object sync = new object();
        private readonly ITrainerView view;
        private readonly ReplayController replay;
        private readonly Func<int, Random> trainingRandom;
        private readonly SynchronizationContext context;
        private readonly List<int> curveGames = new List<int>();
        private readonly List<double> curveRandom = new List<double>();
        private readonly List<double> curveGreedy = new List<double>();

        private volatile bool closed;
        private TrainerMode mode = TrainerMode.Idle;
        private int gamesPlayed;
        private bool pauseRequested;
        private bool stopRequested;
        private TdTrainer trainer;
        private CancellationTokenSource cancellation;
        private Move?[] lastTrainingGame = new Move?[0];
        private Move?[] lastMatchGame = new Move?[0];

        /// <summary>
        /// Creates a controller whose training generator is new Random(seed).
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="view"/> or <paramref name="replay"/> is null.</exception>
        public TrainerController(ITrainerView view, ReplayController replay)
            : this(view, replay, seed => new Random(seed))
        {
        }

        /// <summary>
        /// Creates a controller with the given factory of the training generator by seed. The current
        /// SynchronizationContext, if any, receives every call of the view; otherwise the view is called directly.
        /// </summary>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        public TrainerController(ITrainerView view, ReplayController replay, Func<int, Random> trainingRandom)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (replay == null)
            {
                throw new ArgumentNullException(nameof(replay));
            }

            if (trainingRandom == null)
            {
                throw new ArgumentNullException(nameof(trainingRandom));
            }

            this.view = view;
            this.replay = replay;
            this.trainingRandom = trainingRandom;
            context = SynchronizationContext.Current;
        }

        /// <summary>
        /// Gets the current mode.
        /// </summary>
        public TrainerMode Mode
        {
            get
            {
                lock (sync)
                {
                    return mode;
                }
            }
        }

        /// <summary>
        /// Gets the number of games of the current or the last training.
        /// </summary>
        public int GamesPlayed
        {
            get
            {
                lock (sync)
                {
                    return gamesPlayed;
                }
            }
        }

        /// <summary>
        /// Gets a new array of the opponent names: "Random", "Greedy", "AlphaBeta", "Learned".
        /// </summary>
        public string[] Opponents
        {
            get { return (string[])OpponentNames.Clone(); }
        }

        /// <summary>
        /// Returns true when the action is available in the mode.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The mode or the action is unknown.</exception>
        public static bool IsAvailable(TrainerMode mode, TrainerAction action)
        {
            if (mode != TrainerMode.Idle && mode != TrainerMode.Training && mode != TrainerMode.Paused && mode != TrainerMode.Match)
            {
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown mode.");
            }

            switch (action)
            {
                case TrainerAction.StartTraining:
                case TrainerAction.StartMatch:
                case TrainerAction.Load:
                    return mode == TrainerMode.Idle;
                case TrainerAction.Pause:
                    return mode == TrainerMode.Training;
                case TrainerAction.Resume:
                    return mode == TrainerMode.Paused;
                case TrainerAction.Stop:
                    return mode != TrainerMode.Idle;
                case TrainerAction.Save:
                    return mode == TrainerMode.Idle || mode == TrainerMode.Paused;
                case TrainerAction.Replay:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown action.");
            }
        }

        /// <summary>
        /// Starts a new training from zero weights in the background. A wrong configuration is shown as an error,
        /// and the mode does not change. Otherwise the view gets ShowMode(Training), then ShowProgress(0, games) and
        /// an empty learning curve. The task completes when the training stops and never fails.
        /// </summary>
        public Task StartTraining(int games, double alphaStart, double alphaEnd, double epsilonStart, double epsilonEnd,
            int controlInterval, int controlGames, double heuristicScale, int seed)
        {
            if (!IsAvailableNow(TrainerAction.StartTraining))
            {
                return Task.CompletedTask;
            }

            ExperimentConfig config;
            try
            {
                config = new ExperimentConfig(games, alphaStart, alphaEnd, epsilonStart, epsilonEnd,
                    controlInterval, controlGames, heuristicScale, seed);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                ShowError(ex);
                return Task.CompletedTask;
            }

            ModelRegistry.Instance.SetConfig(config);
            var newTrainer = new TdTrainer(config, trainingRandom(config.Seed));
            newTrainer.GameCompleted += OnTrainingGameCompleted;
            lock (sync)
            {
                curveGames.Clear();
                curveRandom.Clear();
                curveGreedy.Clear();
            }

            Publish(newTrainer);
            CancellationTokenSource source;
            lock (sync)
            {
                trainer = newTrainer;
                gamesPlayed = 0;
                pauseRequested = false;
                mode = TrainerMode.Training;
                source = Renew();
            }

            ShowMode(TrainerMode.Training);
            ShowProgress(0, config.Games);
            Notify(target => target.ShowLearningCurve(new int[0], new double[0], new double[0]));
            return RunInBackground(() => Train(newTrainer, source.Token), source);
        }

        /// <summary>
        /// Requests a pause of the training (Training only): the game being played and, when it completes a control
        /// interval, its control point are finished first; nothing is cancelled. After <see cref="Stop"/> of the running
        /// training the request is ignored.
        /// </summary>
        public void Pause()
        {
            lock (sync)
            {
                if (closed || stopRequested || !IsAvailable(mode, TrainerAction.Pause))
                {
                    return;
                }

                pauseRequested = true;
            }
        }

        /// <summary>
        /// Continues the paused training with the same trainer (Paused only). The task completes when the training stops.
        /// </summary>
        public Task Resume()
        {
            TdTrainer current;
            CancellationTokenSource source;
            lock (sync)
            {
                if (closed || !IsAvailable(mode, TrainerAction.Resume))
                {
                    return Task.CompletedTask;
                }

                current = trainer;
                pauseRequested = false;
                mode = TrainerMode.Training;
                source = Renew();
            }

            ShowMode(TrainerMode.Training);
            return RunInBackground(() => Train(current, source.Token), source);
        }

        /// <summary>
        /// Stops the training or the match: a running operation is cancelled and ends in Idle, a later
        /// <see cref="Pause"/> of it is ignored; a paused training is dropped at once.
        /// </summary>
        public void Stop()
        {
            lock (sync)
            {
                if (closed || !IsAvailable(mode, TrainerAction.Stop))
                {
                    return;
                }

                pauseRequested = false;
                if (mode != TrainerMode.Paused)
                {
                    stopRequested = true;
                    cancellation?.Cancel();
                    return;
                }

                trainer = null;
                mode = TrainerMode.Idle;
            }

            ShowMode(TrainerMode.Idle);
        }

        /// <summary>
        /// Starts a match of the opponents with the given indexes of <see cref="Opponents"/> in the background.
        /// Wrong arguments are shown as an error, and the mode does not change. Otherwise the view gets ShowMode(Match)
        /// and ShowMatchProgress(0, games). The task completes when the match stops and never fails.
        /// </summary>
        public Task StartMatch(int first, int second, int depth, int games, int seed)
        {
            if (!IsAvailableNow(TrainerAction.StartMatch))
            {
                return Task.CompletedTask;
            }

            ArgumentOutOfRangeException error = CheckMatch(first, second, depth, games);
            if (error != null)
            {
                ShowError(error);
                return Task.CompletedTask;
            }

            var runner = new MatchRunner(
                CreateOpponent(first, depth, unchecked(seed + 1)),
                CreateOpponent(second, depth, unchecked(seed + 2)),
                new Random(seed));
            CancellationTokenSource source;
            lock (sync)
            {
                mode = TrainerMode.Match;
                source = Renew();
            }

            ShowMode(TrainerMode.Match);
            ShowMatchProgress(0, games);
            return RunInBackground(() => PlayMatch(runner, games, source.Token), source);
        }

        /// <summary>
        /// Saves the active model to the file; an error is shown (Idle and Paused only).
        /// </summary>
        public void SaveWeights(string path)
        {
            if (!IsAvailableNow(TrainerAction.Save))
            {
                return;
            }

            try
            {
                ModelRegistry.Instance.Save(path);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// Loads the active model from the file; an error is shown, and the model stays (Idle only).
        /// </summary>
        public void LoadWeights(string path)
        {
            if (!IsAvailableNow(TrainerAction.Load))
            {
                return;
            }

            try
            {
                ModelRegistry.Instance.Load(path);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// Loads the last completed training game into the replay; before the first one, an empty game.
        /// </summary>
        public void ShowLastTrainingGame()
        {
            Move?[] game;
            lock (sync)
            {
                if (closed)
                {
                    return;
                }

                game = lastTrainingGame;
            }

            replay.Load(game);
        }

        /// <summary>
        /// Loads the last game of the last match into the replay; before the first match, an empty game.
        /// </summary>
        public void ShowLastMatchGame()
        {
            Move?[] game;
            lock (sync)
            {
                if (closed)
                {
                    return;
                }

                game = lastMatchGame;
            }

            replay.Load(game);
        }

        /// <summary>
        /// Cancels any operation and switches to Idle; afterwards the view is not called and every method does nothing.
        /// </summary>
        public void Close()
        {
            lock (sync)
            {
                closed = true;
                cancellation?.Cancel();
                trainer = null;
                mode = TrainerMode.Idle;
            }
        }

        private static ArgumentOutOfRangeException CheckMatch(int first, int second, int depth, int games)
        {
            if (first < 0 || first >= OpponentNames.Length)
            {
                return new ArgumentOutOfRangeException(nameof(first), first, "The opponent index must be from 0 to 3.");
            }

            if (second < 0 || second >= OpponentNames.Length)
            {
                return new ArgumentOutOfRangeException(nameof(second), second, "The opponent index must be from 0 to 3.");
            }

            if (depth < 1 || depth > MaxDepth)
            {
                return new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must be from 1 to 6.");
            }

            if (games < 1)
            {
                return new ArgumentOutOfRangeException(nameof(games), games, "The number of games must be at least 1.");
            }

            return null;
        }

        // Factory of an opponent by index; a random opponent gets one generator for the whole match,
        // a learned opponent one evaluator created now.
        private static Func<PlayerColor, Player> CreateOpponent(int index, int depth, int randomSeed)
        {
            switch (index)
            {
                case OpponentRandom:
                    var random = new Random(randomSeed);
                    return color => new RandomPlayer(color, random);
                case OpponentGreedy:
                    return color => new GreedyPlayer(color);
                case OpponentAlphaBeta:
                    var heuristic = new HeuristicEvaluator(ModelRegistry.Instance.Config.HeuristicScale);
                    return color => new AlphaBetaPlayer(color, heuristic, depth);
                default:
                    LinearEvaluator evaluator = ModelRegistry.Instance.CreateEvaluator();
                    return color => new LearnedPlayer(color, evaluator, depth);
            }
        }

        private static string Describe(Exception exception)
        {
            return exception.GetType().Name + ": " + exception.Message;
        }

        // Runs the operation in a background task that never fails: the operation reports its own errors to the view,
        // and a failure of the view while reporting has nowhere else to go. When the operation ends, its cancellation
        // source is released; Stop and Close no longer reach it.
        private Task RunInBackground(Action operation, CancellationTokenSource source)
        {
            return Task.Run(() =>
            {
                try
                {
                    operation();
                }
                catch (Exception)
                {
                }
                finally
                {
                    Release(source);
                }
            });
        }

        // Forgets the cancellation source if it is still the current one and disposes it.
        private void Release(CancellationTokenSource source)
        {
            lock (sync)
            {
                if (cancellation == source)
                {
                    cancellation = null;
                }
            }

            source.Dispose();
        }

        // Training loop of the background task: a requested pause is checked after each finished game and its control
        // point, so the run after Resume equals the run without a pause.
        private void Train(TdTrainer current, CancellationToken token)
        {
            ExperimentConfig config = current.Config;
            try
            {
                while (current.GamesPlayed < config.Games)
                {
                    current.TrainGame(token);
                    if (current.GamesPlayed % config.ControlInterval == 0)
                    {
                        RunControlPoint(current.GamesPlayed, config, token);
                    }

                    if (current.GamesPlayed < config.Games && IsPauseRequested())
                    {
                        Interrupt(current);
                        return;
                    }
                }

                if (Finish(false).HasValue)
                {
                    ShowMode(TrainerMode.Idle);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                if (closed)
                {
                    return;
                }

                Interrupt(current);
            }
            catch (Exception ex)
            {
                if (closed)
                {
                    return;
                }

                Publish(current);
                if (Finish(false).HasValue)
                {
                    ShowMode(TrainerMode.Idle);
                    ShowError(ex);
                }
            }
        }

        // Ends the training before its last game: publishes the model and the progress, then switches to Paused
        // when a pause was requested, otherwise to Idle.
        private void Interrupt(TdTrainer current)
        {
            Publish(current);
            ShowProgress(current.GamesPlayed, current.Config.Games);
            TrainerMode? next = Finish(true);
            if (next.HasValue)
            {
                ShowMode(next.Value);
            }
        }

        private bool IsPauseRequested()
        {
            lock (sync)
            {
                return pauseRequested;
            }
        }

        // Switches to Idle after an operation stopped, or to Paused when allowed and a pause was requested;
        // the trainer is kept only for Paused. Returns the new mode, or null when the controller is closed.
        private TrainerMode? Finish(bool allowPause)
        {
            lock (sync)
            {
                if (closed)
                {
                    return null;
                }

                mode = allowPause && pauseRequested ? TrainerMode.Paused : TrainerMode.Idle;
                pauseRequested = false;
                if (mode != TrainerMode.Paused)
                {
                    trainer = null;
                }

                return mode;
            }
        }

        // Subscriber of TdTrainer.GameCompleted: after every game publishes the model and the last training game, then
        // counts the game, in this order, so the weights read after GamesPlayed = k belong to game k or k + 1; every N
        // games and after the last one shows the progress.
        private void OnTrainingGameCompleted(object sender, EventArgs e)
        {
            var current = (TdTrainer)sender;
            ExperimentConfig config = current.Config;
            int games = current.GamesPlayed;
            Publish(current);
            lock (sync)
            {
                gamesPlayed = games;
            }

            if (games % config.ControlInterval == 0 || games == config.Games)
            {
                ShowProgress(games, config.Games);
            }
        }

        // Control point: LearnedPlayer of ControlDepth on the active model plays ControlGames games against Random
        // and against Greedy on the tuning seeds; the point is added to the learning curve.
        private void RunControlPoint(int games, ExperimentConfig config, CancellationToken token)
        {
            LinearEvaluator evaluator = ModelRegistry.Instance.CreateEvaluator();
            Func<PlayerColor, Player> learned = color => new LearnedPlayer(color, evaluator, ControlDepth);
            var playerRandom = new Random(unchecked(config.Seed + 2));
            MatchResult againstRandom = new MatchRunner(learned, color => new RandomPlayer(color, playerRandom),
                new Random(unchecked(config.Seed + 1))).Run(config.ControlGames, token);
            MatchResult againstGreedy = new MatchRunner(learned, color => new GreedyPlayer(color),
                new Random(unchecked(config.Seed + 1))).Run(config.ControlGames, token);

            int[] curve;
            double[] randomScores;
            double[] greedyScores;
            lock (sync)
            {
                curveGames.Add(games);
                curveRandom.Add(againstRandom.Score);
                curveGreedy.Add(againstGreedy.Score);
                curve = curveGames.ToArray();
                randomScores = curveRandom.ToArray();
                greedyScores = curveGreedy.ToArray();
            }

            Notify(target => target.ShowLearningCurve(curve, randomScores, greedyScores));
        }

        // Match of the background task; the progress is shown after every step-th game and after the last one,
        // step = max(1, games / 100), so the view gets at most about 100 updates.
        private void PlayMatch(MatchRunner runner, int games, CancellationToken token)
        {
            int step = Math.Max(1, games / 100);
            runner.GameCompleted += (sender, e) =>
            {
                int played = runner.GamesPlayed;
                if (played % step == 0 || played == games)
                {
                    ShowMatchProgress(played, games);
                }
            };
            Exception error = null;
            try
            {
                MatchResult result = runner.Run(games, token);
                lock (sync)
                {
                    lastMatchGame = result.LastGame;
                }

                Notify(target => target.ShowMatchResult(result.Wins, result.Draws, result.Losses, result.Score));
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                error = ex;
            }

            if (Finish(false).HasValue)
            {
                ShowMode(TrainerMode.Idle);
                if (error != null)
                {
                    ShowError(error);
                }
            }
        }

        // Makes the weights of the last completed game of the trainer the active model and remembers its game.
        private void Publish(TdTrainer current)
        {
            ModelRegistry.Instance.SetModel(current.Weights, current.Config.ToString());
            lock (sync)
            {
                lastTrainingGame = current.LastGame;
            }
        }

        private bool IsAvailableNow(TrainerAction action)
        {
            lock (sync)
            {
                return !closed && IsAvailable(mode, action);
            }
        }

        // Makes a new cancellation source current for a starting operation and clears the stop request; called under
        // the lock. The previous source is released by the end of its own operation.
        private CancellationTokenSource Renew()
        {
            stopRequested = false;
            cancellation = new CancellationTokenSource();
            return cancellation;
        }

        private void ShowMode(TrainerMode value)
        {
            Notify(target => target.ShowMode(value));
        }

        private void ShowProgress(int games, int totalGames)
        {
            Notify(target => target.ShowProgress(games, totalGames));
        }

        private void ShowMatchProgress(int games, int totalGames)
        {
            Notify(target => target.ShowMatchProgress(games, totalGames));
        }

        private void ShowError(Exception exception)
        {
            string message = Describe(exception);
            Notify(target => target.ShowError(message));
        }

        // Calls the view through the captured SynchronizationContext, or directly without one; never after Close,
        // including calls already posted.
        private void Notify(Action<ITrainerView> call)
        {
            if (closed)
            {
                return;
            }

            if (context == null)
            {
                call(view);
                return;
            }

            context.Post(state =>
            {
                if (!closed)
                {
                    call(view);
                }
            }, null);
        }
    }
}
