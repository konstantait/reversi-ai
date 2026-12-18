using System;
using System.Collections.Generic;
using System.Threading;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Self-play training with TD(0) and epsilon-greedy exploration; each game runs on a copy of the weights,
    /// which becomes current only when the game is completed. Publishes <see cref="GameCompleted"/> (Observer).
    /// </summary>
    public sealed class TdTrainer
    {
        private const double BlackWinValue = 2.0;
        private const double WhiteWinValue = -2.0;
        private const double DrawValue = 0.0;

        private readonly Random random;
        private ISparseVector weights;
        private Move?[] lastGame;

        /// <summary>
        /// Creates a trainer with zero weights of dimension 389, no games played and an empty last game.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="config"/> or <paramref name="random"/> is null.</exception>
        public TdTrainer(ExperimentConfig config, Random random)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            Config = config;
            this.random = random;
            weights = new SparseVector(FeatureExtractor.Dimension);
            lastGame = new Move?[0];
        }

        /// <summary>
        /// Occurs once after each completed game, when the weights, GamesPlayed and LastGame are already updated.
        /// </summary>
        public event EventHandler GameCompleted;

        /// <summary>
        /// Gets the configuration of the run.
        /// </summary>
        public ExperimentConfig Config { get; }

        /// <summary>
        /// Gets the number of completed games.
        /// </summary>
        public int GamesPlayed { get; private set; }

        /// <summary>
        /// Gets a new copy of the current weights on every call.
        /// </summary>
        public ISparseVector Weights
        {
            get { return LinearEvaluator.Copy(weights); }
        }

        /// <summary>
        /// Gets a new array with the transitions of the last completed game; null is a pass.
        /// </summary>
        public Move?[] LastGame
        {
            get { return (Move?[])lastGame.Clone(); }
        }

        /// <summary>
        /// Plays game k = GamesPlayed + 1 from the initial position with black to move, alpha AlphaAt(k) and
        /// epsilon EpsilonAt(k). On success the weights of the game become current, GamesPlayed becomes k,
        /// LastGame holds its transitions and GameCompleted is raised once. On any exception the state of the last
        /// completed game is kept, no event is raised and the exception passes through.
        /// </summary>
        /// <exception cref="InvalidOperationException">All Config.Games games are played.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        /// <exception cref="OverflowException">A numeric error in the game.</exception>
        public void TrainGame(CancellationToken cancellationToken)
        {
            if (GamesPlayed == Config.Games)
            {
                throw new InvalidOperationException("All games of the configuration are played.");
            }

            int game = GamesPlayed + 1;
            var transitions = new List<Move?>();
            ISparseVector result = PlayGame(weights, Board.CreateInitial(), PlayerColor.Black,
                Config.AlphaAt(game), Config.EpsilonAt(game), random, transitions, cancellationToken);

            weights = result;
            GamesPlayed = game;
            lastGame = transitions.ToArray();
            GameCompleted?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// TD(0) step: v = tanh(weights . features), delta = target - v, q = alpha * delta * (1 - v^2);
        /// returns the new vector weights + q * features. The arguments are not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="weights"/> or <paramref name="features"/> is null.</exception>
        /// <exception cref="ArgumentException">A dimension is not 389.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="target"/> is not finite or outside -1 to 1,
        /// or <paramref name="alpha"/> is not finite or not greater than 0.</exception>
        /// <exception cref="OverflowException">q or a coordinate of the result is not finite.</exception>
        public static ISparseVector Step(ISparseVector weights, ISparseVector features, double target, double alpha)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (features == null)
            {
                throw new ArgumentNullException(nameof(features));
            }

            if (weights.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the weights must be 389.", nameof(weights));
            }

            if (features.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the features must be 389.", nameof(features));
            }

            if (!(target >= -1.0 && target <= 1.0))
            {
                throw new ArgumentOutOfRangeException(nameof(target), target, "The target must be from -1 to 1.");
            }

            CheckAlpha(alpha);

            double value = Math.Tanh(weights.Dot(features));
            double delta = target - value;
            double factor = alpha * delta * (1.0 - value * value);
            if (double.IsNaN(factor) || double.IsInfinity(factor))
            {
                throw new OverflowException("The update factor is not finite.");
            }

            return weights.Add(features.Multiply(factor));
        }

        /// <summary>
        /// Plays one self-play game from the position to the end on a copy of the weights and returns the new weights.
        /// At a move point one NextDouble below epsilon makes the move exploratory (moves[Next(count)], no update);
        /// otherwise the move is greedy (black takes the greatest, white the least child value, the first in cell order
        /// on ties; a finished child is +2, -2 or 0) and is followed by a TD step with target z (+1, -1, 0) when the game
        /// is over and V(next position) otherwise. A pass is followed by a TD step with target V(same board, opponent)
        /// and does not use the generator. Transitions are added to <paramref name="transitions"/> when it is not null;
        /// null is a pass. Exceptions are not caught.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="weights"/>, <paramref name="start"/> or <paramref name="random"/> is null.</exception>
        /// <exception cref="ArgumentException">The dimension of the weights is not 389, or the side is neither Black nor White.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="alpha"/> is not finite or not greater than 0,
        /// or <paramref name="epsilon"/> is outside 0 to 1 or NaN.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        /// <exception cref="OverflowException">A numeric error.</exception>
        public static ISparseVector PlayGame(ISparseVector weights, Board start, PlayerColor sideToMove, double alpha,
            double epsilon, Random random, ICollection<Move?> transitions, CancellationToken cancellationToken)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (start == null)
            {
                throw new ArgumentNullException(nameof(start));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            if (weights.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the weights must be 389.", nameof(weights));
            }

            if (sideToMove != PlayerColor.Black && sideToMove != PlayerColor.White)
            {
                throw new ArgumentException("The side to move must be Black or White.", nameof(sideToMove));
            }

            CheckAlpha(alpha);
            if (!(epsilon >= 0.0 && epsilon <= 1.0))
            {
                throw new ArgumentOutOfRangeException(nameof(epsilon), epsilon, "Epsilon must be from 0 to 1.");
            }

            ISparseVector current = LinearEvaluator.Copy(weights);
            Board board = start;
            PlayerColor side = sideToMove;
            while (!Rules.IsGameOver(board))
            {
                cancellationToken.ThrowIfCancellationRequested();
                PlayerColor opponent = Rules.Opponent(side);
                Move[] moves = Rules.GetValidMoves(board, side);
                if (moves.Length == 0)
                {
                    // A pass: the same board with the opponent to move; the game is not over, so the target is V.
                    double target = Value(current, board, opponent);
                    current = Step(current, FeatureExtractor.Extract(board, side), target, alpha);
                    transitions?.Add(null);
                    side = opponent;
                    continue;
                }

                if (random.NextDouble() < epsilon)
                {
                    // An exploratory move is not followed by an update.
                    Move exploratory = moves[random.Next(moves.Length)];
                    transitions?.Add(exploratory);
                    board = Rules.Apply(board, side, exploratory);
                    side = opponent;
                    continue;
                }

                Move best = moves[0];
                Board bestBoard = null;
                double bestValue = 0.0;
                bool bestOver = false;
                for (int index = 0; index < moves.Length; index++)
                {
                    Board child = Rules.Apply(board, side, moves[index]);
                    bool over = Rules.IsGameOver(child);
                    double value = over ? TerminalValue(child) : Value(current, child, opponent);
                    if (bestBoard == null || (side == PlayerColor.Black ? value > bestValue : value < bestValue))
                    {
                        best = moves[index];
                        bestBoard = child;
                        bestValue = value;
                        bestOver = over;
                    }
                }

                // The target of a finished game is z = +1, -1 or 0, half of the search value.
                double greedyTarget = bestOver ? bestValue / 2.0 : bestValue;
                current = Step(current, FeatureExtractor.Extract(board, side), greedyTarget, alpha);
                transitions?.Add(best);
                board = bestBoard;
                side = opponent;
            }

            return current;
        }

        // V(s; w) = tanh(w . phi(s)).
        private static double Value(ISparseVector weights, Board board, PlayerColor sideToMove)
        {
            return Math.Tanh(weights.Dot(FeatureExtractor.Extract(board, sideToMove)));
        }

        // Value of a finished game on the search scale: +2 black wins, -2 white wins, 0 draw.
        private static double TerminalValue(Board board)
        {
            PlayerColor? winner = Rules.GetWinner(board);
            if (winner == PlayerColor.Black)
            {
                return BlackWinValue;
            }

            return winner == PlayerColor.White ? WhiteWinValue : DrawValue;
        }

        private static void CheckAlpha(double alpha)
        {
            if (double.IsNaN(alpha) || double.IsInfinity(alpha) || alpha <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(alpha), alpha, "Alpha must be finite and greater than 0.");
            }
        }
    }
}
