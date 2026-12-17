using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class BoardUnitTest
    {
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        private const string MixedText =
            "B......W\n" +
            "........\n" +
            "..BW....\n" +
            "...WB...\n" +
            "...BW...\n" +
            "....B...\n" +
            "........\n" +
            "W......B";

        // C01: The initial board has d4 and e5 white, e4 and d5 black.
        [TestMethod]
        public void CreateInitial_CenterCells_D4E5WhiteE4D5Black()
        {
            // Arrange

            // Act
            Board board = Board.CreateInitial();

            // Assert
            Assert.AreEqual(PlayerColor.White, board[3, 3]);
            Assert.AreEqual(PlayerColor.White, board[4, 4]);
            Assert.AreEqual(PlayerColor.Black, board[3, 4]);
            Assert.AreEqual(PlayerColor.Black, board[4, 3]);
        }

        // C01: The other 60 cells of the initial board are empty.
        [TestMethod]
        public void CreateInitial_OtherCells_AreEmpty()
        {
            // Arrange
            Board board = Board.CreateInitial();
            int empty = 0;

            // Act
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    if (board[row, column] == null)
                    {
                        empty++;
                    }
                }
            }

            // Assert
            Assert.AreEqual(60, empty);
        }

        // C01: The initial board has 2 black and 2 white discs.
        [TestMethod]
        public void Count_InitialBoard_TwoBlackAndTwoWhite()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act
            int black = board.Count(PlayerColor.Black);
            int white = board.Count(PlayerColor.White);

            // Assert
            Assert.AreEqual(2, black);
            Assert.AreEqual(2, white);
        }

        // C12: The default constructor creates an empty board.
        [TestMethod]
        public void Constructor_Default_CreatesEmptyBoard()
        {
            // Arrange

            // Act
            var board = new Board();

            // Assert
            Assert.AreEqual(0, board.Count(PlayerColor.Black));
            Assert.AreEqual(0, board.Count(PlayerColor.White));
            Assert.IsNull(board[0, 0]);
            Assert.IsNull(board[7, 7]);
        }

        // C12: The indexer stores a colour and null clears the cell.
        [TestMethod]
        public void Indexer_SetColourThenNull_StoresAndClearsCell()
        {
            // Arrange
            var board = new Board();
            board[2, 5] = PlayerColor.White;
            PlayerColor? stored = board[2, 5];

            // Act
            board[2, 5] = null;

            // Assert
            Assert.AreEqual(PlayerColor.White, stored);
            Assert.IsNull(board[2, 5]);
        }

        // C12: Reading row -1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerGet_RowMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[-1, 0]);
        }

        // C12: Reading row 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerGet_RowEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[8, 0]);
        }

        // C12: Reading column -1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerGet_ColumnMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[0, -1]);
        }

        // C12: Reading column 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerGet_ColumnEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[0, 8]);
        }

        // C12: Writing row -1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerSet_RowMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[-1, 0] = PlayerColor.Black);
        }

        // C12: Writing row 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerSet_RowEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[8, 0] = PlayerColor.Black);
        }

        // C12: Writing column -1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerSet_ColumnMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[0, -1] = PlayerColor.Black);
        }

        // C12: Writing column 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IndexerSet_ColumnEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board[0, 8] = PlayerColor.Black);
        }

        // C12: Writing an unknown PlayerColor value is rejected with ArgumentException; the cell stays empty.
        [TestMethod]
        public void IndexerSet_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            var board = new Board();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => board[1, 1] = (PlayerColor)0);
            Assert.IsNull(board[1, 1]);
        }

        // C12: A copy has the same discs, and changing the copy does not change the original.
        [TestMethod]
        public void CopyConstructor_ChangeCopy_OriginalUnchanged()
        {
            // Arrange
            Board original = CreateBoard(MixedText);
            var copy = new Board(original);
            bool equalBeforeChange = copy.Equals(original);

            // Act
            copy[0, 0] = PlayerColor.White;
            copy[3, 3] = null;

            // Assert
            Assert.IsTrue(equalBeforeChange);
            Assert.AreEqual(MixedText, original.ToString());
            Assert.AreEqual(PlayerColor.Black, original[0, 0]);
            Assert.AreEqual(PlayerColor.White, original[3, 3]);
        }

        // C12: Boards with the same discs are equal and have equal hash codes.
        [TestMethod]
        public void Equals_SameDiscs_ReturnsTrueAndEqualHashCodes()
        {
            // Arrange
            Board first = CreateBoard(MixedText);
            Board second = CreateBoard(MixedText);

            // Act
            bool equal = first.Equals(second);

            // Assert
            Assert.IsTrue(equal);
            Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
        }

        // C12: Boards that differ in one cell are not equal.
        [TestMethod]
        public void Equals_DifferentCell_ReturnsFalse()
        {
            // Arrange
            Board first = CreateBoard(MixedText);
            Board second = CreateBoard(MixedText);
            second[6, 6] = PlayerColor.Black;

            // Act
            bool equal = first.Equals(second);

            // Assert
            Assert.IsFalse(equal);
        }

        // C12: A board is not equal to null or to an object of another type.
        [TestMethod]
        public void Equals_NullOrOtherType_ReturnsFalse()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act
            bool equalToNull = board.Equals(null);
            bool equalToText = board.Equals(InitialText);

            // Assert
            Assert.IsFalse(equalToNull);
            Assert.IsFalse(equalToText);
        }

        // C12: ToString of the initial board is 8 lines of 8 characters separated by "\n" without a trailing separator.
        [TestMethod]
        public void ToString_InitialBoard_ReturnsEightLines()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act
            string text = board.ToString();

            // Assert
            Assert.AreEqual(InitialText, text);
        }

        // C12: ToString shows black and white discs in every corner.
        [TestMethod]
        public void ToString_MixedBoard_ReturnsSameText()
        {
            // Arrange
            Board board = CreateBoard(MixedText);

            // Act
            string text = board.ToString();

            // Assert
            Assert.AreEqual(MixedText, text);
        }

        // C13: FromSnapshot of ToSnapshot returns a board equal to the source.
        [TestMethod]
        public void FromSnapshot_ToSnapshotOfBoard_ReturnsEqualBoard()
        {
            // Arrange
            Board board = CreateBoard(MixedText);
            GameSnapshot snapshot = board.ToSnapshot(PlayerColor.White, 7);

            // Act
            Board restored = Board.FromSnapshot(snapshot);

            // Assert
            Assert.AreEqual(board, restored);
            Assert.AreEqual(MixedText, restored.ToString());
        }

        // C13: Snapshot cell codes are 1 for black, -1 for white and 0 for empty; side and number are kept.
        [TestMethod]
        public void ToSnapshot_InitialBoard_BlackOneWhiteMinusOne()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act
            GameSnapshot snapshot = board.ToSnapshot(PlayerColor.Black, 1);

            // Assert
            Assert.AreEqual((sbyte)-1, snapshot[27]);
            Assert.AreEqual((sbyte)1, snapshot[28]);
            Assert.AreEqual((sbyte)1, snapshot[35]);
            Assert.AreEqual((sbyte)-1, snapshot[36]);
            Assert.AreEqual((sbyte)0, snapshot[0]);
            Assert.AreEqual((sbyte)1, snapshot.SideToMove);
            Assert.AreEqual(1, snapshot.MoveNumber);
        }

        // C13: White to move is stored as side -1.
        [TestMethod]
        public void ToSnapshot_WhiteToMove_SideMinusOne()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act
            GameSnapshot snapshot = board.ToSnapshot(PlayerColor.White, 5);

            // Assert
            Assert.AreEqual((sbyte)-1, snapshot.SideToMove);
            Assert.AreEqual(5, snapshot.MoveNumber);
        }

        // C13: Position number 0 is rejected with ArgumentOutOfRangeException, as by the GameSnapshot constructor.
        [TestMethod]
        public void ToSnapshot_MoveNumberZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => board.ToSnapshot(PlayerColor.Black, 0));
        }

        // C15: The copy constructor rejects null with ArgumentNullException.
        [TestMethod]
        public void CopyConstructor_Null_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new Board(null));
        }

        // C15: FromSnapshot rejects null with ArgumentNullException.
        [TestMethod]
        public void FromSnapshot_Null_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Board.FromSnapshot(null));
        }

        // C15: Count rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void Count_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => board.Count((PlayerColor)0));
        }

        // C15: ToSnapshot rejects an unknown side with ArgumentException.
        [TestMethod]
        public void ToSnapshot_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = Board.CreateInitial();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => board.ToSnapshot((PlayerColor)2, 1));
        }

        // Builds a board from text in the Board.ToString format.
        private static Board CreateBoard(string text)
        {
            string[] lines = text.Split('\n');
            var board = new Board();
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    char symbol = lines[row][column];
                    if (symbol == 'B')
                    {
                        board[row, column] = PlayerColor.Black;
                    }
                    else if (symbol == 'W')
                    {
                        board[row, column] = PlayerColor.White;
                    }
                }
            }

            return board;
        }
    }
}
