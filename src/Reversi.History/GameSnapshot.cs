using System;

namespace Reversi.History
{
    /// <summary>
    /// Immutable game position: 64 cells, the side to move and the position number.
    /// </summary>
    public sealed class GameSnapshot
    {
        /// <summary>
        /// Creates a snapshot from a copy of the given cells.
        /// </summary>
        /// <param name="cells">64 cells, index 8 * row + column: 0 empty, 1 black, -1 white.</param>
        /// <param name="sideToMove">1 for black, -1 for white.</param>
        /// <param name="moveNumber">Position number in the game, starting from 1.</param>
        /// <exception cref="ArgumentNullException"><paramref name="cells"/> is null.</exception>
        /// <exception cref="ArgumentException">The length is not 64, a cell value is not -1, 0 or 1, or the side is not 1 or -1.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="moveNumber"/> is less than 1.</exception>
        public GameSnapshot(sbyte[] cells, sbyte sideToMove, int moveNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the cell value at the given index (0 to 63, index 8 * row + column).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The index is outside 0 to 63.</exception>
        public sbyte this[int index]
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Gets the side to move: 1 for black, -1 for white.
        /// </summary>
        public sbyte SideToMove
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Gets the position number in the game (1 or greater).
        /// </summary>
        public int MoveNumber
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Returns true when the object is a snapshot with the same cells, side and number.
        /// </summary>
        public override bool Equals(object obj)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a hash code consistent with <see cref="Equals(object)"/>.
        /// </summary>
        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a diagnostic description: side, number and disc counts.
        /// </summary>
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}
