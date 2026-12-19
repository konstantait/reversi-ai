using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Reversi.Core;

namespace Reversi.Rendering
{
    /// <summary>
    /// Draws the board and its discs on a Graphics: a square of 8 x 8 cells centred in the given bounds.
    /// </summary>
    public static class BoardRenderer
    {
        /// <summary>
        /// The colour of the board under the discs.
        /// </summary>
        public static readonly Color BoardColor = Color.FromArgb(0, 128, 0);

        /// <summary>
        /// The colour of the grid lines.
        /// </summary>
        public static readonly Color GridColor = Color.Black;

        /// <summary>
        /// The colour of a black disc.
        /// </summary>
        public static readonly Color BlackDiscColor = Color.Black;

        /// <summary>
        /// The colour of a white disc.
        /// </summary>
        public static readonly Color WhiteDiscColor = Color.White;

        private const int BoardSize = 8;

        /// <summary>
        /// Returns the square of the board: side (min(width, height) / 8) * 8, centred in the bounds.
        /// </summary>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static Rectangle GetBoardBounds(Rectangle bounds)
        {
            CheckBounds(bounds);
            int side = Math.Min(bounds.Width, bounds.Height) / BoardSize * BoardSize;
            return new Rectangle(bounds.X + (bounds.Width - side) / 2, bounds.Y + (bounds.Height - side) / 2, side, side);
        }

        /// <summary>
        /// Returns the cell of the given row (from the top, as Board[row, column]) and column (a to h).
        /// </summary>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The row or the column is outside 0 to 7.</exception>
        public static Rectangle GetCellBounds(Rectangle bounds, int row, int column)
        {
            Rectangle board = GetBoardBounds(bounds);
            if (row < 0 || row >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(row), row, "The row must be from 0 to 7.");
            }

            if (column < 0 || column >= BoardSize)
            {
                throw new ArgumentOutOfRangeException(nameof(column), column, "The column must be from 0 to 7.");
            }

            int cell = board.Width / BoardSize;
            return new Rectangle(board.X + column * cell, board.Y + row * cell, cell, cell);
        }

        /// <summary>
        /// Returns the move to the cell whose rectangle (see <see cref="GetCellBounds"/>) contains the point,
        /// or null when the point is outside the board square.
        /// </summary>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static Move? GetMoveAt(Rectangle bounds, Point point)
        {
            Rectangle board = GetBoardBounds(bounds);
            if (!board.Contains(point))
            {
                return null;
            }

            int cell = board.Width / BoardSize;
            return new Move((point.Y - board.Y) / cell, (point.X - board.X) / cell);
        }

        /// <summary>
        /// Fills the board square with BoardColor, draws 9 vertical and 9 horizontal grid lines and a filled ellipse
        /// for every disc, with a margin of cell / 8 on each side. The board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException">The graphics or the board is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static void Draw(Graphics graphics, Rectangle bounds, Board board)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException(nameof(graphics));
            }

            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            Rectangle square = GetBoardBounds(bounds);
            int cell = square.Width / BoardSize;
            SmoothingMode smoothing = graphics.SmoothingMode;
            try
            {
                graphics.SmoothingMode = SmoothingMode.None;
                using (var brush = new SolidBrush(BoardColor))
                {
                    graphics.FillRectangle(brush, square);
                }

                using (var pen = new Pen(GridColor, 1))
                {
                    for (int line = 0; line <= BoardSize; line++)
                    {
                        int offset = line == BoardSize ? square.Width - 1 : line * cell;
                        graphics.DrawLine(pen, square.X + offset, square.Y, square.X + offset, square.Bottom - 1);
                        graphics.DrawLine(pen, square.X, square.Y + offset, square.Right - 1, square.Y + offset);
                    }
                }

                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int margin = cell / BoardSize;
                using (var black = new SolidBrush(BlackDiscColor))
                using (var white = new SolidBrush(WhiteDiscColor))
                {
                    for (int row = 0; row < BoardSize; row++)
                    {
                        for (int column = 0; column < BoardSize; column++)
                        {
                            PlayerColor? disc = board[row, column];
                            if (!disc.HasValue)
                            {
                                continue;
                            }

                            var ellipse = new Rectangle(
                                square.X + column * cell + margin, square.Y + row * cell + margin, cell - 2 * margin, cell - 2 * margin);
                            graphics.FillEllipse(disc.Value == PlayerColor.Black ? black : white, ellipse);
                        }
                    }
                }
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
            }
        }

        private static void CheckBounds(Rectangle bounds)
        {
            if (bounds.Width < BoardSize || bounds.Height < BoardSize)
            {
                throw new ArgumentException("The width and the height of the bounds must be at least 8.", nameof(bounds));
            }
        }
    }
}
