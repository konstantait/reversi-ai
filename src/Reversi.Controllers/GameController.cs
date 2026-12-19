using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Reversi.AI;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Controllers
{
    /// <summary>
    /// Controller of the game against the computer: moves, forced passes, undo and redo on two snapshot stacks (Memento),
    /// saving and loading, the hint, the analysis and the model. Works with the view through <see cref="IGameView"/>.
    /// The moves of the computer, the hint and the analysis are calculated in a background task; at most one request
    /// is current. A request remembers the version of the game, and its result is applied only while the request is
    /// current and the version is the same; otherwise it is dropped without a message.
    /// An action that is not available is ignored.
    /// </summary>
    public sealed class GameController
    {
        /// <summary>
        /// Search depth of the hint and the analysis.
        /// </summary>
        public const int AnalysisDepth = 4;

        private static readonly Move[] NoMoves = new Move[0];

        private readonly object sync = new object();
        private readonly IGameView view;
        private readonly Func<GameLevel, PlayerColor, Player> opponentFactory;
        private readonly Func<IEvaluator> analysisEvaluatorFactory;
        private readonly SynchronizationContext context;

        private volatile bool closed;
        private Game game;
        private SnapshotStack redo = new SnapshotStack();
        private int version;
        private PlayerColor humanColor;
        private Player opponent;
        private IEvaluator analysisEvaluator;
        private Move? lastMove;
        private PlayerColor? passedSide;
        private GameViewState state;
        private Request request;
        private Task currentOperation = Task.CompletedTask;

        /// <summary>
        /// Creates a controller whose opponents and analysis use the model that is active in ModelRegistry
        /// at the start of the game.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="view"/> is null.</exception>
        public GameController(IGameView view)
            : this(view,
                (level, color) => level.CreatePlayer(color, ModelRegistry.Instance.CreateEvaluator()),
                () => ModelRegistry.Instance.CreateEvaluator())
        {
        }

        /// <summary>
        /// Creates a controller with the given factories of the opponent and of the analysis evaluator; each is called
        /// once per game. The current SynchronizationContext, if any, receives the results of the calculations;
        /// otherwise they are applied in the background task. The view is not called.
        /// </summary>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        public GameController(IGameView view, Func<GameLevel, PlayerColor, Player> opponentFactory,
            Func<IEvaluator> analysisEvaluatorFactory)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (opponentFactory == null)
            {
                throw new ArgumentNullException(nameof(opponentFactory));
            }

            if (analysisEvaluatorFactory == null)
            {
                throw new ArgumentNullException(nameof(analysisEvaluatorFactory));
            }

            this.view = view;
            this.opponentFactory = opponentFactory;
            this.analysisEvaluatorFactory = analysisEvaluatorFactory;
            context = SynchronizationContext.Current;
        }

        private enum RequestKind
        {
            ComputerMove,
            Hint,
            Analysis,
        }

        /// <summary>
        /// Gets the current state with empty Flips; null before the first game.
        /// </summary>
        public GameViewState State
        {
            get
            {
                lock (sync)
                {
                    return state;
                }
            }
        }

        /// <summary>
        /// Gets a copy of the history of the game: depth 0 is the current position; null before the first game.
        /// </summary>
        public SnapshotStack History
        {
            get
            {
                lock (sync)
                {
                    return game?.History;
                }
            }
        }

        /// <summary>
        /// Gets the task of the last started calculation together with the delivery of its result: with a context, up to
        /// the Post; without one, up to the last call of the view. The task never fails. Completed before the first one.
        /// </summary>
        public Task CurrentOperation
        {
            get
            {
                lock (sync)
                {
                    return currentOperation;
                }
            }
        }

        /// <summary>
        /// Starts a new game with a new opponent of the level and the active model.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="level"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public void NewGame(PlayerColor humanColor, GameLevel level)
        {
            if (closed)
            {
                return;
            }

            CheckSettings(humanColor, level);
            StartGame(new Game(), humanColor, opponentFactory(level, Rules.Opponent(humanColor)), analysisEvaluatorFactory());
        }

        /// <summary>
        /// Makes a move of the human, cancels a running hint or analysis and starts the calculation of the computer.
        /// A move that is not valid or not in the turn of the human is ignored.
        /// </summary>
        public void MakeMove(Move move)
        {
            GameViewState shown;
            Request started;
            lock (sync)
            {
                if (!IsHumanTurn() || !Rules.IsValidMove(game.Board, humanColor, move))
                {
                    return;
                }

                CancelRequest();
                Move[] flips = ApplyMove(move);
                started = Settle();
                shown = Refresh(flips);
            }

            Show(shown, started);
        }

        /// <summary>
        /// Returns to the previous position in which the human has a choice, also during the calculation of the computer,
        /// after its error and after the end of the game.
        /// </summary>
        public void Undo()
        {
            GameViewState shown;
            lock (sync)
            {
                if (closed || game == null || !CanUndo())
                {
                    return;
                }

                CancelRequest();
                SnapshotStack history = game.History;
                do
                {
                    _ = history > redo;
                }
                while (!IsChoice(history.Peek));

                ReplaceGame(new Game(history));
                shown = Refresh(NoMoves);
            }

            Show(shown, null);
        }

        /// <summary>
        /// Returns the transitions taken by one undo: up to the next position in which the human has a choice, or all
        /// the rest. When the computer is to move then, its calculation starts.
        /// </summary>
        public void Redo()
        {
            GameViewState shown;
            Request started;
            lock (sync)
            {
                if (closed || game == null || redo.Count == 0)
                {
                    return;
                }

                CancelRequest();
                SnapshotStack history = game.History;
                do
                {
                    _ = redo > history;
                }
                while (redo.Count > 0 && !IsChoice(history.Peek));

                ReplaceGame(new Game(history));
                started = Settle();
                shown = Refresh(NoMoves);
            }

            Show(shown, started);
        }

        /// <summary>
        /// Starts the calculation of the best move of the human; available when the human is to move and nothing
        /// is being calculated.
        /// </summary>
        public void RequestHint()
        {
            RequestScores(RequestKind.Hint);
        }

        /// <summary>
        /// Starts the calculation of the values of all valid moves of the human; available as <see cref="RequestHint"/>.
        /// </summary>
        public void RequestAnalysis()
        {
            RequestScores(RequestKind.Analysis);
        }

        /// <summary>
        /// Writes the history to the file in the format of SnapshotStack.Write, UTF-8 without a byte order mark;
        /// an error is shown. A running calculation is not interrupted.
        /// </summary>
        public void SaveGame(string path)
        {
            SnapshotStack history = History;
            if (closed || history == null)
            {
                return;
            }

            try
            {
                using (var writer = new StringWriter(CultureInfo.InvariantCulture))
                {
                    history.Write(writer);
                    File.WriteAllText(path, writer.ToString(), new UTF8Encoding(false));
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// Loads the history from the file and continues the game with a new opponent of the level and the active model.
        /// The first position of the history must have number 1; its board may be any.
        /// Any error of the file, its format or its transitions is shown; the current game, its redo stack and
        /// the running calculation stay.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="level"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public void LoadGame(string path, PlayerColor humanColor, GameLevel level)
        {
            if (closed)
            {
                return;
            }

            CheckSettings(humanColor, level);
            Game loaded;
            Player newOpponent;
            IEvaluator newEvaluator;
            try
            {
                using (StreamReader reader = File.OpenText(path))
                {
                    loaded = new Game(SnapshotStack.Read(reader));
                }

                int firstNumber = ((GameSnapshot[])loaded.History)[0].MoveNumber;
                if (firstNumber != 1)
                {
                    throw new FormatException(string.Format(CultureInfo.InvariantCulture,
                        "The first position of the game must have number 1, not {0}.", firstNumber));
                }

                newOpponent = opponentFactory(level, Rules.Opponent(humanColor));
                newEvaluator = analysisEvaluatorFactory();
            }
            catch (Exception ex)
            {
                ShowError(ex);
                return;
            }

            StartGame(loaded, humanColor, newOpponent, newEvaluator);
        }

        /// <summary>
        /// Makes the weights of the file the active model of ModelRegistry and returns true; on an error shows it and
        /// returns false, and the previous model stays. The current game keeps its model until the next game.
        /// </summary>
        public bool LoadModel(string path)
        {
            if (closed)
            {
                return false;
            }

            try
            {
                ModelRegistry.Instance.Load(path);
                return true;
            }
            catch (Exception ex)
            {
                ShowError(ex);
                return false;
            }
        }

        /// <summary>
        /// Cancels the running calculation; afterwards the view is not called and every method does nothing.
        /// </summary>
        public void Close()
        {
            lock (sync)
            {
                closed = true;
                CancelRequest();
                if (game != null)
                {
                    Refresh(NoMoves);
                }
            }
        }

        private static void CheckSettings(PlayerColor humanColor, GameLevel level)
        {
            if (humanColor != PlayerColor.Black && humanColor != PlayerColor.White)
            {
                throw new ArgumentException("The colour must be Black or White.", nameof(humanColor));
            }

            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }
        }

        // Calculates the result or the error of the request in the background task.
        private static void Calculate(Request current)
        {
            try
            {
                current.Token.ThrowIfCancellationRequested();
                if (current.Kind == RequestKind.ComputerMove)
                {
                    current.Move = current.Opponent.ChooseMove(current.Board, current.Token);
                    return;
                }

                current.Scores = MoveAnalyzer.Analyze(current.Board, current.Side, current.Evaluator, AnalysisDepth, current.Token);
                if (current.Kind == RequestKind.Hint)
                {
                    current.Move = MoveAnalyzer.GetBest(current.Scores, current.Side).Move;
                }
            }
            catch (Exception ex)
            {
                current.Error = ex;
            }
        }

        // Replaces the game, its settings and its redo stack, makes a forced pass and starts the computer if it is to move.
        private void StartGame(Game next, PlayerColor color, Player newOpponent, IEvaluator newEvaluator)
        {
            GameViewState shown;
            Request started;
            lock (sync)
            {
                if (closed)
                {
                    return;
                }

                CancelRequest();
                humanColor = color;
                opponent = newOpponent;
                analysisEvaluator = newEvaluator;
                redo = new SnapshotStack();
                ReplaceGame(next);
                started = Settle();
                shown = Refresh(NoMoves);
            }

            Show(shown, started);
        }

        private void RequestScores(RequestKind kind)
        {
            GameViewState shown;
            Request started;
            lock (sync)
            {
                if (!IsHumanTurn() || request != null)
                {
                    return;
                }

                started = CreateRequest(kind);
                shown = Refresh(NoMoves);
            }

            Show(shown, started);
        }

        // The methods below up to Show are called under the lock.

        // Makes the game current: a new version without a last move and a note about a pass; the redo stack is kept.
        private void ReplaceGame(Game next)
        {
            if (game != null)
            {
                game.Changed -= OnGameChanged;
            }

            game = next;
            game.Changed += OnGameChanged;
            version++;
            lastMove = null;
            passedSide = null;
        }

        // Subscriber of Game.Changed: every move and pass makes a new version and clears the redo stack.
        private void OnGameChanged(object sender, EventArgs e)
        {
            version++;
            redo = new SnapshotStack();
        }

        // Makes a move of the side to move and returns the flipped discs; a move that is not valid throws and changes nothing.
        private Move[] ApplyMove(Move move)
        {
            Move[] flips = Rules.GetFlips(game.Board, game.SideToMove, move);
            game.MakeMove(move);
            lastMove = move;
            passedSide = null;
            return flips;
        }

        // Brings the game to the next decision: makes a forced pass, after which the other side always has a move,
        // and creates a request when the computer is to move.
        private Request Settle()
        {
            if (game.MustPass)
            {
                PlayerColor side = game.SideToMove;
                game.Pass();
                passedSide = side;
            }

            return game.IsOver || game.SideToMove == humanColor ? null : CreateRequest(RequestKind.ComputerMove);
        }

        // Makes a new request current; its calculation starts in Show, after the view has got the state.
        private Request CreateRequest(RequestKind kind)
        {
            request = new Request(kind, version, game.Board, game.SideToMove, opponent, analysisEvaluator);
            currentOperation = request.Completion.Task;
            return request;
        }

        // The current request, if any, stops being current at once; its calculation ends later by itself.
        private void CancelRequest()
        {
            if (request != null)
            {
                request.Cancel();
                request = null;
            }
        }

        private bool IsHumanTurn()
        {
            return !closed && game != null && !game.IsOver && game.SideToMove == humanColor;
        }

        // Choice of the human: the human is to move and has a valid move.
        private bool IsChoice(GameSnapshot snapshot)
        {
            return snapshot.SideToMove == (sbyte)humanColor && Rules.HasValidMove(Board.FromSnapshot(snapshot), humanColor);
        }

        private bool CanUndo()
        {
            var snapshots = (GameSnapshot[])game.History;
            for (int index = snapshots.Length - 2; index >= 0; index--)
            {
                if (IsChoice(snapshots[index]))
                {
                    return true;
                }
            }

            return false;
        }

        // Updates the state and returns the one for the view: the same state, or its copy with the flips of the move just made.
        private GameViewState Refresh(Move[] flips)
        {
            state = CreateState(NoMoves);
            return flips.Length == 0 ? state : CreateState(flips);
        }

        private GameViewState CreateState(Move[] flips)
        {
            bool isOver = game.IsOver;
            bool isHumanTurn = !isOver && game.SideToMove == humanColor;
            return new GameViewState(game.Board, game.SideToMove, humanColor, game.MoveNumber,
                isHumanTurn ? game.GetValidMoves() : NoMoves, lastMove, flips, isOver, request != null, CanUndo(),
                redo.Count > 0, isHumanTurn && request == null, DescribeStatus(isOver, isHumanTurn));
        }

        private string DescribeStatus(bool isOver, bool isHumanTurn)
        {
            string note = passedSide.HasValue ? passedSide.Value + " passes. " : string.Empty;
            if (isOver)
            {
                return note + DescribeResult();
            }

            if (isHumanTurn)
            {
                return note + (request != null ? "Analyzing..." : "Your move (" + humanColor + ")");
            }

            return note + "Computer (" + game.SideToMove + ")" + (request != null ? " is thinking..." : " to move");
        }

        private string DescribeResult()
        {
            Board board = game.Board;
            PlayerColor? winner = Rules.GetWinner(board);
            return string.Format(CultureInfo.InvariantCulture, "Game over: {0} {1}:{2}",
                winner.HasValue ? winner.Value + " wins" : "draw", board.Count(PlayerColor.Black), board.Count(PlayerColor.White));
        }

        // Shows the state and only then starts the calculation, so its result never comes to the view before the state.
        private void Show(GameViewState shown, Request started)
        {
            try
            {
                if (!closed)
                {
                    view.ShowState(shown);
                }
            }
            finally
            {
                if (started != null)
                {
                    Task.Run(() => Run(started));
                }
            }
        }

        private void ShowError(Exception exception)
        {
            if (!closed)
            {
                view.ShowError(exception.GetType().Name + ": " + exception.Message);
            }
        }

        // Background task of a request: calculates, releases the cancellation source and hands the result over
        // to the context, or applies it here without one. An exception of the view or the context has nowhere to go.
        private void Run(Request finished)
        {
            Calculate(finished);
            lock (sync)
            {
                finished.Release();
            }

            try
            {
                if (context == null)
                {
                    Apply(finished);
                }
                else
                {
                    context.Post(unused => Apply(finished), null);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                finished.Completion.SetResult(true);
            }
        }

        // Applies the result or the error of the request if it is still current; otherwise drops it.
        // The version, not MoveNumber, tells the positions apart: undo and redo restore MoveNumber.
        private void Apply(Request finished)
        {
            GameViewState shown;
            GameViewState applied;
            Request started = null;
            Exception error = finished.Error;
            lock (sync)
            {
                if (closed || request != finished || version != finished.Version)
                {
                    return;
                }

                request = null;
                Move[] flips = NoMoves;
                if (error == null && finished.Kind == RequestKind.ComputerMove)
                {
                    try
                    {
                        flips = ApplyMove(finished.Move);
                        started = Settle();
                    }
                    catch (ArgumentException ex)
                    {
                        // The opponent returned a move that is not valid; the game is not changed.
                        error = ex;
                    }
                }

                shown = Refresh(flips);
                applied = state;
            }

            Show(shown, started);

            // The view may have changed the game from ShowState; the rest belongs to the old position then.
            if (closed || !ReferenceEquals(applied, State))
            {
                return;
            }

            if (error != null)
            {
                ShowError(error);
            }
            else if (finished.Kind == RequestKind.Hint)
            {
                view.ShowHint(finished.Move);
            }
            else if (finished.Kind == RequestKind.Analysis)
            {
                view.ShowAnalysis(finished.Scores);
            }
        }

        // Request of a background calculation: the position at its start, the cancellation and the result.
        private sealed class Request
        {
            private readonly CancellationTokenSource source = new CancellationTokenSource();
            private bool released;

            public Request(RequestKind kind, int version, Board board, PlayerColor side, Player opponent, IEvaluator evaluator)
            {
                Kind = kind;
                Version = version;
                Board = board;
                Side = side;
                Opponent = opponent;
                Evaluator = evaluator;
                Token = source.Token;
            }

            public RequestKind Kind { get; }

            public int Version { get; }

            public Board Board { get; }

            public PlayerColor Side { get; }

            public Player Opponent { get; }

            public IEvaluator Evaluator { get; }

            public CancellationToken Token { get; }

            // Completed after the result is handed over.
            public TaskCompletionSource<bool> Completion { get; } =
                new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            public Move Move { get; set; }

            public MoveScore[] Scores { get; set; }

            public Exception Error { get; set; }

            // Cancels the calculation unless it has ended; called under the lock of the controller, as Release.
            public void Cancel()
            {
                if (!released)
                {
                    source.Cancel();
                }
            }

            public void Release()
            {
                released = true;
                source.Dispose();
            }
        }
    }
}
