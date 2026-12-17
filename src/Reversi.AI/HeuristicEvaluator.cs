using System;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Hand-made evaluation, weights version "h1": tanh(raw / Scale), where raw is the sum of the cell weights
    /// of the discs (black +1, white -1) plus 5 * (black moves - white moves).
    /// </summary>
    public sealed class HeuristicEvaluator : IEvaluator
    {
        /// <summary>
        /// Scale S of the default constructor.
        /// </summary>
        public const double DefaultScale = 100.0;

        private const int BoardSize = 8;
        private const int MobilityWeight = 5;

        // Cell weights by index 8 * row + column; rows 0 to 7 from the top, columns a to h.
        private static readonly int[] Weights =
        {
            100, -20,  10,   5,   5,  10, -20, 100,
            -20, -50,  -2,  -2,  -2,  -2, -50, -20,
             10,  -2,   1,   1,   1,   1,  -2,  10,
              5,  -2,   1,   0,   0,   1,  -2,   5,
              5,  -2,   1,   0,   0,   1,  -2,   5,
             10,  -2,   1,   1,   1,   1,  -2,  10,
            -20, -50,  -2,  -2,  -2,  -2, -50, -20,
            100, -20,  10,   5,   5,  10, -20, 100,
        };

        /// <summary>
        /// Creates an evaluator with the scale <see cref="DefaultScale"/>.
        /// </summary>
        public HeuristicEvaluator()
            : this(DefaultScale)
        {
        }

        /// <summary>
        /// Creates an evaluator with the given scale.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The scale is not finite or not greater than 0.</exception>
        public HeuristicEvaluator(double scale)
        {
            if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(scale), scale, "The scale must be finite and greater than 0.");
            }

            Scale = scale;
        }

        /// <summary>
        /// Gets the scale S.
        /// </summary>
        public double Scale { get; }

        /// <summary>
        /// Returns tanh(raw / Scale) from the point of view of black; the value does not depend on the side to move.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The side to move is neither Black nor White.</exception>
        public double Evaluate(Board board, PlayerColor sideToMove)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (sideToMove != PlayerColor.Black && sideToMove != PlayerColor.White)
            {
                throw new ArgumentException("The side to move must be Black or White.", nameof(sideToMove));
            }

            int raw = 0;
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    PlayerColor? disc = board[row, column];
                    if (disc == PlayerColor.Black)
                    {
                        raw += Weights[BoardSize * row + column];
                    }
                    else if (disc == PlayerColor.White)
                    {
                        raw -= Weights[BoardSize * row + column];
                    }
                }
            }

            int blackMoves = Rules.GetValidMoves(board, PlayerColor.Black).Length;
            int whiteMoves = Rules.GetValidMoves(board, PlayerColor.White).Length;
            raw += MobilityWeight * (blackMoves - whiteMoves);
            return Math.Tanh(raw / Scale);
        }
    }
}
