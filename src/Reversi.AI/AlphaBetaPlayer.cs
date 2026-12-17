using System;
using System.Threading;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Player that chooses a move by alpha-beta search of the given depth with an evaluator on the leaves.
    /// Values are from the point of view of black: a finished game is +2 (black wins), -2 (white wins) or 0 (draw).
    /// </summary>
    public class AlphaBetaPlayer : Player
    {
        private const int MinDepth = 1;
        private const int MaxDepth = 8;
        private const double BlackWinValue = 2.0;
        private const double WhiteWinValue = -2.0;
        private const double DrawValue = 0.0;

        /// <summary>
        /// Creates a player with the name "AlphaBeta".
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="evaluator"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is outside 1 to 8.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public AlphaBetaPlayer(PlayerColor color, IEvaluator evaluator, int depth)
            : this(color, evaluator, depth, "AlphaBeta")
        {
        }

        /// <summary>
        /// Creates a player with the given name, for derived players.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="evaluator"/> or <paramref name="name"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is outside 1 to 8.</exception>
        /// <exception cref="ArgumentException">The name is empty or white space, or the colour is neither Black nor White.</exception>
        protected AlphaBetaPlayer(PlayerColor color, IEvaluator evaluator, int depth, string name)
            : base(color, name)
        {
            if (evaluator == null)
            {
                throw new ArgumentNullException(nameof(evaluator));
            }

            if (depth < MinDepth || depth > MaxDepth)
            {
                throw new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must be from 1 to 8.");
            }

            Evaluator = evaluator;
            Depth = depth;
        }

        /// <summary>
        /// Gets the evaluator of the leaves.
        /// </summary>
        public IEvaluator Evaluator { get; }

        /// <summary>
        /// Gets the search depth, 1 to 8.
        /// </summary>
        public int Depth { get; }

        /// <summary>
        /// Returns the value of the position from the point of view of black by alpha-beta search;
        /// the value equals the minimax value. A pass spends one unit of depth.
        /// Exceptions of the evaluator are not caught.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The side to move is neither Black nor White.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is less than 0.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        public double Search(Board board, PlayerColor sideToMove, int depth, CancellationToken cancellationToken)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (sideToMove != PlayerColor.Black && sideToMove != PlayerColor.White)
            {
                throw new ArgumentException("The side to move must be Black or White.", nameof(sideToMove));
            }

            if (depth < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must not be negative.");
            }

            return SearchNode(board, sideToMove, depth, double.NegativeInfinity, double.PositiveInfinity, cancellationToken);
        }

        /// <summary>
        /// Searches each valid move of the colour to depth Depth - 1 in cell order; black takes the greatest value,
        /// white the least; a move replaces the chosen one only when its value is strictly better. The board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        /// <exception cref="InvalidOperationException">The colour has no valid move.</exception>
        public override Move ChooseMove(Board board, CancellationToken cancellationToken)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            cancellationToken.ThrowIfCancellationRequested();
            Move[] moves = Rules.GetValidMoves(board, Color);
            if (moves.Length == 0)
            {
                throw new InvalidOperationException("The player has no valid move.");
            }

            PlayerColor opponent = Rules.Opponent(Color);
            Move best = moves[0];
            double bestValue = Search(Rules.Apply(board, Color, best), opponent, Depth - 1, cancellationToken);
            for (int index = 1; index < moves.Length; index++)
            {
                double value = Search(Rules.Apply(board, Color, moves[index]), opponent, Depth - 1, cancellationToken);
                if (Color == PlayerColor.Black ? value > bestValue : value < bestValue)
                {
                    best = moves[index];
                    bestValue = value;
                }
            }

            return best;
        }

        // Alpha-beta node: alpha is the value guaranteed to black, beta the value guaranteed to white;
        // the remaining children are skipped when alpha >= beta.
        private double SearchNode(Board board, PlayerColor sideToMove, int depth, double alpha, double beta, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Rules.IsGameOver(board))
            {
                return TerminalValue(board);
            }

            if (depth == 0)
            {
                return Evaluator.Evaluate(board, sideToMove);
            }

            PlayerColor opponent = Rules.Opponent(sideToMove);
            Move[] moves = Rules.GetValidMoves(board, sideToMove);
            if (moves.Length == 0)
            {
                // A pass: the same board with the opponent to move spends one unit of depth.
                return SearchNode(board, opponent, depth - 1, alpha, beta, cancellationToken);
            }

            if (sideToMove == PlayerColor.Black)
            {
                double best = double.NegativeInfinity;
                foreach (Move move in moves)
                {
                    double value = SearchNode(Rules.Apply(board, sideToMove, move), opponent, depth - 1, alpha, beta, cancellationToken);
                    best = Math.Max(best, value);
                    alpha = Math.Max(alpha, best);
                    if (alpha >= beta)
                    {
                        break;
                    }
                }

                return best;
            }
            else
            {
                double best = double.PositiveInfinity;
                foreach (Move move in moves)
                {
                    double value = SearchNode(Rules.Apply(board, sideToMove, move), opponent, depth - 1, alpha, beta, cancellationToken);
                    best = Math.Min(best, value);
                    beta = Math.Min(beta, best);
                    if (alpha >= beta)
                    {
                        break;
                    }
                }

                return best;
            }
        }

        // Value of a finished game by the count of discs.
        private static double TerminalValue(Board board)
        {
            PlayerColor? winner = Rules.GetWinner(board);
            if (winner == PlayerColor.Black)
            {
                return BlackWinValue;
            }

            return winner == PlayerColor.White ? WhiteWinValue : DrawValue;
        }
    }
}
