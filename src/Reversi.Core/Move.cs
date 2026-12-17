using System;
using System.Globalization;

namespace Reversi.Core
{
    /// <summary>
    /// Move to a board cell: row 0 to 7 from the top and column 0 to 7 (letters a to h).
    /// </summary>
    public struct Move : IEquatable<Move>
    {
        private const int BoardSize = 8;

        /// <summary>
        /// Creates a move to the given cell.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The row or the column is outside 0 to 7.</exception>
        public Move(int row, int column)
        {
            if (row < 0 || row >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(row), row, "The row must be from 0 to 7.");
            }

            if (column < 0 || column >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(column), column, "The column must be from 0 to 7.");
            }

            Row = row;
            Column = column;
        }

        /// <summary>
        /// Gets the row, 0 to 7 from the top.
        /// </summary>
        public int Row { get; }

        /// <summary>
        /// Gets the column, 0 to 7 (letters a to h).
        /// </summary>
        public int Column { get; }

        /// <summary>
        /// Gets the cell number 8 * Row + Column.
        /// </summary>
        public int Cell
        {
            get { return BoardSize * Row + Column; }
        }

        /// <summary>
        /// Creates a move from a cell number 8 * row + column.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The cell is outside 0 to 63.</exception>
        public static Move FromCell(int cell)
        {
            if (cell < 0 || cell >= BoardSize * BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(cell), cell, "The cell must be from 0 to 63.");
            }

            return new Move(cell / BoardSize, cell % BoardSize);
        }

        /// <summary>
        /// Parses a move from "a1" to "h8": a lower-case column letter and the row number (Row + 1).
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> is null.</exception>
        /// <exception cref="FormatException">The text is not a move from "a1" to "h8".</exception>
        public static Move Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            if (text.Length != 2 || text[0] < 'a' || text[0] > 'h' || text[1] < '1' || text[1] > '8')
            {
                throw new FormatException("A move must be a lower-case letter a-h followed by a digit 1-8.");
            }

            return new Move(text[1] - '1', text[0] - 'a');
        }

        /// <summary>
        /// Returns true when the other move has the same row and column.
        /// </summary>
        public bool Equals(Move other)
        {
            return Row == other.Row && Column == other.Column;
        }

        /// <summary>
        /// Returns true when the object is a move with the same row and column.
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is Move && Equals((Move)obj);
        }

        /// <summary>
        /// Returns a hash code consistent with <see cref="Equals(Move)"/>: the cell number.
        /// </summary>
        public override int GetHashCode()
        {
            return Cell;
        }

        /// <summary>
        /// Returns the move as text, for example "d3": the column letter and Row + 1.
        /// </summary>
        public override string ToString()
        {
            return ((char)('a' + Column)).ToString() + (Row + 1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
