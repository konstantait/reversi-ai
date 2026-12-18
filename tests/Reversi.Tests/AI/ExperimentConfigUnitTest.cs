using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class ExperimentConfigUnitTest
    {
        // L16: Default is (50000, 0.01, 0.001, 0.1, 0.01, 1000, 100, 100.0, 1).
        [TestMethod]
        public void Default_Values_AreSpecified()
        {
            // Arrange

            // Act
            ExperimentConfig config = ExperimentConfig.Default;

            // Assert
            Assert.AreEqual(50000, config.Games);
            Assert.AreEqual(0.01, config.AlphaStart);
            Assert.AreEqual(0.001, config.AlphaEnd);
            Assert.AreEqual(0.1, config.EpsilonStart);
            Assert.AreEqual(0.01, config.EpsilonEnd);
            Assert.AreEqual(1000, config.ControlInterval);
            Assert.AreEqual(100, config.ControlGames);
            Assert.AreEqual(100.0, config.HeuristicScale);
            Assert.AreEqual(1, config.Seed);
        }

        // L16: The constructor keeps every argument.
        [TestMethod]
        public void Constructor_Arguments_SetsProperties()
        {
            // Arrange

            // Act
            var config = new ExperimentConfig(7, 0.5, 0.25, 0.3, 0.2, 3, 4, 12.5, -9);

            // Assert
            Assert.AreEqual(7, config.Games);
            Assert.AreEqual(0.5, config.AlphaStart);
            Assert.AreEqual(0.25, config.AlphaEnd);
            Assert.AreEqual(0.3, config.EpsilonStart);
            Assert.AreEqual(0.2, config.EpsilonEnd);
            Assert.AreEqual(3, config.ControlInterval);
            Assert.AreEqual(4, config.ControlGames);
            Assert.AreEqual(12.5, config.HeuristicScale);
            Assert.AreEqual(-9, config.Seed);
        }

        // L16: The boundary values games 1, interval 1 and control 1 are accepted.
        [TestMethod]
        public void Constructor_LeastCounts_AreAccepted()
        {
            // Arrange

            // Act
            var config = new ExperimentConfig(1, 0.01, 0.001, 0.1, 0.01, 1, 1, 100.0, 1);

            // Assert
            Assert.AreEqual(1, config.Games);
            Assert.AreEqual(1, config.ControlInterval);
            Assert.AreEqual(1, config.ControlGames);
        }

        // L16: The boundary values epsilon 0 and 1 are accepted at both ends of the schedule.
        [TestMethod]
        public void Constructor_EpsilonZeroAndOne_AreAccepted()
        {
            // Arrange

            // Act
            var first = new ExperimentConfig(10, 0.01, 0.001, 0.0, 1.0, 1, 1, 100.0, 1);
            var second = new ExperimentConfig(10, 0.01, 0.001, 1.0, 0.0, 1, 1, 100.0, 1);

            // Assert
            Assert.AreEqual(0.0, first.EpsilonStart);
            Assert.AreEqual(1.0, first.EpsilonEnd);
            Assert.AreEqual(1.0, second.EpsilonStart);
            Assert.AreEqual(0.0, second.EpsilonEnd);
        }

        // L16: games 0 is rejected with ParamName "games".
        [TestMethod]
        public void Constructor_Games0_ThrowsWithGames()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(games: 0));

            // Assert
            Assert.AreEqual("games", exception.ParamName);
        }

        // L16: alphaStart 0 is rejected with ParamName "alphaStart".
        [TestMethod]
        public void Constructor_AlphaStartZero_ThrowsWithAlphaStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaStart: 0.0));

            // Assert
            Assert.AreEqual("alphaStart", exception.ParamName);
        }

        // L16: A negative alphaStart is rejected with ParamName "alphaStart".
        [TestMethod]
        public void Constructor_AlphaStartNegative_ThrowsWithAlphaStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaStart: -0.01));

            // Assert
            Assert.AreEqual("alphaStart", exception.ParamName);
        }

        // L16: alphaStart NaN is rejected with ParamName "alphaStart".
        [TestMethod]
        public void Constructor_AlphaStartNaN_ThrowsWithAlphaStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaStart: double.NaN));

            // Assert
            Assert.AreEqual("alphaStart", exception.ParamName);
        }

        // L16: alphaStart +Infinity is rejected with ParamName "alphaStart".
        [TestMethod]
        public void Constructor_AlphaStartInfinity_ThrowsWithAlphaStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaStart: double.PositiveInfinity));

            // Assert
            Assert.AreEqual("alphaStart", exception.ParamName);
        }

        // L16: alphaEnd 0 is rejected with ParamName "alphaEnd".
        [TestMethod]
        public void Constructor_AlphaEndZero_ThrowsWithAlphaEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaEnd: 0.0));

            // Assert
            Assert.AreEqual("alphaEnd", exception.ParamName);
        }

        // L16: alphaEnd NaN is rejected with ParamName "alphaEnd".
        [TestMethod]
        public void Constructor_AlphaEndNaN_ThrowsWithAlphaEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaEnd: double.NaN));

            // Assert
            Assert.AreEqual("alphaEnd", exception.ParamName);
        }

        // L16: alphaEnd +Infinity is rejected with ParamName "alphaEnd".
        [TestMethod]
        public void Constructor_AlphaEndInfinity_ThrowsWithAlphaEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(alphaEnd: double.PositiveInfinity));

            // Assert
            Assert.AreEqual("alphaEnd", exception.ParamName);
        }

        // L16: epsilonStart below 0 is rejected with ParamName "epsilonStart".
        [TestMethod]
        public void Constructor_EpsilonStartNegative_ThrowsWithEpsilonStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonStart: -0.001));

            // Assert
            Assert.AreEqual("epsilonStart", exception.ParamName);
        }

        // L16: epsilonStart above 1 is rejected with ParamName "epsilonStart".
        [TestMethod]
        public void Constructor_EpsilonStartAboveOne_ThrowsWithEpsilonStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonStart: 1.001));

            // Assert
            Assert.AreEqual("epsilonStart", exception.ParamName);
        }

        // L16: epsilonStart NaN is rejected with ParamName "epsilonStart".
        [TestMethod]
        public void Constructor_EpsilonStartNaN_ThrowsWithEpsilonStart()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonStart: double.NaN));

            // Assert
            Assert.AreEqual("epsilonStart", exception.ParamName);
        }

        // L16: epsilonEnd below 0 is rejected with ParamName "epsilonEnd".
        [TestMethod]
        public void Constructor_EpsilonEndNegative_ThrowsWithEpsilonEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonEnd: -0.001));

            // Assert
            Assert.AreEqual("epsilonEnd", exception.ParamName);
        }

        // L16: epsilonEnd above 1 is rejected with ParamName "epsilonEnd".
        [TestMethod]
        public void Constructor_EpsilonEndAboveOne_ThrowsWithEpsilonEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonEnd: 1.001));

            // Assert
            Assert.AreEqual("epsilonEnd", exception.ParamName);
        }

        // L16: epsilonEnd NaN is rejected with ParamName "epsilonEnd".
        [TestMethod]
        public void Constructor_EpsilonEndNaN_ThrowsWithEpsilonEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(epsilonEnd: double.NaN));

            // Assert
            Assert.AreEqual("epsilonEnd", exception.ParamName);
        }

        // L16: controlInterval 0 is rejected with ParamName "controlInterval".
        [TestMethod]
        public void Constructor_ControlInterval0_ThrowsWithControlInterval()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(controlInterval: 0));

            // Assert
            Assert.AreEqual("controlInterval", exception.ParamName);
        }

        // L16: controlGames 0 is rejected with ParamName "controlGames".
        [TestMethod]
        public void Constructor_ControlGames0_ThrowsWithControlGames()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(controlGames: 0));

            // Assert
            Assert.AreEqual("controlGames", exception.ParamName);
        }

        // L16: heuristicScale 0 is rejected with ParamName "heuristicScale".
        [TestMethod]
        public void Constructor_HeuristicScaleZero_ThrowsWithHeuristicScale()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(heuristicScale: 0.0));

            // Assert
            Assert.AreEqual("heuristicScale", exception.ParamName);
        }

        // L16: heuristicScale NaN is rejected with ParamName "heuristicScale".
        [TestMethod]
        public void Constructor_HeuristicScaleNaN_ThrowsWithHeuristicScale()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(heuristicScale: double.NaN));

            // Assert
            Assert.AreEqual("heuristicScale", exception.ParamName);
        }

        // L16: heuristicScale +Infinity is rejected with ParamName "heuristicScale".
        [TestMethod]
        public void Constructor_HeuristicScaleInfinity_ThrowsWithHeuristicScale()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Create(heuristicScale: double.PositiveInfinity));

            // Assert
            Assert.AreEqual("heuristicScale", exception.ParamName);
        }

        // L16: The checks go in the order of the parameters: with games 0 and heuristicScale 0 the first is reported.
        [TestMethod]
        public void Constructor_SeveralInvalid_ReportsFirstParameter()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Create(games: 0, alphaEnd: 0.0, controlGames: 0, heuristicScale: 0.0));

            // Assert
            Assert.AreEqual("games", exception.ParamName);
        }

        // L16: The order of the checks: epsilonEnd is reported before controlInterval.
        [TestMethod]
        public void Constructor_EpsilonEndAndInterval_ReportsEpsilonEnd()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => Create(epsilonEnd: 2.0, controlInterval: 0));

            // Assert
            Assert.AreEqual("epsilonEnd", exception.ParamName);
        }

        // L16: AlphaAt(1) is AlphaStart.
        [TestMethod]
        public void AlphaAt_FirstGame_ReturnsAlphaStart()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, alphaStart: 0.1, alphaEnd: 0.5);

            // Act
            double alpha = config.AlphaAt(1);

            // Assert
            Assert.AreEqual(0.1, alpha);
        }

        // L16: AlphaAt(Games) is AlphaEnd.
        [TestMethod]
        public void AlphaAt_LastGame_ReturnsAlphaEnd()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, alphaStart: 0.1, alphaEnd: 0.5);

            // Act
            double alpha = config.AlphaAt(5);

            // Assert
            Assert.AreEqual(0.5, alpha, 1e-15);
        }

        // L16: AlphaAt(3) of 5 games is 0.1 + (0.5 - 0.1) * 2 / 4 = 0.3.
        [TestMethod]
        public void AlphaAt_MiddleGame_ReturnsLinearValue()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, alphaStart: 0.1, alphaEnd: 0.5);

            // Act
            double alpha = config.AlphaAt(3);

            // Assert
            Assert.AreEqual(0.3, alpha, 1e-15);
        }

        // L16: The default schedule: AlphaAt(50000) is 0.001.
        [TestMethod]
        public void AlphaAt_DefaultLastGame_Returns0001()
        {
            // Arrange
            ExperimentConfig config = ExperimentConfig.Default;

            // Act
            double alpha = config.AlphaAt(50000);

            // Assert
            Assert.AreEqual(0.001, alpha, 1e-15);
        }

        // L16: With Games = 1 AlphaAt(1) is AlphaStart.
        [TestMethod]
        public void AlphaAt_SingleGame_ReturnsAlphaStart()
        {
            // Arrange
            ExperimentConfig config = Create(games: 1, alphaStart: 0.2, alphaEnd: 0.05);

            // Act
            double alpha = config.AlphaAt(1);

            // Assert
            Assert.AreEqual(0.2, alpha);
        }

        // L16: AlphaAt(0) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void AlphaAt_Game0_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => config.AlphaAt(0));
        }

        // L16: AlphaAt(Games + 1) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void AlphaAt_GamesPlusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => config.AlphaAt(6));
        }

        // L16: EpsilonAt(1) is EpsilonStart.
        [TestMethod]
        public void EpsilonAt_FirstGame_ReturnsEpsilonStart()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, epsilonStart: 0.9, epsilonEnd: 0.1);

            // Act
            double epsilon = config.EpsilonAt(1);

            // Assert
            Assert.AreEqual(0.9, epsilon);
        }

        // L16: EpsilonAt(Games) is EpsilonEnd.
        [TestMethod]
        public void EpsilonAt_LastGame_ReturnsEpsilonEnd()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, epsilonStart: 0.9, epsilonEnd: 0.1);

            // Act
            double epsilon = config.EpsilonAt(5);

            // Assert
            Assert.AreEqual(0.1, epsilon, 1e-15);
        }

        // L16: EpsilonAt(2) of 5 games is 0.9 + (0.1 - 0.9) * 1 / 4 = 0.7.
        [TestMethod]
        public void EpsilonAt_MiddleGame_ReturnsLinearValue()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5, epsilonStart: 0.9, epsilonEnd: 0.1);

            // Act
            double epsilon = config.EpsilonAt(2);

            // Assert
            Assert.AreEqual(0.7, epsilon, 1e-15);
        }

        // L16: With Games = 1 EpsilonAt(1) is EpsilonStart.
        [TestMethod]
        public void EpsilonAt_SingleGame_ReturnsEpsilonStart()
        {
            // Arrange
            ExperimentConfig config = Create(games: 1, epsilonStart: 0.4, epsilonEnd: 0.0);

            // Act
            double epsilon = config.EpsilonAt(1);

            // Assert
            Assert.AreEqual(0.4, epsilon);
        }

        // L16: EpsilonAt(0) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void EpsilonAt_Game0_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => config.EpsilonAt(0));
        }

        // L16: EpsilonAt(Games + 1) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void EpsilonAt_GamesPlusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            ExperimentConfig config = Create(games: 5);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => config.EpsilonAt(6));
        }

        // L16: ToString of Default is the config line of the weights file.
        [TestMethod]
        public void ToString_Default_ReturnsConfigLine()
        {
            // Arrange
            ExperimentConfig config = ExperimentConfig.Default;

            // Act
            string text = config.ToString();

            // Assert
            Assert.AreEqual("games=50000 alpha=0.01:0.001 epsilon=0.1:0.01 interval=1000 control=100 scale=100 seed=1", text);
        }

        // L16: ToString writes fractions with a dot and a negative seed with a minus sign.
        [TestMethod]
        public void ToString_CustomValues_UsesInvariantFormat()
        {
            // Arrange
            var config = new ExperimentConfig(3, 0.1, 0.05, 1.0, 0.0, 1, 2, 12.5, -7);

            // Act
            string text = config.ToString();

            // Assert
            Assert.AreEqual("games=3 alpha=0.1:0.05 epsilon=1:0 interval=1 control=2 scale=12.5 seed=-7", text);
        }

        // L21: With 4 games, alpha 0.1 to 0.05 and epsilon 0.1 to 0.0 the last game has exactly the end values.
        // The formula of A.4 alone gives AlphaAt(4) = 0.049999999999999996 and EpsilonAt(4) = -1.3877787807814457E-17.
        [TestMethod]
        public void AlphaAtEpsilonAt_LastOfFourGames_ReturnExactEnds()
        {
            // Arrange
            var config = new ExperimentConfig(4, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 8);

            // Act
            double alpha = config.AlphaAt(4);
            double epsilon = config.EpsilonAt(4);

            // Assert
            Assert.AreEqual(0.05, alpha);
            Assert.AreEqual(0.0, epsilon);
        }

        // L21: With 7 games and the same values the last game has exactly the end values.
        [TestMethod]
        public void AlphaAtEpsilonAt_LastOfSevenGames_ReturnExactEnds()
        {
            // Arrange
            var config = new ExperimentConfig(7, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 8);

            // Act
            double alpha = config.AlphaAt(7);
            double epsilon = config.EpsilonAt(7);

            // Assert
            Assert.AreEqual(0.05, alpha);
            Assert.AreEqual(0.0, epsilon);
        }

        // L21: Decreasing schedules (alpha 0.1 to 0.05, epsilon 0.1 to 0.0) of 4 and 7 games: every game k = 1 to Games
        // stays within [0.05; 0.1] and [0.0; 0.1]; the first game has the start values, the last one the end values.
        [TestMethod]
        public void AlphaAtEpsilonAt_DecreasingFourAndSevenGames_StayWithinBounds()
        {
            // Arrange
            var configs = new[]
            {
                new ExperimentConfig(4, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 8),
                new ExperimentConfig(7, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 8),
            };

            foreach (ExperimentConfig config in configs)
            {
                // Act & Assert
                AssertScheduleWithinBounds(config);
                Assert.AreEqual(0.1, config.AlphaAt(1), "Games " + config.Games);
                Assert.AreEqual(0.1, config.EpsilonAt(1), "Games " + config.Games);
                Assert.AreEqual(0.05, config.AlphaAt(config.Games), "Games " + config.Games);
                Assert.AreEqual(0.0, config.EpsilonAt(config.Games), "Games " + config.Games);
            }
        }

        // L21: Increasing schedules (alpha 0.05 to 0.1, epsilon 0.0 to 1.0) of 4 and 7 games: every game k = 1 to Games
        // stays within [0.05; 0.1] and [0.0; 1.0]; EpsilonAt(Games) is exactly 1.0 and AlphaAt(Games) exactly 0.1.
        [TestMethod]
        public void AlphaAtEpsilonAt_IncreasingFourAndSevenGames_StayWithinBounds()
        {
            // Arrange
            var configs = new[]
            {
                new ExperimentConfig(4, 0.05, 0.1, 0.0, 1.0, 1, 1, 100.0, 8),
                new ExperimentConfig(7, 0.05, 0.1, 0.0, 1.0, 1, 1, 100.0, 8),
            };

            foreach (ExperimentConfig config in configs)
            {
                // Act & Assert
                AssertScheduleWithinBounds(config);
                Assert.AreEqual(0.05, config.AlphaAt(1), "Games " + config.Games);
                Assert.AreEqual(0.0, config.EpsilonAt(1), "Games " + config.Games);
                Assert.AreEqual(0.1, config.AlphaAt(config.Games), "Games " + config.Games);
                Assert.AreEqual(1.0, config.EpsilonAt(config.Games), "Games " + config.Games);
            }
        }

        // Asserts that AlphaAt(k) and EpsilonAt(k) of every game k = 1 to Games lie between the start and end values.
        private static void AssertScheduleWithinBounds(ExperimentConfig config)
        {
            double alphaMin = Math.Min(config.AlphaStart, config.AlphaEnd);
            double alphaMax = Math.Max(config.AlphaStart, config.AlphaEnd);
            double epsilonMin = Math.Min(config.EpsilonStart, config.EpsilonEnd);
            double epsilonMax = Math.Max(config.EpsilonStart, config.EpsilonEnd);

            for (int game = 1; game <= config.Games; game++)
            {
                double alpha = config.AlphaAt(game);
                double epsilon = config.EpsilonAt(game);
                Assert.IsTrue(alpha >= alphaMin && alpha <= alphaMax, "Games " + config.Games + ", alpha of game " + game + " is " + alpha.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                Assert.IsTrue(epsilon >= epsilonMin && epsilon <= epsilonMax, "Games " + config.Games + ", epsilon of game " + game + " is " + epsilon.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        // Creates a configuration from Default values with the given changes.
        private static ExperimentConfig Create(
            int games = 50000,
            double alphaStart = 0.01,
            double alphaEnd = 0.001,
            double epsilonStart = 0.1,
            double epsilonEnd = 0.01,
            int controlInterval = 1000,
            int controlGames = 100,
            double heuristicScale = 100.0,
            int seed = 1)
        {
            return new ExperimentConfig(games, alphaStart, alphaEnd, epsilonStart, epsilonEnd, controlInterval, controlGames, heuristicScale, seed);
        }
    }
}
