using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class MatchResultUnitTest
    {
        // M01: 3 wins, 1 draw and 2 losses give 6 games and the score (3 + 1 / 2) / 6.
        [TestMethod]
        public void Constructor_ThreeOneTwo_ComputesGamesAndScore()
        {
            // Arrange
            Move?[] lastGame = { Move.Parse("d3"), null };

            // Act
            var result = new MatchResult(3, 1, 2, lastGame);

            // Assert
            Assert.AreEqual(3, result.Wins);
            Assert.AreEqual(1, result.Draws);
            Assert.AreEqual(2, result.Losses);
            Assert.AreEqual(6, result.Games);
            Assert.AreEqual(3.5 / 6, result.Score);
        }

        // M01: ToString uses the invariant culture and three decimals: "W 3 D 1 L 2 score 0.583".
        [TestMethod]
        public void ToString_ThreeOneTwo_ReturnsInvariantText()
        {
            // Arrange
            var result = new MatchResult(3, 1, 2, new Move?[0]);

            // Act
            string text = result.ToString();

            // Assert
            Assert.AreEqual("W 3 D 1 L 2 score 0.583", text);
        }

        // M01: The constructor keeps a copy: changing the source array afterwards does not change LastGame.
        [TestMethod]
        public void Constructor_ChangedSourceArray_KeepsCopy()
        {
            // Arrange
            Move?[] lastGame = { Move.Parse("d3"), null, Move.Parse("c3") };
            var result = new MatchResult(1, 0, 0, lastGame);

            // Act
            lastGame[0] = Move.Parse("a1");
            lastGame[1] = Move.Parse("b1");

            // Assert
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("d3"), null, Move.Parse("c3") }, result.LastGame);
        }

        // M01: LastGame returns a new array on every call; changing it does not change the result.
        [TestMethod]
        public void LastGame_ChangedCopy_ReturnsNewArray()
        {
            // Arrange
            var result = new MatchResult(0, 1, 0, new Move?[] { Move.Parse("f5"), null });
            Move?[] first = result.LastGame;

            // Act
            first[0] = Move.Parse("a1");
            Move?[] second = result.LastGame;

            // Assert
            Assert.AreNotSame(first, second);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("f5"), null }, second);
        }

        // M01: Negative wins are rejected with ArgumentOutOfRangeException, ParamName "wins".
        [TestMethod]
        public void Constructor_NegativeWins_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(-1, 1, 1, new Move?[0]));

            // Assert
            Assert.AreEqual("wins", exception.ParamName);
        }

        // M01: Negative draws are rejected with ArgumentOutOfRangeException, ParamName "draws".
        [TestMethod]
        public void Constructor_NegativeDraws_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(1, -1, 1, new Move?[0]));

            // Assert
            Assert.AreEqual("draws", exception.ParamName);
        }

        // M01: Negative losses are rejected with ArgumentOutOfRangeException, ParamName "losses".
        [TestMethod]
        public void Constructor_NegativeLosses_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(1, 1, -1, new Move?[0]));

            // Assert
            Assert.AreEqual("losses", exception.ParamName);
        }

        // M01: All zeros are rejected with ArgumentOutOfRangeException, ParamName "losses".
        [TestMethod]
        public void Constructor_AllZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(0, 0, 0, new Move?[0]));

            // Assert
            Assert.AreEqual("losses", exception.ParamName);
        }

        // M01: A null last game is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullLastGame_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new MatchResult(1, 0, 0, null));
        }

        // M01: The checks go in order: negative wins are reported before the other wrong arguments.
        [TestMethod]
        public void Constructor_AllArgumentsWrong_ReportsWinsFirst()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(-1, -1, -1, null));

            // Assert
            Assert.AreEqual("wins", exception.ParamName);
        }

        // M01: A zero sum is reported before a null last game.
        [TestMethod]
        public void Constructor_ZeroSumAndNullLastGame_ReportsSumFirst()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MatchResult(0, 0, 0, null));

            // Assert
            Assert.AreEqual("losses", exception.ParamName);
        }
    }
}
