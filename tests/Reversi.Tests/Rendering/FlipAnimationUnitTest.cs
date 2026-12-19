using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.Rendering;

namespace Reversi.Tests.Rendering
{
    // The pictures are 420 x 402; the bounds give a board of side 384 from (18, 9) with cells of 48 and discs of 36.
    [TestClass]
    public class FlipAnimationUnitTest
    {
        private const int ImageWidth = 420;
        private const int ImageHeight = 402;
        private const int Cell = 48;

        private static readonly Rectangle Bounds = new Rectangle(10, 6, 400, 390);

        // Cells of the odd side 25.
        private static readonly Rectangle OddBounds = new Rectangle(3, 2, 205, 201);

        // D18: Advance goes through the frames 0 to FrameCount = 10; IsFinished is true in the last one only;
        // one more Advance changes nothing.
        [TestMethod]
        public void Advance_AllFrames_FinishesAtFrameCount()
        {
            // Arrange
            var animation = new FlipAnimation(NewBoard(), Flips());

            for (int frame = 0; frame < 10; frame++)
            {
                Assert.AreEqual(frame, animation.Frame);
                Assert.IsFalse(animation.IsFinished, "Frame " + frame);

                // Act
                animation.Advance();
            }

            // Assert
            Assert.AreEqual(10, FlipAnimation.FrameCount);
            Assert.AreEqual(10, animation.Frame);
            Assert.IsTrue(animation.IsFinished);
            animation.Advance();
            Assert.AreEqual(10, animation.Frame);
            Assert.IsTrue(animation.IsFinished);
        }

        // D18: The animation keeps copies: after changes of the given board and array every frame is drawn as before.
        [TestMethod]
        public void Draw_ArgumentsChangedAfterCreation_SamePictures()
        {
            // Arrange
            Board board = NewBoard();
            Move[] flips = Flips();
            var changed = new FlipAnimation(board, flips);
            var untouched = new FlipAnimation(NewBoard(), Flips());

            // Act
            foreach (Move move in Flips())
            {
                board[move.Row, move.Column] = null;
            }

            for (int index = 0; index < flips.Length; index++)
            {
                flips[index] = Move.Parse("c6");
            }

            // Assert
            for (int frame = 0; frame <= FlipAnimation.FrameCount; frame++)
            {
                CollectionAssert.AreEqual(DrawFrame(untouched), DrawFrame(changed), "Frame " + frame);
                untouched.Advance();
                changed.Advance();
            }
        }

        // D18: Draw does not change the frame, the given board and array and the smoothing mode of the Graphics.
        [TestMethod]
        public void Draw_AnyFrame_KeepsStateAndArguments()
        {
            // Arrange
            Board board = NewBoard();
            Move[] flips = Flips();
            var animation = new FlipAnimation(board, flips);
            animation.Advance();

            foreach (SmoothingMode smoothing in new[] { SmoothingMode.None, SmoothingMode.AntiAlias })
            {
                using (var bitmap = new Bitmap(ImageWidth, ImageHeight))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = smoothing;

                    // Act
                    animation.Draw(graphics, Bounds);

                    // Assert
                    Assert.AreEqual(smoothing, graphics.SmoothingMode);
                }
            }

            Assert.AreEqual(1, animation.Frame);
            Assert.AreEqual(NewBoard(), board);
            CollectionAssert.AreEqual(Flips(), flips);
        }

        // D19: Frame 0 over the new board is the picture of the board before the flips, for cells of 48 and 25,
        // the corner cells a1 and h8 included.
        [TestMethod]
        public void Draw_FirstFrame_EqualsBoardBeforeFlips()
        {
            foreach (Rectangle bounds in new[] { Bounds, OddBounds })
            {
                // Arrange
                FlipAnimation animation = AtFrame(0);
                int[] expected = DrawImage(bounds, OldBoard(), graphics => { });

                // Act
                int[] actual = DrawImage(bounds, NewBoard(), graphics => animation.Draw(graphics, bounds));

                // Assert
                CollectionAssert.AreEqual(expected, actual, bounds.ToString());
            }
        }

        // D19: The last frame over the new board is the picture of the new board.
        [TestMethod]
        public void Draw_LastFrame_EqualsNewBoard()
        {
            foreach (Rectangle bounds in new[] { Bounds, OddBounds })
            {
                // Arrange
                FlipAnimation animation = AtFrame(FlipAnimation.FrameCount);
                int[] expected = DrawImage(bounds, NewBoard(), graphics => { });

                // Act
                int[] actual = DrawImage(bounds, NewBoard(), graphics => animation.Draw(graphics, bounds));

                // Assert
                Assert.IsTrue(animation.IsFinished);
                CollectionAssert.AreEqual(expected, actual, bounds.ToString());
            }
        }

        // D20: Frame 3: a disc of the previous colour, 36 high and round(36 * 0.4) = 14 wide.
        [TestMethod]
        public void Draw_Frame3_NarrowDiscOfPreviousColor()
        {
            // Arrange, Act & Assert
            AssertNarrowDiscs(3, OldBoard());
        }

        // D20: Frame 5, the middle: no disc, the interiors of the flipped cells have BoardColor.
        [TestMethod]
        public void Draw_Frame5_NoDisc()
        {
            // Arrange
            FlipAnimation animation = AtFrame(5);

            // Act
            int[] pixels = DrawFrame(animation);

            // Assert
            foreach (Move move in Flips())
            {
                Rectangle interior = Interior(move);
                for (int y = interior.Y; y < interior.Bottom; y++)
                {
                    for (int x = interior.X; x < interior.Right; x++)
                    {
                        AssertPixel(BoardRenderer.BoardColor, pixels, x, y, "Cell " + move);
                    }
                }
            }

            AssertOtherPixelsUnchanged(pixels);
        }

        // D20: Frame 7: a disc of the new colour of the same size as in frame 3.
        [TestMethod]
        public void Draw_Frame7_NarrowDiscOfNewColor()
        {
            // Arrange, Act & Assert
            AssertNarrowDiscs(7, NewBoard());
        }

        // D21: A null board and a null array are rejected by the constructor.
        [TestMethod]
        public void Constructor_NullArguments_ThrowArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new FlipAnimation(null, Flips()));
            Assert.ThrowsException<ArgumentNullException>(() => new FlipAnimation(NewBoard(), null));
        }

        // D21: An empty array of flips is rejected.
        [TestMethod]
        public void Constructor_EmptyFlips_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new FlipAnimation(NewBoard(), new Move[0]));
        }

        // D21: A flip in a cell that is empty on the board is rejected, also after a correct one.
        [TestMethod]
        public void Constructor_EmptyCellInFlips_ThrowsArgumentException()
        {
            // Arrange
            Move[] flips = { Move.Parse("d4"), Move.Parse("c6") };

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new FlipAnimation(NewBoard(), flips));
        }

        // D21: Draw rejects a null graphics.
        [TestMethod]
        public void Draw_NullGraphics_ThrowsArgumentNullException()
        {
            // Arrange
            FlipAnimation animation = AtFrame(0);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => animation.Draw(null, Bounds));
        }

        // D21: Draw rejects bounds 7 x 100 and 100 x 7 and draws nothing.
        [TestMethod]
        public void Draw_SideBelowEight_ThrowsArgumentException()
        {
            // Arrange
            FlipAnimation animation = AtFrame(0);
            int[] before = DrawImage(Bounds, NewBoard(), graphics => { });

            foreach (Rectangle bounds in new[] { new Rectangle(0, 0, 7, 100), new Rectangle(0, 0, 100, 7) })
            {
                // Act
                int[] after = DrawImage(Bounds, NewBoard(),
                    graphics => Assert.ThrowsException<ArgumentException>(() => animation.Draw(graphics, bounds)));

                // Assert
                CollectionAssert.AreEqual(before, after);
            }
        }

        // In every flipped cell the centre and the points 5 to the sides and 15 up and down have the disc colour of the board;
        // the points 10 to the sides, inside a full disc, have BoardColor. The other cells and the grid are unchanged.
        private static void AssertNarrowDiscs(int frame, Board colors)
        {
            // Arrange
            FlipAnimation animation = AtFrame(frame);

            // Act
            int[] pixels = DrawFrame(animation);

            // Assert
            Assert.AreEqual(frame, animation.Frame);
            foreach (Move move in Flips())
            {
                Color disc = colors[move.Row, move.Column] == PlayerColor.Black
                    ? BoardRenderer.BlackDiscColor
                    : BoardRenderer.WhiteDiscColor;
                int x = 18 + move.Column * Cell + Cell / 2;
                int y = 9 + move.Row * Cell + Cell / 2;
                string message = "Cell " + move;
                AssertPixel(disc, pixels, x, y, message);
                foreach (int sign in new[] { -1, 1 })
                {
                    AssertPixel(disc, pixels, x + sign * 5, y, message);
                    AssertPixel(disc, pixels, x, y + sign * 15, message);
                    AssertPixel(BoardRenderer.BoardColor, pixels, x + sign * 10, y, message);
                    AssertPixel(BoardRenderer.BoardColor, pixels, x, y + sign * 20, message);
                }
            }

            AssertOtherPixelsUnchanged(pixels);
        }

        private static void AssertOtherPixelsUnchanged(int[] pixels)
        {
            int[] board = DrawImage(Bounds, NewBoard(), graphics => { });
            Rectangle[] interiors = Array.ConvertAll(Flips(), Interior);
            for (int y = 0; y < ImageHeight; y++)
            {
                for (int x = 0; x < ImageWidth; x++)
                {
                    if (!Array.Exists(interiors, area => area.Contains(x, y)))
                    {
                        AssertPixel(Color.FromArgb(board[y * ImageWidth + x]), pixels, x, y, "Outside the flips");
                    }
                }
            }
        }

        // The board after a move: the flipped cells are the corners a1 and h8 and the cells d4 and e4; c4 was not flipped.
        private static Board NewBoard()
        {
            var board = new Board();
            board[0, 0] = PlayerColor.Black;
            board[7, 7] = PlayerColor.White;
            board[3, 3] = PlayerColor.Black;
            board[3, 4] = PlayerColor.White;
            board[3, 2] = PlayerColor.Black;
            return board;
        }

        // The same board with the opposite colours in the flipped cells.
        private static Board OldBoard()
        {
            Board board = NewBoard();
            foreach (Move move in Flips())
            {
                board[move.Row, move.Column] = Rules.Opponent(board[move.Row, move.Column].Value);
            }

            return board;
        }

        private static Move[] Flips()
        {
            return new[] { Move.Parse("a1"), Move.Parse("d4"), Move.Parse("e4"), Move.Parse("h8") };
        }

        private static FlipAnimation AtFrame(int frame)
        {
            var animation = new FlipAnimation(NewBoard(), Flips());
            for (int index = 0; index < frame; index++)
            {
                animation.Advance();
            }

            return animation;
        }

        private static int[] DrawFrame(FlipAnimation animation)
        {
            return DrawImage(Bounds, NewBoard(), graphics => animation.Draw(graphics, Bounds));
        }

        // Draws the board and then the overlay into a new bitmap and returns its pixels row by row.
        private static int[] DrawImage(Rectangle bounds, Board board, Action<Graphics> overlay)
        {
            using (var bitmap = new Bitmap(ImageWidth, ImageHeight))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    BoardRenderer.Draw(graphics, bounds, board);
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

        // The pixels of a cell without the grid lines, which in the last column and row also go along the far edge.
        private static Rectangle Interior(Move move)
        {
            return new Rectangle(18 + move.Column * Cell + 1, 9 + move.Row * Cell + 1,
                move.Column == 7 ? Cell - 2 : Cell - 1, move.Row == 7 ? Cell - 2 : Cell - 1);
        }

        private static void AssertPixel(Color expected, int[] pixels, int x, int y, string message)
        {
            int actual = pixels[y * ImageWidth + x];
            if (expected.ToArgb() != actual)
            {
                Assert.Fail(message + " at (" + x + ", " + y + "): expected " + expected + ", actual " + Color.FromArgb(actual));
            }
        }
    }
}
