using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class GameLevelUnitTest
    {
        private static readonly string[] Names =
        {
            "1. Greedy", "2. Alpha-beta, depth 4", "3. Learned, depth 2", "4. Learned, depth 4", "5. Learned, depth 5",
        };

        // J01: There are five levels, and their names are in the specified order.
        [TestMethod]
        public void GetAll_Levels_HaveNamesInOrder()
        {
            // Arrange

            // Act
            GameLevel[] levels = GameLevel.GetAll();

            // Assert
            CollectionAssert.AreEqual(Names, levels.Select(level => level.Name).ToArray());
        }

        // J01: ToString of every level returns its name.
        [TestMethod]
        public void ToString_EveryLevel_ReturnsName()
        {
            // Arrange
            GameLevel[] levels = GameLevel.GetAll();

            // Act
            string[] texts = levels.Select(level => level.ToString()).ToArray();

            // Assert
            CollectionAssert.AreEqual(Names, texts);
        }

        // J01: Every call returns a new array: a change of one array is not seen in the next one.
        [TestMethod]
        public void GetAll_ReturnedArrayChanged_NextArrayIsComplete()
        {
            // Arrange
            GameLevel[] first = GameLevel.GetAll();

            // Act
            first[0] = null;
            GameLevel[] second = GameLevel.GetAll();

            // Assert
            Assert.AreNotSame(first, second);
            Assert.AreEqual(5, second.Length);
            Assert.AreEqual("1. Greedy", second[0].Name);
        }

        // J01: Level 1 creates GreedyPlayer of the given colour.
        [TestMethod]
        public void CreatePlayer_Level1_CreatesGreedyPlayer()
        {
            // Arrange
            GameLevel level = GameLevel.GetAll()[0];

            // Act
            Player black = level.CreatePlayer(PlayerColor.Black, CreateModel());
            Player white = level.CreatePlayer(PlayerColor.White, CreateModel());

            // Assert
            Assert.AreEqual(typeof(GreedyPlayer), black.GetType());
            Assert.AreEqual(typeof(GreedyPlayer), white.GetType());
            Assert.AreEqual(PlayerColor.Black, black.Color);
            Assert.AreEqual(PlayerColor.White, white.Color);
        }

        // J01: Level 2 creates AlphaBetaPlayer of depth 4 with HeuristicEvaluator of the default scale.
        [TestMethod]
        public void CreatePlayer_Level2_CreatesAlphaBetaPlayerWithHeuristic()
        {
            // Arrange
            GameLevel level = GameLevel.GetAll()[1];

            // Act
            Player player = level.CreatePlayer(PlayerColor.White, CreateModel());

            // Assert
            Assert.AreEqual(typeof(AlphaBetaPlayer), player.GetType());
            Assert.AreEqual(PlayerColor.White, player.Color);
            var alphaBeta = (AlphaBetaPlayer)player;
            Assert.AreEqual(4, alphaBeta.Depth);
            Assert.AreEqual(typeof(HeuristicEvaluator), alphaBeta.Evaluator.GetType());
            Assert.AreEqual(HeuristicEvaluator.DefaultScale, ((HeuristicEvaluator)alphaBeta.Evaluator).Scale);
        }

        // J01: Level 3 creates LearnedPlayer of depth 2 with the given model.
        [TestMethod]
        public void CreatePlayer_Level3_CreatesLearnedPlayerOfDepth2()
        {
            // Arrange, Act & Assert
            AssertLearned(2, PlayerColor.Black, 2);
        }

        // J01: Level 4 creates LearnedPlayer of depth 4 with the given model.
        [TestMethod]
        public void CreatePlayer_Level4_CreatesLearnedPlayerOfDepth4()
        {
            // Arrange, Act & Assert
            AssertLearned(3, PlayerColor.White, 4);
        }

        // J01: Level 5 creates LearnedPlayer of depth 5 with the given model.
        [TestMethod]
        public void CreatePlayer_Level5_CreatesLearnedPlayerOfDepth5()
        {
            // Arrange, Act & Assert
            AssertLearned(4, PlayerColor.Black, 5);
        }

        // J01: A null model is rejected by every level, also by the levels that do not use it.
        [TestMethod]
        public void CreatePlayer_NullModel_ThrowsArgumentNullException()
        {
            // Arrange
            GameLevel[] levels = GameLevel.GetAll();

            // Act & Assert
            foreach (GameLevel level in levels)
            {
                Assert.ThrowsException<ArgumentNullException>(() => level.CreatePlayer(PlayerColor.Black, null), level.Name);
            }
        }

        // J01: An unknown colour is rejected by every level.
        [TestMethod]
        public void CreatePlayer_UnknownColor_ThrowsArgumentException()
        {
            // Arrange
            GameLevel[] levels = GameLevel.GetAll();
            LinearEvaluator model = CreateModel();

            // Act & Assert
            foreach (GameLevel level in levels)
            {
                Assert.ThrowsException<ArgumentException>(() => level.CreatePlayer((PlayerColor)0, model), level.Name);
            }
        }

        private static void AssertLearned(int index, PlayerColor color, int depth)
        {
            LinearEvaluator model = CreateModel();
            Player player = GameLevel.GetAll()[index].CreatePlayer(color, model);
            Assert.AreEqual(typeof(LearnedPlayer), player.GetType());
            Assert.AreEqual(color, player.Color);
            var learned = (LearnedPlayer)player;
            Assert.AreEqual(depth, learned.Depth);
            Assert.AreSame(model, learned.Evaluator);
        }

        private static LinearEvaluator CreateModel()
        {
            return new LinearEvaluator(new SparseVector(FeatureExtractor.Dimension));
        }
    }
}
