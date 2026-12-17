using System;
using System.Globalization;

namespace Reversi.History
{
    /// <summary>
    /// Immutable game position: 64 cells, the side to move and the position number.
    /// </summary>
    public sealed class GameSnapshot
    {
        private const int CellCount = 64;

        private readonly sbyte[] cells;
        private readonly sbyte sideToMove;
        private readonly int moveNumber;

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
            if (cells == null)
            {
                throw new ArgumentNullException(nameof(cells));
            }

            if (cells.Length != CellCount)
            {
                throw new ArgumentException("The board must have 64 cells.", nameof(cells));
            }

            var copy = new sbyte[CellCount];
            for (int index = 0; index < CellCount; index++)
            {
                sbyte value = cells[index];
                if (value < -1 || value > 1)
                {
                    throw new ArgumentException("A cell value must be -1, 0 or 1.", nameof(cells));
                }

                copy[index] = value;
            }

            if (sideToMove != 1 && sideToMove != -1)
            {
                throw new ArgumentException("The side to move must be 1 or -1.", nameof(sideToMove));
            }

            if (moveNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(moveNumber), moveNumber, "The position number must be 1 or greater.");
            }

            this.cells = copy;
            this.sideToMove = sideToMove;
            this.moveNumber = moveNumber;
        }

        /// <summary>
        /// Gets the cell value at the given index (0 to 63, index 8 * row + column).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The index is outside 0 to 63.</exception>
        public sbyte this[int index]
        {
            get
            {
                if (index < 0 || index >= CellCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), index, "The cell index must be from 0 to 63.");
                }

                return cells[index];
            }
        }

        /// <summary>
        /// Gets the side to move: 1 for black, -1 for white.
        /// </summary>
        public sbyte SideToMove
        {
            get { return sideToMove; }
        }

        /// <summary>
        /// Gets the position number in the game (1 or greater).
        /// </summary>
        public int MoveNumber
        {
            get { return moveNumber; }
        }

        /// <summary>
        /// Returns true when the object is a snapshot with the same cells, side and number.
        /// </summary>
        public override bool Equals(object obj)
        {
            var other = obj as GameSnapshot;
            if (other == null || sideToMove != other.sideToMove || moveNumber != other.moveNumber)
            {
                return false;
            }

            for (int index = 0; index < CellCount; index++)
            {
                if (cells[index] != other.cells[index])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns a hash code consistent with <see cref="Equals(object)"/>: it combines all cells, the side and the number.
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                for (int index = 0; index < CellCount; index++)
                {
                    hash = hash * 31 + cells[index];
                }

                hash = hash * 31 + sideToMove;
                hash = hash * 31 + moveNumber;
                return hash;
            }
        }

        /// <summary>
        /// Returns a diagnostic description: side, number and disc counts,
        /// for example "SNAPSHOT B 1 (black 2, white 2)".
        /// </summary>
        public override string ToString()
        {
            int black = 0;
            int white = 0;
            for (int index = 0; index < CellCount; index++)
            {
                if (cells[index] == 1)
                {
                    black++;
                }
                else if (cells[index] == -1)
                {
                    white++;
                }
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                "SNAPSHOT {0} {1} (black {2}, white {3})",
                sideToMove == 1 ? 'B' : 'W',
                moveNumber,
                black,
                white);
        }
    }
}
