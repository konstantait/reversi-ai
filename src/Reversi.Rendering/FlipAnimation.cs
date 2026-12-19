using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Reversi.Core;

namespace Reversi.Rendering
{
    /// <summary>
    /// Animation of the discs flipped by a move: in the first half the discs of the previous colour get narrower,
    /// in the second half the discs of the new colour get wider. Frame 0 drawn over the board after the move gives the board
    /// before the flips, the last frame gives the board after the move.
    /// </summary>
    public sealed class FlipAnimation
    {
        /// <summary>
        /// The number of steps from the first frame to the last one.
        /// </summary>
        public const int FrameCount = 10;

        // The margin of a disc is cell / 8, as in BoardRenderer.
        private const int MarginDivisor = 8;

        private readonly Board board;
        private readonly Move[] flips;

        /// <summary>
        /// Creates the animation in frame 0; the board and the array are copied.
        /// </summary>
        /// <param name="board">Board after the move.</param>
        /// <param name="flips">Cells of the flipped discs.</param>
        /// <exception cref="ArgumentNullException">The board or the array is null.</exception>
        /// <exception cref="ArgumentException">The array is empty or has a cell that is empty on the board.</exception>
        public FlipAnimation(Board board, Move[] flips)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (flips == null)
            {
                throw new ArgumentNullException(nameof(flips));
            }

            if (flips.Length == 0)
            {
                throw new ArgumentException("There must be at least one flipped disc.", nameof(flips));
            }

            if (Array.Exists(flips, move => !board[move.Row, move.Column].HasValue))
            {
                throw new ArgumentException("A flipped cell must have a disc on the board.", nameof(flips));
            }

            this.board = new Board(board);
            this.flips = (Move[])flips.Clone();
        }

        /// <summary>
        /// Gets the number of the current frame, 0 to FrameCount.
        /// </summary>
        public int Frame { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the current frame is the last one.
        /// </summary>
        public bool IsFinished
        {
            get { return Frame == FrameCount; }
        }

        /// <summary>
        /// Goes to the next frame; does nothing in the last one.
        /// </summary>
        public void Advance()
        {
            if (!IsFinished)
            {
                Frame++;
            }
        }

        /// <summary>
        /// Draws the flipped discs of the current frame over the board after the move, drawn by BoardRenderer with the same bounds.
        /// </summary>
        /// <exception cref="ArgumentNullException">The graphics is null.</exception>
        /// <exception cref="ArgumentException">The width or the height of the bounds is less than 8.</exception>
        public void Draw(Graphics graphics, Rectangle bounds)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException(nameof(graphics));
            }

            int cell = BoardRenderer.GetCellBounds(bounds, 0, 0).Width;
            int margin = cell / MarginDivisor;
            int height = cell - 2 * margin;

            // The share |1 - 2t| of the full width for t = Frame / FrameCount.
            int width = (int)Math.Round(height * Math.Abs(FrameCount - 2 * Frame) / (double)FrameCount);
            bool isPrevious = 2 * Frame < FrameCount;
            SmoothingMode smoothing = graphics.SmoothingMode;
            try
            {
                using (var background = new SolidBrush(BoardRenderer.BoardColor))
                using (var black = new SolidBrush(BoardRenderer.BlackDiscColor))
                using (var white = new SolidBrush(BoardRenderer.WhiteDiscColor))
                {
                    foreach (Move move in flips)
                    {
                        graphics.SmoothingMode = SmoothingMode.None;
                        graphics.FillRectangle(background, BoardOverlay.GetCellInterior(bounds, move));
                        if (width == 0)
                        {
                            continue;
                        }

                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        bool isBlack = (board[move.Row, move.Column] == PlayerColor.Black) != isPrevious;
                        Rectangle bound = BoardRenderer.GetCellBounds(bounds, move.Row, move.Column);
                        graphics.FillEllipse(isBlack ? black : white,
                            bound.X + (cell - width) / 2f, bound.Y + margin, width, height);
                    }
                }
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
            }
        }
    }
}
