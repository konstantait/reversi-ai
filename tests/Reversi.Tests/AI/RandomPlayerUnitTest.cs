using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class RandomPlayerUnitTest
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

        // Black to move has f5, e6 and f6.
        private const string AfterD3Text =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...BB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move has a1 (flips b1) and d8 (flips c8 and b8).
        private const string TwoBlackMovesText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "BWW.....";

        // Black has no move; white has f8.
        private const string BlackMustPassText =
            "WWW.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......BW";

        // P01: The chosen move is valid for the colour of the player, and the board is not changed.
        [TestMethod]
        public void ChooseMove_InitialPosition_ReturnsValidMoveAndKeepsBoard()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new RandomPlayer(PlayerColor.Black, new Random(1));

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            CollectionAssert.Contains(Rules.GetValidMoves(board, PlayerColor.Black), move);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P01: Two players with generators of the same seed choose the same moves on a series of positions.
        [TestMethod]
        public void ChooseMove_SameSeed_ReturnsSameMoves()
        {
            // Arrange
            string[] texts = { InitialText, AfterD3Text, TwoBlackMovesText };
            var first = new RandomPlayer(PlayerColor.Black, new Random(2024));
            var second = new RandomPlayer(PlayerColor.Black, new Random(2024));
            var firstMoves = new List<Move>();
            var secondMoves = new List<Move>();

            // Act
            for (int call = 0; call < 30; call++)
            {
                Board board = CreateBoard(texts[call % texts.Length]);
                firstMoves.Add(first.ChooseMove(board, CancellationToken.None));
                secondMoves.Add(second.ChooseMove(board, CancellationToken.None));
            }

            // Assert
            CollectionAssert.AreEqual(firstMoves, secondMoves);
        }

        // P01: Each choice takes moves[random.Next(moves.Length)] with one call of Next per move.
        [TestMethod]
        public void ChooseMove_Seed_ReturnsMoveAtNextIndex()
        {
            // Arrange
            string[] texts = { InitialText, AfterD3Text, TwoBlackMovesText };
            var player = new RandomPlayer(PlayerColor.Black, new Random(7));
            var reference = new Random(7);
            var expected = new List<Move>();
            var actual = new List<Move>();

            // Act
            for (int call = 0; call < 30; call++)
            {
                Board board = CreateBoard(texts[call % texts.Length]);
                Move[] moves = Rules.GetValidMoves(board, PlayerColor.Black);
                expected.Add(moves[reference.Next(moves.Length)]);
                actual.Add(player.ChooseMove(board, CancellationToken.None));
            }

            // Assert
            CollectionAssert.AreEqual(expected, actual);
        }

        // P01: 200 choices in the initial position meet all 4 valid moves and no other move.
        [TestMethod]
        public void ChooseMove_200CallsInInitialPosition_ReturnsAllFourMoves()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new RandomPlayer(PlayerColor.Black, new Random(1));
            var chosen = new HashSet<Move>();

            // Act
            for (int call = 0; call < 200; call++)
            {
                chosen.Add(player.ChooseMove(board, CancellationToken.None));
            }

            // Assert
            Assert.AreEqual(4, chosen.Count);
            Assert.IsTrue(chosen.SetEquals(Rules.GetValidMoves(board, PlayerColor.Black)));
        }

        // P03: A null board is rejected with ArgumentNullException before the token is checked.
        [TestMethod]
        public void ChooseMove_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var player = new RandomPlayer(PlayerColor.Black, new Random(1));

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => player.ChooseMove(null, new CancellationToken(true)));
        }

        // P03: A cancelled token throws OperationCanceledException before the valid moves are checked; the board is not changed.
        [TestMethod]
        public void ChooseMove_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(BlackMustPassText);
            var player = new RandomPlayer(PlayerColor.Black, new Random(1));

            // Act & Assert
            Assert.ThrowsException<OperationCanceledException>(() => player.ChooseMove(board, new CancellationToken(true)));
            Assert.AreEqual(BlackMustPassText, board.ToString());
        }

        // P03: Without a valid move of the colour the choice throws InvalidOperationException; the board is not changed.
        [TestMethod]
        public void ChooseMove_NoValidMove_ThrowsInvalidOperationException()
        {
            // Arrange
            Board board = CreateBoard(BlackMustPassText);
            var player = new RandomPlayer(PlayerColor.Black, new Random(1));

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => player.ChooseMove(board, CancellationToken.None));
            Assert.AreEqual(BlackMustPassText, board.ToString());
        }

        // P04: The constructor keeps the colour and sets the name "Random".
        [TestMethod]
        public void Constructor_ColourAndRandom_SetsColorAndName()
        {
            // Arrange

            // Act
            var player = new RandomPlayer(PlayerColor.White, new Random(1));

            // Assert
            Assert.AreEqual(PlayerColor.White, player.Color);
            Assert.AreEqual("Random", player.Name);
        }

        // P04: A null generator is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullRandom_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new RandomPlayer(PlayerColor.Black, null));
        }

        // P04: An unknown colour is rejected with ArgumentException, as in Player.
        [TestMethod]
        public void Constructor_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new RandomPlayer((PlayerColor)0, new Random(1)));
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
