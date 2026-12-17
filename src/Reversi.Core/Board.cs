using System;
using System.Text;
using Reversi.History;

namespace Reversi.Core
{
    /// <summary>
    /// Board 8 by 8; a cell is empty (null) or holds a black or white disc.
    /// </summary>
    public sealed class Board
    {
        private const int BoardSize = 8;
        private const int CellCount = BoardSize * BoardSize;

        // Cell codes by index 8 * row + column: 0 empty, 1 black, -1 white.
        private readonly sbyte[] cells;

        /// <summary>
        /// Creates an empty board.
        /// </summary>
        public Board()
        {
            cells = new sbyte[CellCount];
        }

        /// <summary>
        /// Creates an independent copy of a board.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
        public Board(Board source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            cells = (sbyte[])source.cells.Clone();
        }

        /// <summary>
        /// Gets or sets the disc in a cell; null is an empty cell.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The row or the column is outside 0 to 7.</exception>
        /// <exception cref="ArgumentException">The value is neither null, Black nor White.</exception>
        public PlayerColor? this[int row, int column]
        {
            get
            {
                sbyte code = cells[IndexOf(row, column)];
                return code == 0 ? (PlayerColor?)null : (PlayerColor)code;
            }

            set
            {
                int index = IndexOf(row, column);
                if (value.HasValue)
                {
                    Rules.CheckColor(value.Value, nameof(value));
                    cells[index] = (sbyte)value.Value;
                }
                else
                {
                    cells[index] = 0;
                }
            }
        }

        /// <summary>
        /// Creates the initial board: d4 and e5 white, e4 and d5 black.
        /// </summary>
        public static Board CreateInitial()
        {
            var board = new Board();
            board[3, 3] = PlayerColor.White;
            board[4, 4] = PlayerColor.White;
            board[3, 4] = PlayerColor.Black;
            board[4, 3] = PlayerColor.Black;
            return board;
        }

        /// <summary>
        /// Creates a board from the cells of a snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="snapshot"/> is null.</exception>
        public static Board FromSnapshot(GameSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            var board = new Board();
            for (int index = 0; index < CellCount; index++)
            {
                board.cells[index] = snapshot[index];
            }

            return board;
        }

        /// <summary>
        /// Returns the number of discs of a colour.
        /// </summary>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public int Count(PlayerColor color)
        {
            Rules.CheckColor(color, nameof(color));
            sbyte code = (sbyte)color;
            int count = 0;
            for (int index = 0; index < CellCount; index++)
            {
                if (cells[index] == code)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// Creates a snapshot of the board with the given side to move and position number.
        /// </summary>
        /// <exception cref="ArgumentException">The side is neither Black nor White.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="moveNumber"/> is less than 1.</exception>
        public GameSnapshot ToSnapshot(PlayerColor sideToMove, int moveNumber)
        {
            Rules.CheckColor(sideToMove, nameof(sideToMove));
            return new GameSnapshot(cells, (sbyte)sideToMove, moveNumber);
        }

        /// <summary>
        /// Returns true when the object is a board with the same discs.
        /// </summary>
        public override bool Equals(object obj)
        {
            var other = obj as Board;
            if (other == null)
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
        /// Returns a hash code consistent with <see cref="Equals(object)"/>: it combines all cells.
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

                return hash;
            }
        }

        /// <summary>
        /// Returns 8 lines of 8 characters ('.' empty, 'B' black, 'W' white) separated by "\n", without a trailing separator.
        /// </summary>
        public override string ToString()
        {
            var text = new StringBuilder(CellCount + BoardSize - 1);
            for (int row = 0; row < BoardSize; row++)
            {
                if (row > 0)
                {
                    text.Append('\n');
                }

                for (int column = 0; column < BoardSize; column++)
                {
                    sbyte code = cells[BoardSize * row + column];
                    text.Append(code == 1 ? 'B' : code == -1 ? 'W' : '.');
                }
            }

            return text.ToString();
        }

        private static int IndexOf(int row, int column)
        {
            if (row < 0 || row >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(row), row, "The row must be from 0 to 7.");
            }

            if (column < 0 || column >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(column), column, "The column must be from 0 to 7.");
            }

            return BoardSize * row + column;
        }
    }
}
