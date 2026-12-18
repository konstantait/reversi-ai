using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class LearnedPlayerUnitTest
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

        // Middle of a game; used with white to move.
        private const string MiddleText =
            "........\n" +
            "...W....\n" +
            "..WWWB..\n" +
            ".BBWBB..\n" +
            "..WBW...\n" +
            "..B.BW..\n" +
            "........\n" +
            "........";

        // Black to move has c4, c6 and d6; d6 takes every white disc and wins.
        private const string BlackWinsByD6Text =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...WB...\n" +
            "...W....\n" +
            "........\n" +
            "........\n" +
            "........";

        // L17: The constructor keeps the colour, the evaluator and the depth and sets the name "Learned".
        [TestMethod]
        public void Constructor_Arguments_SetsProperties()
        {
            // Arrange
            LinearEvaluator evaluator = CreateEvaluator();

            // Act
            var player = new LearnedPlayer(PlayerColor.White, evaluator, 3);

            // Assert
            Assert.AreEqual(PlayerColor.White, player.Color);
            Assert.AreEqual("Learned", player.Name);
            Assert.AreSame(evaluator, player.Evaluator);
            Assert.AreEqual(3, player.Depth);
        }

        // L17: The least depth 1 is accepted.
        [TestMethod]
        public void Constructor_Depth1_SetsDepth()
        {
            // Arrange

            // Act
            var player = new LearnedPlayer(PlayerColor.Black, CreateEvaluator(), 1);

            // Assert
            Assert.AreEqual(1, player.Depth);
        }

        // L17: The greatest depth 6 is accepted.
        [TestMethod]
        public void Constructor_Depth6_SetsDepth()
        {
            // Arrange

            // Act
            var player = new LearnedPlayer(PlayerColor.Black, CreateEvaluator(), 6);

            // Assert
            Assert.AreEqual(6, player.Depth);
        }

        // L17: Depth 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_Depth0_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new LearnedPlayer(PlayerColor.Black, CreateEvaluator(), 0));
        }

        // L17: Depth 7 is rejected with ArgumentOutOfRangeException, although AlphaBetaPlayer accepts it.
        [TestMethod]
        public void Constructor_Depth7_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new LearnedPlayer(PlayerColor.Black, CreateEvaluator(), 7));
        }

        // L17: A null evaluator is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullEvaluator_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new LearnedPlayer(PlayerColor.Black, null, 2));
        }

        // L17: The player is an AlphaBetaPlayer.
        [TestMethod]
        public void Constructor_Arguments_IsAlphaBetaPlayer()
        {
            // Arrange

            // Act
            var player = new LearnedPlayer(PlayerColor.Black, CreateEvaluator(), 2);

            // Assert
            Assert.IsInstanceOfType(player, typeof(AlphaBetaPlayer));
        }

        // L17: In the initial position black at depth 2 chooses the same move as AlphaBetaPlayer.
        [TestMethod]
        public void ChooseMove_InitialDepth2_EqualsAlphaBeta()
        {
            // Arrange
            LinearEvaluator evaluator = CreateEvaluator();
            var learned = new LearnedPlayer(PlayerColor.Black, evaluator, 2);
            var reference = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 2);
            Board board = CreateBoard(InitialText);

            // Act
            Move move = learned.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(reference.ChooseMove(board, CancellationToken.None), move);
        }

        // L17: In the middle position white at depth 3 chooses the same move as AlphaBetaPlayer.
        [TestMethod]
        public void ChooseMove_MiddleDepth3_EqualsAlphaBeta()
        {
            // Arrange
            LinearEvaluator evaluator = CreateEvaluator();
            var learned = new LearnedPlayer(PlayerColor.White, evaluator, 3);
            var reference = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3);
            Board board = CreateBoard(MiddleText);

            // Act
            Move move = learned.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(reference.ChooseMove(board, CancellationToken.None), move);
        }

        // L17: With a proven win black at depth 1 chooses d6, as AlphaBetaPlayer.
        [TestMethod]
        public void ChooseMove_WinAvailableDepth1_EqualsAlphaBeta()
        {
            // Arrange
            LinearEvaluator evaluator = CreateEvaluator();
            var learned = new LearnedPlayer(PlayerColor.Black, evaluator, 1);
            var reference = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1);
            Board board = CreateBoard(BlackWinsByD6Text);

            // Act
            Move move = learned.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(reference.ChooseMove(board, CancellationToken.None), move);
            Assert.AreEqual(Move.Parse("d6"), move);
        }

        // Evaluator with non-zero weights on stage 0 cells, mobility, corners and discs.
        private static LinearEvaluator CreateEvaluator()
        {
            var weights = new SparseVector(389);
            weights.Set(19, 0.4);
            weights.Set(26, -0.3);
            weights.Set(64 + 21, 0.25);
            weights.Set(64 + 44, -0.15);
            weights.Set(386, 0.8);
            weights.Set(387, 1.5);
            weights.Set(388, 2.0);
            return new LinearEvaluator(weights);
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
