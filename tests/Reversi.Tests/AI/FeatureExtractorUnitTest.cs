using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class FeatureExtractorUnitTest
    {
        // d4 and e5 white, e4 and d5 black.
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // 20 discs: black a1, white h8 and 18 more.
        private const string Discs20Text =
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // 21 discs: black a1, white h8 and 19 more.
        private const string Discs21Text =
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBW....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // 40 discs: black a1, white h8 and 38 more.
        private const string Discs40Text =
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWB.\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // 41 discs: black a1, white h8 and 39 more.
        private const string Discs41Text =
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "BWBWBWBW\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // Six discs, stage 0. Black has one move (f8 flips g8); white has two moves
        // (c1 flips b1, a3 flips a2). Corners: black h1 and h8, white a1.
        // Black b1, h1, a2, h8 (4 discs); white a1, g8 (2 discs).
        private const string MixedText =
            "WB.....B\n" +
            "B.......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // Seven discs; neither side has a move. Corners: black a1, white h8.
        private const string NoMovesText =
            "BBBB....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".....WWW";

        // L01: The constants are the dimension 389 and the schema version 1.
        [TestMethod]
        public void Constants_Values_Are389And1()
        {
            // Arrange

            // Act
            int dimension = FeatureExtractor.Dimension;
            int schema = FeatureExtractor.SchemaVersion;

            // Assert
            Assert.AreEqual(389, dimension);
            Assert.AreEqual(1, schema);
        }

        // L01: The initial position with black to move has exactly six non-zero features:
        // discs 28 (e4), 35 (d5), 64 + 27 (d4), 64 + 36 (e5), bias 384 and side 385 = +1.
        // Mobility 4 - 4, corners 0 - 0 and discs 2 - 2 give zero.
        [TestMethod]
        public void Extract_InitialBlackToMove_ReturnsSixFeatures()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(389, features.Dimension);
            Assert.AreEqual(6, features.NonZeroCount);
            Assert.AreEqual(1.0, features.Get(28));
            Assert.AreEqual(1.0, features.Get(35));
            Assert.AreEqual(1.0, features.Get(91));
            Assert.AreEqual(1.0, features.Get(100));
            Assert.AreEqual(1.0, features.Get(384));
            Assert.AreEqual(1.0, features.Get(385));
        }

        // L01: Each call returns a new vector, and the board is not changed.
        [TestMethod]
        public void Extract_TwoCalls_ReturnsNewVectorsAndKeepsBoard()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            ISparseVector first = FeatureExtractor.Extract(board, PlayerColor.Black);
            ISparseVector second = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreNotSame(first, second);
            Assert.AreEqual(first, second);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // L02: 20 discs are stage 0: black a1 is index 0, white h8 is index 64 + 63.
        [TestMethod]
        public void Extract_20Discs_UsesStage0()
        {
            // Arrange
            Board board = CreateBoard(Discs20Text);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(1.0, features.Get(0));
            Assert.AreEqual(1.0, features.Get(127));
            Assert.AreEqual(20, CountDiscFeatures(features, 0));
        }

        // L02: 21 discs are stage 1: black a1 is index 128, white h8 is index 128 + 64 + 63.
        [TestMethod]
        public void Extract_21Discs_UsesStage1()
        {
            // Arrange
            Board board = CreateBoard(Discs21Text);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(1.0, features.Get(128));
            Assert.AreEqual(1.0, features.Get(255));
            Assert.AreEqual(21, CountDiscFeatures(features, 1));
        }

        // L02: 40 discs are stage 1: black a1 is index 128, white h8 is index 128 + 64 + 63.
        [TestMethod]
        public void Extract_40Discs_UsesStage1()
        {
            // Arrange
            Board board = CreateBoard(Discs40Text);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(1.0, features.Get(128));
            Assert.AreEqual(1.0, features.Get(255));
            Assert.AreEqual(40, CountDiscFeatures(features, 1));
        }

        // L02: 41 discs are stage 2: black a1 is index 256, white h8 is index 256 + 64 + 63.
        [TestMethod]
        public void Extract_41Discs_UsesStage2()
        {
            // Arrange
            Board board = CreateBoard(Discs41Text);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(1.0, features.Get(256));
            Assert.AreEqual(1.0, features.Get(383));
            Assert.AreEqual(41, CountDiscFeatures(features, 2));
        }

        // L03: With white to move the side feature 385 is -1.
        [TestMethod]
        public void Extract_WhiteToMove_SideFeatureIsMinusOne()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.White);

            // Assert
            Assert.AreEqual(-1.0, features.Get(385));
            Assert.AreEqual(6, features.NonZeroCount);
        }

        // L03: Mobility: black has 1 move (f8), white has 2 (c1, a3): (1 - 2) / (1 + 2) = -1/3.
        [TestMethod]
        public void Extract_MixedPosition_MobilityIsMinusOneThird()
        {
            // Arrange
            Board board = CreateBoard(MixedText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(-1.0 / 3.0, features.Get(386));
        }

        // L03: Corners: black h1 and h8, white a1: (2 - 1) / 4 = 0.25.
        [TestMethod]
        public void Extract_MixedPosition_CornersIsQuarter()
        {
            // Arrange
            Board board = CreateBoard(MixedText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(0.25, features.Get(387));
        }

        // L03: Discs: black 4, white 2: (4 - 2) / 64 = 0.03125.
        [TestMethod]
        public void Extract_MixedPosition_DiscsIs003125()
        {
            // Arrange
            Board board = CreateBoard(MixedText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(0.03125, features.Get(388));
        }

        // L03: Six discs give n + 5 = 11 non-zero features: the discs at stage 0, 384 = 1, 385 = 1,
        // 386 = -1/3, 387 = 0.25 and 388 = 0.03125.
        [TestMethod]
        public void Extract_MixedPosition_HasNPlus5Features()
        {
            // Arrange
            Board board = CreateBoard(MixedText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(11, features.NonZeroCount);
            Assert.AreEqual(1.0, features.Get(64 + 0));
            Assert.AreEqual(1.0, features.Get(1));
            Assert.AreEqual(1.0, features.Get(7));
            Assert.AreEqual(1.0, features.Get(8));
            Assert.AreEqual(1.0, features.Get(64 + 62));
            Assert.AreEqual(1.0, features.Get(63));
            Assert.AreEqual(1.0, features.Get(384));
            Assert.AreEqual(1.0, features.Get(385));
        }

        // L03: Without moves for both sides the mobility feature 386 is absent; corners 1 - 1 = 0
        // are absent too; discs (4 - 3) / 64; 7 discs + 384 + 385 + 388 = 10 <= n + 5.
        [TestMethod]
        public void Extract_NoMovesForBoth_MobilityIsAbsent()
        {
            // Arrange
            Board board = CreateBoard(NoMovesText);

            // Act
            ISparseVector features = FeatureExtractor.Extract(board, PlayerColor.White);

            // Assert
            Assert.AreEqual(0.0, features.Get(386));
            Assert.AreEqual(0.0, features.Get(387));
            Assert.AreEqual(1.0 / 64.0, features.Get(388));
            Assert.AreEqual(-1.0, features.Get(385));
            Assert.AreEqual(10, features.NonZeroCount);
            Assert.IsTrue(features.NonZeroCount <= 7 + 5);
        }

        // L04: A null board is rejected with ArgumentNullException.
        [TestMethod]
        public void Extract_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => FeatureExtractor.Extract(null, PlayerColor.Black));
        }

        // L04: An unknown colour is rejected with ArgumentException.
        [TestMethod]
        public void Extract_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => FeatureExtractor.Extract(board, (PlayerColor)0));
        }

        // Counts the non-zero disc features 0 to 383 and checks that all of them belong to the stage.
        private static int CountDiscFeatures(ISparseVector features, int stage)
        {
            int count = 0;
            for (int index = 0; index < 384; index++)
            {
                if (features.Get(index) != 0.0)
                {
                    Assert.AreEqual(stage, index / 128, "Index " + index);
                    count++;
                }
            }

            return count;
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
