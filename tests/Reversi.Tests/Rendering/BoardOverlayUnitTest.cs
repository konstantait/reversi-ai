using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.Rendering;

namespace Reversi.Tests.Rendering
{
    // The pictures are 420 x 402; the bounds give a board of side 384 from (18, 9) with cells of 48.
    [TestClass]
    public class BoardOverlayUnitTest
    {
        private const int ImageWidth = 420;
        private const int ImageHeight = 402;
        private const int Cell = 48;

        private static readonly Rectangle Bounds = new Rectangle(10, 6, 400, 390);

        // D13: The valid moves of the initial position d3, c4, f5, e6: a circle of diameter 48 / 4 = 12 in the centre of each
        // cell has ValidMoveColor; every pixel farther than 8 from these centres is unchanged.
        [TestMethod]
        public void DrawValidMoves_InitialPosition_DrawsCircleInEveryCell()
        {
            // Arrange
            Move[] moves = Rules.GetValidMoves(Board.CreateInitial(), PlayerColor.Black);
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawImage(graphics => BoardOverlay.DrawValidMoves(graphics, Bounds, moves));

            // Assert
            Assert.AreEqual(4, moves.Length);
            AssertCircles(before, after, moves, 4, 8, BoardOverlay.ValidMoveColor);
        }

        // D13: An empty array of valid moves draws nothing.
        [TestMethod]
        public void DrawValidMoves_EmptyArray_KeepsPicture()
        {
            // Arrange
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawImage(graphics => BoardOverlay.DrawValidMoves(graphics, Bounds, new Move[0]));

            // Assert
            CollectionAssert.AreEqual(before, after);
        }

        // D13: The colours of the overlay have the specified values.
        [TestMethod]
        public void Colors_Overlay_HaveSpecifiedValues()
        {
            // Arrange, Act & Assert
            Assert.AreEqual(Color.FromArgb(144, 238, 144), BoardOverlay.ValidMoveColor);
            Assert.AreEqual(Color.Red, BoardOverlay.LastMoveColor);
            Assert.AreEqual(Color.Gold, BoardOverlay.HintColor);
            Assert.AreEqual(Color.FromArgb(70, 130, 180), BoardOverlay.WorstColor);
            Assert.AreEqual(Color.FromArgb(255, 140, 0), BoardOverlay.BestColor);
        }

        // D14: The last move on a black disc (e4): a circle of diameter 48 / 5 = 9 in the centre has LastMoveColor;
        // every pixel farther than 6.5 from the centre, the disc around the circle included, is unchanged.
        [TestMethod]
        public void DrawLastMove_BlackDisc_MarksCentreAndKeepsDisc()
        {
            // Arrange, Act & Assert
            AssertLastMove("e4", BoardRenderer.BlackDiscColor);
        }

        // D14: The same on a white disc (d4).
        [TestMethod]
        public void DrawLastMove_WhiteDisc_MarksCentreAndKeepsDisc()
        {
            // Arrange, Act & Assert
            AssertLastMove("d4", BoardRenderer.WhiteDiscColor);
        }

        // D15: The hint in the inner cell d3: a frame of 48 / 12 = 4 pixels along the edge of the interior 47 x 47 has HintColor;
        // every other pixel, the centre of the cell and the grid lines included, is unchanged.
        [TestMethod]
        public void DrawHint_InnerCell_DrawsFrameInsideGrid()
        {
            // Arrange, Act & Assert
            AssertHint("d3", 47);
        }

        // D15: The hint in h8: the grid lines also go along the right and the lower edge, so the interior is 46 x 46.
        [TestMethod]
        public void DrawHint_CornerH8_DrawsFrameInsideGrid()
        {
            // Arrange, Act & Assert
            AssertHint("h8", 46);
        }

        // D16: Black, values -0.25, 0.125 and 0.5: the worst move has WorstColor, the best one BestColor, the middle one
        // (share 0.375 / 0.75 = 0.5) the colour 70 + 92.5 = 162.5, rounded to even 162; 130 + 5 = 135; 180 - 90 = 90.
        [TestMethod]
        public void DrawHeatMap_BlackThreeValues_ColorsFromWorstToBest()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("d3", "c4", "h8"), new[] { -0.25, 0.125, 0.5 }, PlayerColor.Black,
                BoardOverlay.WorstColor, Color.FromArgb(162, 135, 90), BoardOverlay.BestColor);
        }

        // D16: White, the same values: the gain has the opposite sign, so the order of the colours is reversed.
        [TestMethod]
        public void DrawHeatMap_WhiteThreeValues_ColorsReversed()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("d3", "c4", "h8"), new[] { -0.25, 0.125, 0.5 }, PlayerColor.White,
                BoardOverlay.BestColor, Color.FromArgb(162, 135, 90), BoardOverlay.WorstColor);
        }

        // D16: The colour is linear in the value, not in the order: -1, -0.6 and 1 give the share 0.2 for the middle move:
        // 70 + 37 = 107; 130 + 2 = 132; 180 - 36 = 144.
        [TestMethod]
        public void DrawHeatMap_UnevenValues_ColorIsLinear()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("a1", "c4", "h8"), new[] { -1.0, -0.6, 1.0 }, PlayerColor.Black,
                BoardOverlay.WorstColor, Color.FromArgb(107, 132, 144), BoardOverlay.BestColor);
        }

        // D16: Equal values: every cell has BestColor.
        [TestMethod]
        public void DrawHeatMap_EqualValues_AllBestColor()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("d3", "c4", "f5"), new[] { -0.3, -0.3, -0.3 }, PlayerColor.Black,
                BoardOverlay.BestColor, BoardOverlay.BestColor, BoardOverlay.BestColor);
        }

        // D16: One value is the best one.
        [TestMethod]
        public void DrawHeatMap_OneValue_BestColor()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("d3"), new[] { -2.0 }, PlayerColor.Black, BoardOverlay.BestColor);
        }

        // D16: The difference of the greatest finite values is infinite, but the colours are still the worst, the middle
        // and the best one.
        [TestMethod]
        public void DrawHeatMap_GreatestFiniteValues_ColorsFromWorstToBest()
        {
            // Arrange, Act & Assert
            AssertHeatMap(Moves("d3", "c4", "f5"), new[] { double.MinValue, 0.0, double.MaxValue }, PlayerColor.Black,
                BoardOverlay.WorstColor, Color.FromArgb(162, 135, 90), BoardOverlay.BestColor);
        }

        // D16: The text is the gain of the side: -0.5 for white looks as 0.5 for black and differs from 0.5 for white.
        [TestMethod]
        public void DrawHeatMap_White_TextHasOppositeSign()
        {
            // Arrange
            Move[] moves = Moves("d3");

            // Act
            int[] blackGain = DrawHeatMap(moves, new[] { 0.5 }, PlayerColor.Black);
            int[] whiteGain = DrawHeatMap(moves, new[] { -0.5 }, PlayerColor.White);
            int[] whiteLoss = DrawHeatMap(moves, new[] { 0.5 }, PlayerColor.White);

            // Assert
            CollectionAssert.AreEqual(blackGain, whiteGain);
            CollectionAssert.AreNotEqual(blackGain, whiteLoss);
        }

        // D16: The text has two decimal places, and a value rounded to zero has no sign: 0.501 looks as 0.5, -0.001 as 0.
        [TestMethod]
        public void DrawHeatMap_RoundedValues_SameText()
        {
            // Arrange
            Move[] moves = Moves("d3");

            // Act
            int[] half = DrawHeatMap(moves, new[] { 0.5 }, PlayerColor.Black);
            int[] nearHalf = DrawHeatMap(moves, new[] { 0.501 }, PlayerColor.Black);
            int[] zero = DrawHeatMap(moves, new[] { 0.0 }, PlayerColor.Black);
            int[] nearZero = DrawHeatMap(moves, new[] { -0.001 }, PlayerColor.Black);

            // Assert
            CollectionAssert.AreEqual(half, nearHalf);
            CollectionAssert.AreEqual(zero, nearZero);
            CollectionAssert.AreNotEqual(half, zero);
        }

        // D16: The text does not depend on the culture: the picture is the same with a decimal comma in the current culture.
        [TestMethod]
        public void DrawHeatMap_CultureWithDecimalComma_SameText()
        {
            // Arrange
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
                int[] expected = DrawHeatMap(Moves("d3"), new[] { 0.5 }, PlayerColor.Black);
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

                // Act
                int[] actual = DrawHeatMap(Moves("d3"), new[] { 0.5 }, PlayerColor.Black);

                // Assert
                CollectionAssert.AreEqual(expected, actual);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        // D16: A text wider than the cell stays inside it: the pixels outside the interior are unchanged.
        [TestMethod]
        public void DrawHeatMap_LongText_StaysInsideCell()
        {
            // Arrange
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawHeatMap(Moves("d3"), new[] { 123456789012.0 }, PlayerColor.Black);

            // Assert
            CollectionAssert.AreNotEqual(before, after);
            AssertUnchangedOutside(before, after, Interior(Move.Parse("d3")));
        }

        // D16: Empty arrays draw nothing.
        [TestMethod]
        public void DrawHeatMap_EmptyArrays_KeepsPicture()
        {
            // Arrange
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawHeatMap(new Move[0], new double[0], PlayerColor.Black);

            // Assert
            CollectionAssert.AreEqual(before, after);
        }

        // D16: Every method of the overlay restores the smoothing mode, the text hint and the clip of the Graphics
        // and does not change the arrays.
        [TestMethod]
        public void DrawMethods_GraphicsAndArrays_AreKept()
        {
            // Arrange
            Move[] moves = Moves("d3", "c4");
            double[] values = { 0.25, -0.5 };
            var clip = new RectangleF(5, 5, 300, 310);
            var methods = new Action<Graphics>[]
            {
                graphics => BoardOverlay.DrawValidMoves(graphics, Bounds, moves),
                graphics => BoardOverlay.DrawLastMove(graphics, Bounds, moves[0]),
                graphics => BoardOverlay.DrawHint(graphics, Bounds, moves[0]),
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, moves, values, PlayerColor.Black),
            };

            foreach (SmoothingMode smoothing in new[] { SmoothingMode.None, SmoothingMode.AntiAlias })
            {
                foreach (Action<Graphics> method in methods)
                {
                    using (var bitmap = new Bitmap(ImageWidth, ImageHeight))
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.SmoothingMode = smoothing;
                        graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixel;
                        graphics.SetClip(clip);

                        // Act
                        method(graphics);

                        // Assert
                        Assert.AreEqual(smoothing, graphics.SmoothingMode);
                        Assert.AreEqual(TextRenderingHint.SingleBitPerPixel, graphics.TextRenderingHint);
                        Assert.AreEqual(clip, graphics.ClipBounds);
                    }
                }
            }

            CollectionAssert.AreEqual(Moves("d3", "c4"), moves);
            CollectionAssert.AreEqual(new[] { 0.25, -0.5 }, values);
        }

        // D17: A null graphics is rejected by every method.
        [TestMethod]
        public void DrawMethods_NullGraphics_ThrowArgumentNullException()
        {
            // Arrange
            Move[] moves = Moves("d3");

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => BoardOverlay.DrawValidMoves(null, Bounds, moves));
            Assert.ThrowsException<ArgumentNullException>(() => BoardOverlay.DrawLastMove(null, Bounds, moves[0]));
            Assert.ThrowsException<ArgumentNullException>(() => BoardOverlay.DrawHint(null, Bounds, moves[0]));
            Assert.ThrowsException<ArgumentNullException>(
                () => BoardOverlay.DrawHeatMap(null, Bounds, moves, new[] { 0.5 }, PlayerColor.Black));
        }

        // D17: A null array is rejected.
        [TestMethod]
        public void DrawMethods_NullArray_ThrowArgumentNullException()
        {
            // Arrange, Act & Assert
            AssertRejected<ArgumentNullException>(graphics => BoardOverlay.DrawValidMoves(graphics, Bounds, null));
            AssertRejected<ArgumentNullException>(
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, null, new[] { 0.5 }, PlayerColor.Black));
            AssertRejected<ArgumentNullException>(
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, Moves("d3"), null, PlayerColor.Black));
        }

        // D17: Bounds 7 x 100 and 100 x 7 are rejected by every method.
        [TestMethod]
        public void DrawMethods_SideBelowEight_ThrowArgumentException()
        {
            // Arrange
            Move[] moves = Moves("d3");

            foreach (Rectangle bounds in new[] { new Rectangle(0, 0, 7, 100), new Rectangle(0, 0, 100, 7) })
            {
                // Act & Assert
                AssertRejected<ArgumentException>(graphics => BoardOverlay.DrawValidMoves(graphics, bounds, moves));
                AssertRejected<ArgumentException>(graphics => BoardOverlay.DrawLastMove(graphics, bounds, moves[0]));
                AssertRejected<ArgumentException>(graphics => BoardOverlay.DrawHint(graphics, bounds, moves[0]));
                AssertRejected<ArgumentException>(
                    graphics => BoardOverlay.DrawHeatMap(graphics, bounds, moves, new[] { 0.5 }, PlayerColor.Black));
            }
        }

        // D17: Arrays of different lengths are rejected, and nothing is drawn.
        [TestMethod]
        public void DrawHeatMap_DifferentLengths_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            AssertRejected<ArgumentException>(
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, Moves("d3", "c4"), new[] { 0.5 }, PlayerColor.Black));
            AssertRejected<ArgumentException>(
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, Moves("d3"), new[] { 0.5, 0.25 }, PlayerColor.Black));
        }

        // D17: A side that is neither Black nor White is rejected, and nothing is drawn.
        [TestMethod]
        public void DrawHeatMap_UnknownColor_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            AssertRejected<ArgumentException>(
                graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, Moves("d3"), new[] { 0.5 }, (PlayerColor)0));
        }

        // D17: NaN and both infinities are rejected, also after a finite value, and nothing is drawn.
        [TestMethod]
        public void DrawHeatMap_NotFiniteValue_ThrowsArgumentException()
        {
            foreach (double value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            {
                // Arrange, Act & Assert
                AssertRejected<ArgumentException>(
                    graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, Moves("d3", "c4"), new[] { 0.5, value }, PlayerColor.Black));
            }
        }

        private static void AssertLastMove(string cell, Color disc)
        {
            // Arrange
            Move move = Move.Parse(cell);
            Point centre = Centre(move);
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawImage(graphics => BoardOverlay.DrawLastMove(graphics, Bounds, move));

            // Assert
            AssertCircles(before, after, new[] { move }, 2.5, 6.5, BoardOverlay.LastMoveColor);
            foreach (int offset in new[] { -10, 10 })
            {
                AssertPixel(disc.ToArgb(), after, centre.X + offset, centre.Y);
                AssertPixel(disc.ToArgb(), after, centre.X, centre.Y + offset);
            }
        }

        // The pixels within the inner radius of the centres have the colour, the ones beyond the outer radius are unchanged.
        private static void AssertCircles(int[] before, int[] after, Move[] moves, double inner, double outer, Color color)
        {
            Point[] centres = Array.ConvertAll(moves, Centre);
            for (int y = 0; y < ImageHeight; y++)
            {
                for (int x = 0; x < ImageWidth; x++)
                {
                    double distance = double.MaxValue;
                    foreach (Point centre in centres)
                    {
                        double dx = x - centre.X;
                        double dy = y - centre.Y;
                        distance = Math.Min(distance, Math.Sqrt(dx * dx + dy * dy));
                    }

                    if (distance <= inner)
                    {
                        AssertPixel(color.ToArgb(), after, x, y);
                    }
                    else if (distance > outer)
                    {
                        AssertPixel(PixelAt(before, x, y), after, x, y);
                    }
                }
            }
        }

        private static void AssertHint(string cell, int interiorSide)
        {
            // Arrange
            Move move = Move.Parse(cell);
            Rectangle interior = Interior(move);
            Rectangle inside = Rectangle.Inflate(interior, -4, -4);
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawImage(graphics =>
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                BoardOverlay.DrawHint(graphics, Bounds, move);
            });

            // Assert
            Assert.AreEqual(new Size(interiorSide, interiorSide), interior.Size);
            for (int y = 0; y < ImageHeight; y++)
            {
                for (int x = 0; x < ImageWidth; x++)
                {
                    bool isFrame = interior.Contains(x, y) && !inside.Contains(x, y);
                    AssertPixel(isFrame ? BoardOverlay.HintColor.ToArgb() : PixelAt(before, x, y), after, x, y);
                }
            }
        }

        // Every cell is filled with its colour up to the corners of the interior and has black pixels of the text in the middle;
        // the pixels outside the interiors, the grid lines included, are unchanged.
        private static void AssertHeatMap(Move[] moves, double[] values, PlayerColor side, params Color[] colors)
        {
            // Arrange
            int[] before = DrawImage(graphics => { });

            // Act
            int[] after = DrawHeatMap(moves, values, side);

            // Assert
            for (int index = 0; index < moves.Length; index++)
            {
                Rectangle interior = Interior(moves[index]);
                int expected = colors[index].ToArgb();
                AssertPixel(expected, after, interior.X, interior.Y);
                AssertPixel(expected, after, interior.Right - 1, interior.Y);
                AssertPixel(expected, after, interior.X, interior.Bottom - 1);
                AssertPixel(expected, after, interior.Right - 1, interior.Bottom - 1);
                AssertPixel(expected, after, interior.X + interior.Width / 2, interior.Y + 4);
                Assert.IsTrue(CountDarkPixels(after, Rectangle.Inflate(interior, 0, -14)) >= 10, "Text of " + moves[index]);
            }

            AssertUnchangedOutside(before, after, Array.ConvertAll(moves, Interior));
        }

        private static void AssertUnchangedOutside(int[] before, int[] after, params Rectangle[] areas)
        {
            for (int y = 0; y < ImageHeight; y++)
            {
                for (int x = 0; x < ImageWidth; x++)
                {
                    if (!Array.Exists(areas, area => area.Contains(x, y)))
                    {
                        AssertPixel(PixelAt(before, x, y), after, x, y);
                    }
                }
            }
        }

        // The method throws exactly the given exception and draws nothing.
        private static void AssertRejected<T>(Action<Graphics> draw)
            where T : Exception
        {
            int[] before = DrawImage(graphics => { });
            int[] after = DrawImage(graphics => Assert.ThrowsException<T>(() => draw(graphics)));
            CollectionAssert.AreEqual(before, after);
        }

        private static int CountDarkPixels(int[] pixels, Rectangle area)
        {
            int count = 0;
            for (int y = area.Y; y < area.Bottom; y++)
            {
                for (int x = area.X; x < area.Right; x++)
                {
                    Color color = Color.FromArgb(PixelAt(pixels, x, y));
                    if (color.R < 64 && color.G < 64 && color.B < 64)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private static int[] DrawHeatMap(Move[] moves, double[] values, PlayerColor side)
        {
            return DrawImage(graphics => BoardOverlay.DrawHeatMap(graphics, Bounds, moves, values, side));
        }

        // Draws the initial position and then the overlay into a new bitmap and returns its pixels row by row.
        private static int[] DrawImage(Action<Graphics> overlay)
        {
            using (var bitmap = new Bitmap(ImageWidth, ImageHeight))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    BoardRenderer.Draw(graphics, Bounds, Board.CreateInitial());
                    overlay(graphics);
                }

                BitmapData data = bitmap.LockBits(
                    new Rectangle(0, 0, ImageWidth, ImageHeight), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    var pixels = new int[ImageWidth * ImageHeight];
                    Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                    return pixels;
                }
                finally
                {
                    bitmap.UnlockBits(data);
                }
            }
        }

        // The pixels of a cell without the grid lines: one line at the left and the upper edge, and in the last column and row
        // one more at the right and the lower edge.
        private static Rectangle Interior(Move move)
        {
            return new Rectangle(18 + move.Column * Cell + 1, 9 + move.Row * Cell + 1,
                move.Column == 7 ? Cell - 2 : Cell - 1, move.Row == 7 ? Cell - 2 : Cell - 1);
        }

        private static Point Centre(Move move)
        {
            return new Point(18 + move.Column * Cell + Cell / 2, 9 + move.Row * Cell + Cell / 2);
        }

        private static Move[] Moves(params string[] cells)
        {
            return Array.ConvertAll(cells, Move.Parse);
        }

        private static int PixelAt(int[] pixels, int x, int y)
        {
            return pixels[y * ImageWidth + x];
        }

        private static void AssertPixel(int expected, int[] pixels, int x, int y)
        {
            int actual = PixelAt(pixels, x, y);
            if (expected != actual)
            {
                Assert.Fail("Pixel (" + x + ", " + y + "): expected " + Color.FromArgb(expected) + ", actual " + Color.FromArgb(actual));
            }
        }
    }
}
