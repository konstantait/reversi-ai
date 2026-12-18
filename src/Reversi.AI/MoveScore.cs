using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Valid move with its value from the point of view of black.
    /// </summary>
    public readonly struct MoveScore
    {
        /// <summary>
        /// Creates a score of a move.
        /// </summary>
        public MoveScore(Move move, double value)
        {
            Move = move;
            Value = value;
        }

        /// <summary>
        /// Gets the move.
        /// </summary>
        public Move Move { get; }

        /// <summary>
        /// Gets the value of the position after the move from the point of view of black.
        /// </summary>
        public double Value { get; }
    }
}
