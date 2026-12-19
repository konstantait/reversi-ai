using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using Reversi.Core;

namespace Reversi.Rendering
{
    /// <summary>
    /// Draws the highlights over a board drawn by <see cref="BoardRenderer"/> with the same bounds: the valid moves,
    /// the last move, the hint and the heat map. The grid lines, the state of the Graphics and the arguments are not changed.
    /// </summary>
    public static class BoardOverlay
    {
        /// <summary>
        /// The colour of the point in the cell of a valid move.
        /// </summary>
        public static readonly Color ValidMoveColor = Color.FromArgb(144, 238, 144);

        /// <summary>
        /// The colour of the point on the disc of the last move.
        /// </summary>
        public static readonly Color LastMoveColor = Color.Red;

        /// <summary>
        /// The colour of the frame of the hint.
        /// </summary>
        public static readonly Color HintColor = Color.Gold;

        /// <summary>
        /// The colour of the heat map for the least gain.
        /// </summary>
        public static readonly Color WorstColor = Color.FromArgb(70, 130, 180);

        /// <summary>
        /// The colour of the heat map for the greatest gain.
        /// </summary>
        public static readonly Color BestColor = Color.FromArgb(255, 140, 0);

        /// <summary>
        /// Draws a filled circle of diameter cell / 4 in the centre of every given cell; an empty array draws nothing.
        /// </summary>
        /// <exception cref="ArgumentNullException">The graphics or the array is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static void DrawValidMoves(Graphics graphics, Rectangle bounds, Move[] moves)
        {
            CheckNotNull(graphics, nameof(graphics));
            CheckNotNull(moves, nameof(moves));
            int diameter = GetCellSide(bounds) / 4;
            foreach (Move move in moves)
            {
                DrawCircle(graphics, bounds, move, diameter, ValidMoveColor);
            }
        }

        /// <summary>
        /// Draws a filled circle of diameter cell / 5 in the centre of the cell of the last move.
        /// </summary>
        /// <exception cref="ArgumentNullException">The graphics is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static void DrawLastMove(Graphics graphics, Rectangle bounds, Move move)
        {
            CheckNotNull(graphics, nameof(graphics));
            DrawCircle(graphics, bounds, move, GetCellSide(bounds) / 5, LastMoveColor);
        }

        /// <summary>
        /// Draws a frame of max(2, cell / 12) pixels along the edge of the cell, inside the grid lines.
        /// </summary>
        /// <exception cref="ArgumentNullException">The graphics is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public static void DrawHint(Graphics graphics, Rectangle bounds, Move move)
        {
            CheckNotNull(graphics, nameof(graphics));
            int thickness = Math.Max(2, GetCellSide(bounds) / 12);
            Rectangle cell = GetCellInterior(bounds, move);
            int width = Math.Min(thickness, cell.Width);
            int height = Math.Min(thickness, cell.Height);
            SmoothingMode smoothing = graphics.SmoothingMode;
            try
            {
                graphics.SmoothingMode = SmoothingMode.None;
                using (var brush = new SolidBrush(HintColor))
                {
                    graphics.FillRectangle(brush, cell.X, cell.Y, cell.Width, height);
                    graphics.FillRectangle(brush, cell.X, cell.Bottom - height, cell.Width, height);
                    graphics.FillRectangle(brush, cell.X, cell.Y, width, cell.Height);
                    graphics.FillRectangle(brush, cell.Right - width, cell.Y, width, cell.Height);
                }
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
            }
        }

        /// <summary>
        /// Fills every given cell with a colour from WorstColor (the least gain of the side) to BestColor (the greatest one
        /// or all equal) and writes the gain in its centre. The gain is the value for black and the opposite value for white.
        /// Empty arrays draw nothing.
        /// </summary>
        /// <param name="graphics">Target of the drawing.</param>
        /// <param name="bounds">Bounds of the board.</param>
        /// <param name="moves">Moves whose cells are filled.</param>
        /// <param name="values">Finite values of the moves from the point of view of black.</param>
        /// <param name="side">Side that chooses the move.</param>
        /// <exception cref="ArgumentNullException">The graphics or an array is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8, the lengths differ,
        /// the side is neither Black nor White, or a value is NaN or infinite.</exception>
        public static void DrawHeatMap(Graphics graphics, Rectangle bounds, Move[] moves, double[] values, PlayerColor side)
        {
            CheckNotNull(graphics, nameof(graphics));
            CheckNotNull(moves, nameof(moves));
            CheckNotNull(values, nameof(values));
            int cell = GetCellSide(bounds);
            if (moves.Length != values.Length)
            {
                throw new ArgumentException("The numbers of the moves and the values must be equal.", nameof(values));
            }

            if (side != PlayerColor.Black && side != PlayerColor.White)
            {
                throw new ArgumentException("The side must be Black or White.", nameof(side));
            }

            if (values.Any(value => double.IsNaN(value) || double.IsInfinity(value)))
            {
                throw new ArgumentException("The values must be finite.", nameof(values));
            }

            if (moves.Length == 0)
            {
                return;
            }

            double[] gains = side == PlayerColor.Black ? values : Array.ConvertAll(values, value => -value);
            double worst = gains.Min();
            double best = gains.Max();
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.None;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                using (var font = new Font(FontFamily.GenericSansSerif, Math.Max(1, cell / 4), GraphicsUnit.Pixel))
                using (var format = new StringFormat(StringFormatFlags.NoWrap))
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    for (int index = 0; index < moves.Length; index++)
                    {
                        Rectangle interior = GetCellInterior(bounds, moves[index]);
                        if (interior.Width == 0 || interior.Height == 0)
                        {
                            continue;
                        }

                        using (var brush = new SolidBrush(GetHeatColor(gains[index], worst, best)))
                        {
                            graphics.FillRectangle(brush, interior);
                        }

                        // The layout rectangle of DrawString also clips a text that is wider than the cell.
                        string text = gains[index].ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
                        graphics.DrawString(text, font, Brushes.Black, interior, format);
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        /// <summary>
        /// Returns the pixels of the cell without the grid lines: they go along the left and the upper edge of every cell
        /// and also along the right edge of the last column and the lower edge of the last row.
        /// </summary>
        internal static Rectangle GetCellInterior(Rectangle bounds, Move move)
        {
            Rectangle board = BoardRenderer.GetBoardBounds(bounds);
            Rectangle cell = BoardRenderer.GetCellBounds(bounds, move.Row, move.Column);
            int right = Math.Min(cell.Right, board.Right - 1);
            int bottom = Math.Min(cell.Bottom, board.Bottom - 1);
            return new Rectangle(cell.X + 1, cell.Y + 1, Math.Max(0, right - cell.X - 1), Math.Max(0, bottom - cell.Y - 1));
        }

        private static int GetCellSide(Rectangle bounds)
        {
            return BoardRenderer.GetCellBounds(bounds, 0, 0).Width;
        }

        private static void DrawCircle(Graphics graphics, Rectangle bounds, Move move, int diameter, Color color)
        {
            Rectangle cell = BoardRenderer.GetCellBounds(bounds, move.Row, move.Column);
            float margin = (cell.Width - diameter) / 2f;
            SmoothingMode smoothing = graphics.SmoothingMode;
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(color))
                {
                    graphics.FillEllipse(brush, cell.X + margin, cell.Y + margin, diameter, diameter);
                }
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
            }
        }

        private static Color GetHeatColor(double gain, double worst, double best)
        {
            if (worst == best)
            {
                return BestColor;
            }

            // The difference of two finite values may be infinite; the difference of their halves is not.
            double share = double.IsInfinity(best - worst)
                ? (gain / 2 - worst / 2) / (best / 2 - worst / 2)
                : (gain - worst) / (best - worst);
            return Color.FromArgb(
                Interpolate(WorstColor.R, BestColor.R, share),
                Interpolate(WorstColor.G, BestColor.G, share),
                Interpolate(WorstColor.B, BestColor.B, share));
        }

        private static int Interpolate(int from, int to, double share)
        {
            return (int)Math.Round(from + (to - from) * share);
        }

        private static void CheckNotNull(object value, string name)
        {
            if (value == null)
            {
                throw new ArgumentNullException(name);
            }
        }
    }
}
