using System;
using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.Rendering;

namespace Reversi.Tests.Rendering
{
    [TestClass]
    public class BoardRendererUnitTest
    {
        // D01: For 200 x 200 at (0, 0) the board is the whole square of side 200.
        [TestMethod]
        public void GetBoardBounds_Square200_ReturnsWholeSquare()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 200, 200);

            // Act
            Rectangle board = BoardRenderer.GetBoardBounds(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(0, 0, 200, 200), board);
        }

        // D01: For 203 x 160 at (10, 20) the side is 160 / 8 * 8 = 160, centred: x = 10 + (203 - 160) / 2 = 31, y = 20.
        [TestMethod]
        public void GetBoardBounds_Offset203x160_ReturnsCentredSquare()
        {
            // Arrange
            var bounds = new Rectangle(10, 20, 203, 160);

            // Act
            Rectangle board = BoardRenderer.GetBoardBounds(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(31, 20, 160, 160), board);
        }

        // D01: For 205 x 205 the side is 205 / 8 * 8 = 200 and the square is centred: x = y = (205 - 200) / 2 = 2.
        [TestMethod]
        public void GetBoardBounds_Square205_RoundsSideDownToMultipleOfEight()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 205, 205);

            // Act
            Rectangle board = BoardRenderer.GetBoardBounds(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(2, 2, 200, 200), board);
        }

        // D01: Cells of 200 x 200 have side 25: (0, 0), (0, 7), (7, 0) and (7, 7) are the corner cells.
        [TestMethod]
        public void GetCellBounds_Square200Corners_ReturnsExactCells()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 200, 200);

            // Act
            Rectangle topLeft = BoardRenderer.GetCellBounds(bounds, 0, 0);
            Rectangle topRight = BoardRenderer.GetCellBounds(bounds, 0, 7);
            Rectangle bottomLeft = BoardRenderer.GetCellBounds(bounds, 7, 0);
            Rectangle bottomRight = BoardRenderer.GetCellBounds(bounds, 7, 7);

            // Assert
            Assert.AreEqual(new Rectangle(0, 0, 25, 25), topLeft);
            Assert.AreEqual(new Rectangle(175, 0, 25, 25), topRight);
            Assert.AreEqual(new Rectangle(0, 175, 25, 25), bottomLeft);
            Assert.AreEqual(new Rectangle(175, 175, 25, 25), bottomRight);
        }

        // D01: Cells of 203 x 160 at (10, 20) have side 20 from (31, 20): row is the y step, column the x step.
        [TestMethod]
        public void GetCellBounds_Offset203x160_ReturnsExactCells()
        {
            // Arrange
            var bounds = new Rectangle(10, 20, 203, 160);

            // Act
            Rectangle first = BoardRenderer.GetCellBounds(bounds, 0, 0);
            Rectangle last = BoardRenderer.GetCellBounds(bounds, 7, 7);
            Rectangle middle = BoardRenderer.GetCellBounds(bounds, 3, 5);

            // Assert
            Assert.AreEqual(new Rectangle(31, 20, 20, 20), first);
            Assert.AreEqual(new Rectangle(171, 160, 20, 20), last);
            Assert.AreEqual(new Rectangle(131, 80, 20, 20), middle);
        }

        // D01: Row -1 and row 8 are rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void GetCellBounds_RowOutside_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 200, 200);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => BoardRenderer.GetCellBounds(bounds, -1, 0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => BoardRenderer.GetCellBounds(bounds, 8, 0));
        }

        // D01: Column -1 and column 8 are rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void GetCellBounds_ColumnOutside_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 200, 200);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => BoardRenderer.GetCellBounds(bounds, 0, -1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => BoardRenderer.GetCellBounds(bounds, 0, 8));
        }

        // D01: Bounds 7 x 100 and 100 x 7 are rejected with ArgumentException by both methods; 8 x 8 is accepted.
        [TestMethod]
        public void GetBoardAndCellBounds_SideBelowEight_ThrowArgumentException()
        {
            // Arrange
            var narrow = new Rectangle(0, 0, 7, 100);
            var low = new Rectangle(0, 0, 100, 7);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetBoardBounds(narrow));
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetBoardBounds(low));
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetCellBounds(narrow, 0, 0));
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetCellBounds(low, 0, 0));
            Assert.AreEqual(new Rectangle(0, 0, 8, 8), BoardRenderer.GetBoardBounds(new Rectangle(0, 0, 8, 8)));
            Assert.AreEqual(new Rectangle(7, 7, 1, 1), BoardRenderer.GetCellBounds(new Rectangle(0, 0, 8, 8), 7, 7));
        }

        // D02: The initial position in 200 x 200: the centre of each of the 64 cells has the disc colour
        // (d4 and e5 white, e4 and d5 black) or BoardColor.
        [TestMethod]
        public void Draw_InitialPosition_CellCentresHaveDiscOrBoardColor()
        {
            // Arrange
            Board board = Board.CreateInitial();

            using (var bitmap = new Bitmap(200, 200))
            {
                // Act
                DrawBoard(bitmap, new Rectangle(0, 0, 200, 200), board);

                // Assert
                for (int row = 0; row < 8; row++)
                {
                    for (int column = 0; column < 8; column++)
                    {
                        Color expected = ExpectedColor(board[row, column]);
                        AssertPixel(expected, bitmap, column * 25 + 12, row * 25 + 12, "Cell " + row + ", " + column);
                    }
                }
            }
        }

        // D02: In an occupied cell the point (cell.X + 2, cell.Y + 2) keeps BoardColor: the disc has a margin of cell / 8.
        [TestMethod]
        public void Draw_InitialPosition_DiscMarginHasBoardColor()
        {
            // Arrange
            Board board = Board.CreateInitial();
            var bounds = new Rectangle(0, 0, 200, 200);

            using (var bitmap = new Bitmap(200, 200))
            {
                // Act
                DrawBoard(bitmap, bounds, board);

                // Assert
                foreach (Move move in new[] { Move.Parse("d4"), Move.Parse("e4"), Move.Parse("d5"), Move.Parse("e5") })
                {
                    Rectangle cell = BoardRenderer.GetCellBounds(bounds, move.Row, move.Column);
                    AssertPixel(BoardRenderer.BoardColor, bitmap, cell.X + 2, cell.Y + 2, "Cell " + move);
                }
            }
        }

        // D02: The grid: vertical lines at x = 0, 25, ..., 175 and x = side - 1 = 199; horizontal lines at the same y.
        [TestMethod]
        public void Draw_InitialPosition_GridLinesHaveGridColor()
        {
            // Arrange
            Board board = Board.CreateInitial();
            int[] lines = { 0, 25, 50, 75, 100, 125, 150, 175, 199 };

            using (var bitmap = new Bitmap(200, 200))
            {
                // Act
                DrawBoard(bitmap, new Rectangle(0, 0, 200, 200), board);

                // Assert
                foreach (int line in lines)
                {
                    AssertPixel(BoardRenderer.GridColor, bitmap, line, 12, "Vertical line " + line);
                    AssertPixel(BoardRenderer.GridColor, bitmap, line, 112, "Vertical line " + line);
                    AssertPixel(BoardRenderer.GridColor, bitmap, 12, line, "Horizontal line " + line);
                    AssertPixel(BoardRenderer.GridColor, bitmap, 112, line, "Horizontal line " + line);
                }
            }
        }

        // D03: Discs in the four corners (a1 and h8 black, h1 and a8 white) and in the centre (d4 and e5 black,
        // e4 and d5 white) inside offset bounds (15, 7, 170, 180): side 168 from (16, 13), cell 21.
        // The centres have the disc colours, an empty cell and the corners of a cell BoardColor, a point outside the board
        // stays untouched.
        [TestMethod]
        public void Draw_CornersAndCentreWithOffset_UsesDiscColors()
        {
            // Arrange
            Board board = CreateCornersAndCentre();
            var bounds = new Rectangle(15, 7, 170, 180);

            using (var bitmap = new Bitmap(200, 200))
            {
                // Act
                DrawBoard(bitmap, bounds, board);

                // Assert
                Assert.AreEqual(new Rectangle(16, 13, 168, 168), BoardRenderer.GetBoardBounds(bounds));
                for (int row = 0; row < 8; row++)
                {
                    for (int column = 0; column < 8; column++)
                    {
                        Rectangle cell = BoardRenderer.GetCellBounds(bounds, row, column);
                        AssertPixel(ExpectedColor(board[row, column]), bitmap, cell.X + cell.Width / 2, cell.Y + cell.Height / 2, "Cell " + row + ", " + column);
                    }
                }

                Rectangle a1 = BoardRenderer.GetCellBounds(bounds, 0, 0);
                AssertPixel(BoardRenderer.BoardColor, bitmap, a1.X + 2, a1.Y + 2, "Margin of a1");
                AssertPixel(BoardRenderer.BoardColor, bitmap, a1.Right - 3, a1.Bottom - 3, "Margin of a1");
                Assert.AreEqual(0, bitmap.GetPixel(5, 5).ToArgb(), "Outside the board");
                Assert.AreEqual(0, bitmap.GetPixel(195, 195).ToArgb(), "Outside the board");
            }
        }

        // D03: Draw does not change the board: ToString before and after is equal.
        [TestMethod]
        public void Draw_CornersAndCentre_KeepsBoard()
        {
            // Arrange
            Board board = CreateCornersAndCentre();
            string before = board.ToString();

            using (var bitmap = new Bitmap(200, 200))
            {
                // Act
                DrawBoard(bitmap, new Rectangle(15, 7, 170, 180), board);
            }

            // Assert
            Assert.AreEqual(before, board.ToString());
        }

        // D04: A null graphics is rejected with ArgumentNullException.
        [TestMethod]
        public void Draw_NullGraphics_ThrowsArgumentNullException()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => BoardRenderer.Draw(null, new Rectangle(0, 0, 200, 200), board));
        }

        // D04: A null board is rejected with ArgumentNullException.
        [TestMethod]
        public void Draw_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            using (var bitmap = new Bitmap(200, 200))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Act & Assert
                Assert.ThrowsException<ArgumentNullException>(() => BoardRenderer.Draw(graphics, new Rectangle(0, 0, 200, 200), null));
            }
        }

        // D04: Bounds 7 x 7 are rejected with ArgumentException and nothing is drawn.
        [TestMethod]
        public void Draw_Bounds7x7_ThrowsArgumentException()
        {
            // Arrange
            Board board = Board.CreateInitial();

            using (var bitmap = new Bitmap(20, 20))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Act & Assert
                    Assert.ThrowsException<ArgumentException>(() => BoardRenderer.Draw(graphics, new Rectangle(0, 0, 7, 7), board));
                }

                Assert.AreEqual(0, bitmap.GetPixel(3, 3).ToArgb());
            }
        }

        // D12: Bounds 203 x 160 at (10, 20): the board is 160 x 160 from (31, 20) with cells of 20. The four corner pixels
        // of each of the 64 cells belong to this cell.
        [TestMethod]
        public void GetMoveAt_CornerPixelsOfEveryCell_ReturnsCell()
        {
            // Arrange
            var bounds = new Rectangle(10, 20, 203, 160);

            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    int left = 31 + 20 * column;
                    int top = 20 + 20 * row;
                    foreach (Point point in new[]
                    {
                        new Point(left, top), new Point(left + 19, top), new Point(left, top + 19), new Point(left + 19, top + 19),
                    })
                    {
                        // Act
                        Move? move = BoardRenderer.GetMoveAt(bounds, point);

                        // Assert
                        Assert.AreEqual(new Move(row, column), move, point.ToString());
                    }
                }
            }
        }

        // D12: The neighbours of the point (50, 39), the last pixel of a1: x + 1 is b1, y + 1 is a2.
        [TestMethod]
        public void GetMoveAt_BorderOfCells_SwitchesCell()
        {
            // Arrange
            var bounds = new Rectangle(10, 20, 203, 160);

            // Act & Assert
            Assert.AreEqual(Move.Parse("a1"), BoardRenderer.GetMoveAt(bounds, new Point(50, 39)));
            Assert.AreEqual(Move.Parse("b1"), BoardRenderer.GetMoveAt(bounds, new Point(51, 39)));
            Assert.AreEqual(Move.Parse("a2"), BoardRenderer.GetMoveAt(bounds, new Point(50, 40)));
            Assert.AreEqual(Move.Parse("b2"), BoardRenderer.GetMoveAt(bounds, new Point(51, 40)));
        }

        // D12: The points next to the square of the board on its four sides, in the margins of the bounds
        // and outside the bounds give null.
        [TestMethod]
        public void GetMoveAt_OutsideBoard_ReturnsNull()
        {
            // Arrange
            var bounds = new Rectangle(10, 20, 203, 160);

            foreach (Point point in new[]
            {
                new Point(30, 100), new Point(191, 100), new Point(100, 19), new Point(100, 180),
                new Point(10, 20), new Point(212, 179), new Point(0, 0), new Point(-100, -100), new Point(1000, 1000),
            })
            {
                // Act
                Move? move = BoardRenderer.GetMoveAt(bounds, point);

                // Assert
                Assert.IsNull(move, point.ToString());
            }
        }

        // D12: Bounds 7 x 100 and 100 x 7 are rejected with ArgumentException.
        [TestMethod]
        public void GetMoveAt_SideBelowEight_ThrowsArgumentException()
        {
            // Arrange
            var point = new Point(3, 3);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetMoveAt(new Rectangle(0, 0, 7, 100), point));
            Assert.ThrowsException<ArgumentException>(() => BoardRenderer.GetMoveAt(new Rectangle(0, 0, 100, 7), point));
        }

        // Draws the board into the bitmap through Graphics.FromImage.
        private static void DrawBoard(Bitmap bitmap, Rectangle bounds, Board board)
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                BoardRenderer.Draw(graphics, bounds, board);
            }
        }

        // Corners a1 and h8 black, h1 and a8 white; centre d4 and e5 black, e4 and d5 white.
        private static Board CreateCornersAndCentre()
        {
            var board = new Board();
            board[0, 0] = PlayerColor.Black;
            board[0, 7] = PlayerColor.White;
            board[7, 0] = PlayerColor.White;
            board[7, 7] = PlayerColor.Black;
            board[3, 3] = PlayerColor.Black;
            board[3, 4] = PlayerColor.White;
            board[4, 3] = PlayerColor.White;
            board[4, 4] = PlayerColor.Black;
            return board;
        }

        // The colour of the centre of a cell with the given disc.
        private static Color ExpectedColor(PlayerColor? disc)
        {
            if (!disc.HasValue)
            {
                return BoardRenderer.BoardColor;
            }

            return disc.Value == PlayerColor.Black ? BoardRenderer.BlackDiscColor : BoardRenderer.WhiteDiscColor;
        }

        // Asserts that the pixel has exactly the expected colour.
        private static void AssertPixel(Color expected, Bitmap bitmap, int x, int y, string message)
        {
            Assert.AreEqual(expected.ToArgb(), bitmap.GetPixel(x, y).ToArgb(), message + " at (" + x + ", " + y + ")");
        }
    }
}
