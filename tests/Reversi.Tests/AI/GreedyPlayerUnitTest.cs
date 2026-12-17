using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class GreedyPlayerUnitTest
    {
        // Black has d3, c4, f5 and e6, white has e3, f4, c5 and d6; every move flips one disc.
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move: a1 flips one disc (b1), d8 flips two discs (c8 and b8).
        private const string BlackBestNotFirstText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "BWW.....";

        // White to move: a1 flips one disc (b1), d8 flips two discs (c8 and b8).
        private const string WhiteBestNotFirstText =
            ".BW.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "WBB.....";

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

        // P02: Black chooses the move with the most flipped discs when it is not the first valid move.
        [TestMethod]
        public void ChooseMove_BlackBestMoveNotFirst_ReturnsMostFlips()
        {
            // Arrange
            Board board = CreateBoard(BlackBestNotFirstText);
            var player = new GreedyPlayer(PlayerColor.Black);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d8"), move);
            Assert.AreEqual(BlackBestNotFirstText, board.ToString());
        }

        // P02: White chooses the move with the most flipped discs when it is not the first valid move.
        [TestMethod]
        public void ChooseMove_WhiteBestMoveNotFirst_ReturnsMostFlips()
        {
            // Arrange
            Board board = CreateBoard(WhiteBestNotFirstText);
            var player = new GreedyPlayer(PlayerColor.White);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d8"), move);
        }

        // P02: With equal numbers of flipped discs black chooses the first move in cell order (d3).
        [TestMethod]
        public void ChooseMove_BlackEqualFlips_ReturnsFirstMove()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new GreedyPlayer(PlayerColor.Black);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d3"), move);
        }

        // P02: With equal numbers of flipped discs white chooses the first move in cell order (e3).
        [TestMethod]
        public void ChooseMove_WhiteEqualFlips_ReturnsFirstMove()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new GreedyPlayer(PlayerColor.White);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("e3"), move);
        }

        // P03: A null board is rejected with ArgumentNullException before the token is checked.
        [TestMethod]
        public void ChooseMove_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var player = new GreedyPlayer(PlayerColor.Black);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => player.ChooseMove(null, new CancellationToken(true)));
        }

        // P03: A cancelled token throws OperationCanceledException before the valid moves are checked; the board is not changed.
        [TestMethod]
        public void ChooseMove_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(BlackMustPassText);
            var player = new GreedyPlayer(PlayerColor.Black);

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
            var player = new GreedyPlayer(PlayerColor.Black);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => player.ChooseMove(board, CancellationToken.None));
            Assert.AreEqual(BlackMustPassText, board.ToString());
        }

        // P04: The constructor keeps the colour and sets the name "Greedy".
        [TestMethod]
        public void Constructor_Colour_SetsColorAndName()
        {
            // Arrange

            // Act
            var player = new GreedyPlayer(PlayerColor.White);

            // Assert
            Assert.AreEqual(PlayerColor.White, player.Color);
            Assert.AreEqual("Greedy", player.Name);
        }

        // P04: An unknown colour is rejected with ArgumentException, as in Player.
        [TestMethod]
        public void Constructor_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new GreedyPlayer((PlayerColor)0));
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
