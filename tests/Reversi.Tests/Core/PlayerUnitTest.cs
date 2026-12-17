using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class PlayerUnitTest
    {
        // C18: The constructor keeps the colour and the name.
        [TestMethod]
        public void Constructor_ColourAndName_SetsColorAndName()
        {
            // Arrange

            // Act
            var player = new TestPlayer(PlayerColor.White, "Greedy");

            // Assert
            Assert.AreEqual(PlayerColor.White, player.Color);
            Assert.AreEqual("Greedy", player.Name);
        }

        // C18: ToString returns the name.
        [TestMethod]
        public void ToString_Player_ReturnsName()
        {
            // Arrange
            var player = new TestPlayer(PlayerColor.Black, "Random");

            // Act
            string text = player.ToString();

            // Assert
            Assert.AreEqual("Random", text);
        }

        // C18: A null name is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullName_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new TestPlayer(PlayerColor.Black, null));
        }

        // C18: An empty name is rejected with ArgumentException.
        [TestMethod]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new TestPlayer(PlayerColor.Black, ""));
        }

        // C18: A name of spaces is rejected with ArgumentException.
        [TestMethod]
        public void Constructor_SpacesName_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new TestPlayer(PlayerColor.Black, "  "));
        }

        // C18: An unknown colour is rejected with ArgumentException.
        [TestMethod]
        public void Constructor_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new TestPlayer((PlayerColor)0, "Player"));
        }

        // Test player: chooses the first valid move of its colour.
        private sealed class TestPlayer : Player
        {
            public TestPlayer(PlayerColor color, string name)
                : base(color, name)
            {
            }

            public override Move ChooseMove(Board board, CancellationToken cancellationToken)
            {
                return Rules.GetValidMoves(board, Color)[0];
            }
        }
    }
}
