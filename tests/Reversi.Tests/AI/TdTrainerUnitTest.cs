using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class TdTrainerUnitTest
    {
        private const double Tolerance = 1e-12;

        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move has only a1 (flips b1). Then white has only f8 (flips g8), and the game is over:
        // black a1, b1, c1, d1 against white f8, g8, h8 - black wins 4 to 3.
        private const string BlackWinsText =
            ".WBB....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......BW";

        // Black to move has only a1 (flips b1). Then white has only e8 (flips f8 and g8), and the game is over:
        // black a1, b1, c1 against white e8, f8, g8, h8 - white wins 4 to 3.
        private const string WhiteWinsText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".....BBW";

        // Black to move has only a1 (flips b1). Then white has only f8 (flips g8), and the game is over:
        // black a1, b1, c1 against white f8, g8, h8 - a draw 3 to 3.
        private const string DrawText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......BW";

        // Black to move has c4, c6 and d6 (in cell order); only d6 ends the game, taking every white disc.
        private const string BlackWinsByD6Text =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...WB...\n" +
            "...W....\n" +
            "........\n" +
            "........\n" +
            "........";

        // White to move has no move and passes; then black has only f8 (flips g8) and wins 6 to 0.
        private const string WhiteMustPassText =
            "BBB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // White to move: a1 (flips b1) leaves black 2 - white 4; d8 (flips c8 and b8) leaves black 1 - white 5.
        // Neither move ends the game.
        private const string WhiteBestNotFirstText =
            ".BW.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "WBB.....";

        // Black to move: a1 (flips b1) leaves black 4 - white 2; d8 (flips c8 and b8) leaves black 5 - white 1.
        // Neither move ends the game.
        private const string BlackBestNotFirstText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "BWW.....";

        // L07: Hand calculation by B.3. Features 28 = 1, 384 = 1, 385 = -1; weights 28 = 0.4, 100 = 0.7, 384 = 0.6, 385 = 0.5.
        // w . phi = 0.4 + 0.6 - 0.5 = 0.5; v = tanh(0.5) = 0.46211715726000974; target 1, alpha 0.1:
        // delta = 0.5378828427399902; 1 - v^2 = 0.7864477329659274; q = 0.1 * delta * (1 - v^2) = 0.04230167422741338.
        // New weights: 28 = 0.4 + q = 0.4423016742274134; 384 = 0.6 + q = 0.6423016742274134;
        // 385 = 0.5 - q = 0.4576983257725866; 100 = 0.7 unchanged.
        [TestMethod]
        public void Step_HandCalculation_ReturnsUpdatedWeights()
        {
            // Arrange
            ISparseVector weights = CreateStepWeights();
            ISparseVector features = CreateStepFeatures();

            // Act
            ISparseVector result = TdTrainer.Step(weights, features, 1.0, 0.1);

            // Assert
            Assert.AreEqual(389, result.Dimension);
            Assert.AreEqual(4, result.NonZeroCount);
            Assert.AreEqual(0.4423016742274134, result.Get(28), Tolerance);
            Assert.AreEqual(0.6423016742274134, result.Get(384), Tolerance);
            Assert.AreEqual(0.4576983257725866, result.Get(385), Tolerance);
            Assert.AreEqual(0.7, result.Get(100));
        }

        // L07: Step returns a new vector and changes neither argument.
        [TestMethod]
        public void Step_Arguments_ReturnsNewVectorAndKeepsArguments()
        {
            // Arrange
            ISparseVector weights = CreateStepWeights();
            ISparseVector features = CreateStepFeatures();

            // Act
            ISparseVector result = TdTrainer.Step(weights, features, 1.0, 0.1);

            // Assert
            Assert.AreNotSame(weights, result);
            Assert.AreNotSame(features, result);
            Assert.AreEqual(CreateStepWeights(), weights);
            Assert.AreEqual(CreateStepFeatures(), features);
        }

        // L07: Target -1 is accepted: q = 0.1 * (-1 - tanh(0.5)) * (1 - tanh(0.5)^2).
        [TestMethod]
        public void Step_TargetMinusOne_ReturnsUpdatedWeights()
        {
            // Arrange
            double v = Math.Tanh(0.5);
            double q = 0.1 * (-1.0 - v) * (1.0 - v * v);

            // Act
            ISparseVector result = TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), -1.0, 0.1);

            // Assert
            Assert.AreEqual(0.4 + q, result.Get(28), Tolerance);
            Assert.AreEqual(0.6 + q, result.Get(384), Tolerance);
            Assert.AreEqual(0.5 - q, result.Get(385), Tolerance);
        }

        // L07: A target equal to the current value gives delta 0 and the same weights in a new vector.
        [TestMethod]
        public void Step_TargetEqualsValue_ReturnsEqualWeights()
        {
            // Arrange
            ISparseVector weights = CreateStepWeights();

            // Act
            ISparseVector result = TdTrainer.Step(weights, CreateStepFeatures(), Math.Tanh(0.5), 0.1);

            // Assert
            Assert.AreNotSame(weights, result);
            Assert.IsTrue(weights.ApproximatelyEquals(result, Tolerance));
        }

        // L07: Null weights are rejected with ArgumentNullException.
        [TestMethod]
        public void Step_NullWeights_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => TdTrainer.Step(null, CreateStepFeatures(), 1.0, 0.1));
        }

        // L07: Null features are rejected with ArgumentNullException.
        [TestMethod]
        public void Step_NullFeatures_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => TdTrainer.Step(CreateStepWeights(), null, 1.0, 0.1));
        }

        // L07: Weights of dimension 388 are rejected with ArgumentException.
        [TestMethod]
        public void Step_WeightsDimension388_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => TdTrainer.Step(new SparseVector(388), CreateStepFeatures(), 1.0, 0.1));
        }

        // L07: Features of dimension 388 are rejected with ArgumentException.
        [TestMethod]
        public void Step_FeaturesDimension388_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => TdTrainer.Step(CreateStepWeights(), new SparseVector(388), 1.0, 0.1));
        }

        // L07: Target NaN is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_TargetNaN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), double.NaN, 0.1));
        }

        // L07: Target +Infinity is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_TargetPositiveInfinity_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), double.PositiveInfinity, 0.1));
        }

        // L07: Target -Infinity is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_TargetNegativeInfinity_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), double.NegativeInfinity, 0.1));
        }

        // L07: Target 1.0000001 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_TargetAboveOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), 1.0000001, 0.1));
        }

        // L07: Target -1.0000001 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_TargetBelowMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), -1.0000001, 0.1));
        }

        // L07: Alpha 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_AlphaZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), 1.0, 0.0));
        }

        // L07: A negative alpha is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_AlphaNegative_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), 1.0, -0.1));
        }

        // L07: Alpha NaN is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_AlphaNaN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), 1.0, double.NaN));
        }

        // L07: Alpha +Infinity is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Step_AlphaInfinity_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TdTrainer.Step(CreateStepWeights(), CreateStepFeatures(), 1.0, double.PositiveInfinity));
        }

        // L07: The checks go in order: null weights are reported before a wrong dimension, target and alpha.
        [TestMethod]
        public void Step_NullWeightsAndBadValues_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => TdTrainer.Step(null, new SparseVector(388), double.NaN, 0.0));
        }

        // L07: The checks go in order: a wrong dimension is reported before a wrong target.
        [TestMethod]
        public void Step_DimensionAndTarget_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => TdTrainer.Step(new SparseVector(388), CreateStepFeatures(), double.NaN, 0.1));
        }

        // L07: A non-finite q is an OverflowException: weights 384 = -ln(2) / 2 give v = tanh(-ln(2) / 2) = -1/3;
        // target 1: delta * (1 - v^2) = 4/3 * 8/9 = 1.185...; alpha = double.MaxValue makes q infinite.
        [TestMethod]
        public void Step_InfiniteQ_ThrowsOverflowException()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(384, -Math.Log(2.0) / 2.0);
            var features = new SparseVector(389);
            features.Set(384, 1.0);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(() => TdTrainer.Step(weights, features, 1.0, double.MaxValue));
        }

        // L07: An OverflowException of Dot is not caught: weights 1e308 on 384 and 385 with features 1 and 1.
        [TestMethod]
        public void Step_DotOverflows_ThrowsOverflowException()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(384, 1e308);
            weights.Set(385, 1e308);
            var features = new SparseVector(389);
            features.Set(384, 1.0);
            features.Set(385, 1.0);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(() => TdTrainer.Step(weights, features, 1.0, 0.1));
        }

        // L08: A greedy non-terminal transition (target V(s1)) and a terminal one won by black (target z = +1).
        // s0 = (BlackWinsText, black): a1; s1 = (after a1, white): f8; s2 is over, black 4 - white 3.
        [TestMethod]
        public void PlayGame_GreedyThenBlackWins_UpdatesWithValueAndPlusOne()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(BlackWinsText);
            Board s1 = Rules.Apply(s0, PlayerColor.Black, Move.Parse("a1"));
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.Black), ExpectedValue(w0, s1, PlayerColor.White), alpha);
            double[] w2 = ExpectedStep(w1, ExpectedFeatures(s1, PlayerColor.White), 1.0, alpha);
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.Black, alpha, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            AssertWeights(w2, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1"), Move.Parse("f8") }, transitions);
        }

        // L08: A terminal transition won by white has target z = -1.
        // s0 = (WhiteWinsText, black): a1; s1 = (after a1, white): e8; s2 is over, black 3 - white 4.
        [TestMethod]
        public void PlayGame_GreedyThenWhiteWins_UpdatesWithValueAndMinusOne()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(WhiteWinsText);
            Board s1 = Rules.Apply(s0, PlayerColor.Black, Move.Parse("a1"));
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.Black), ExpectedValue(w0, s1, PlayerColor.White), alpha);
            double[] w2 = ExpectedStep(w1, ExpectedFeatures(s1, PlayerColor.White), -1.0, alpha);
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.Black, alpha, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            AssertWeights(w2, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1"), Move.Parse("e8") }, transitions);
        }

        // L08: A terminal transition with a draw has target z = 0.
        // s0 = (DrawText, black): a1; s1 = (after a1, white): f8; s2 is over, black 3 - white 3.
        [TestMethod]
        public void PlayGame_GreedyThenDraw_UpdatesWithValueAndZero()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(DrawText);
            Board s1 = Rules.Apply(s0, PlayerColor.Black, Move.Parse("a1"));
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.Black), ExpectedValue(w0, s1, PlayerColor.White), alpha);
            double[] w2 = ExpectedStep(w1, ExpectedFeatures(s1, PlayerColor.White), 0.0, alpha);
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.Black, alpha, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            AssertWeights(w2, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1"), Move.Parse("f8") }, transitions);
        }

        // L08: The game is played on a copy: the input weights and the start board are not changed,
        // and the result is a new vector.
        [TestMethod]
        public void PlayGame_Greedy_KeepsWeightsAndBoard()
        {
            // Arrange
            var weights = new SparseVector(CreateWeightsArray());
            Board start = CreateBoard(DrawText);

            // Act
            ISparseVector result = TdTrainer.PlayGame(weights, start, PlayerColor.Black, 0.5, 0.0, new Random(1), null, CancellationToken.None);

            // Assert
            Assert.AreNotSame(weights, result);
            Assert.AreEqual(new SparseVector(CreateWeightsArray()), weights);
            Assert.AreEqual(DrawText, start.ToString());
        }

        // L08: Null transitions are accepted, and the weights are the same as with a list.
        [TestMethod]
        public void PlayGame_NullTransitions_ReturnsSameWeights()
        {
            // Arrange
            ISparseVector withList = TdTrainer.PlayGame(new SparseVector(CreateWeightsArray()), CreateBoard(DrawText), PlayerColor.Black, 0.5, 0.0, new Random(1), new List<Move?>(), CancellationToken.None);

            // Act
            ISparseVector withoutList = TdTrainer.PlayGame(new SparseVector(CreateWeightsArray()), CreateBoard(DrawText), PlayerColor.Black, 0.5, 0.0, new Random(1), null, CancellationToken.None);

            // Assert
            Assert.AreEqual(withList, withoutList);
        }

        // L09: Zero weights, epsilon 0: black takes the immediate win d6 although c4 and c6 come first in cell order
        // (all non-terminal children are 0, the win is +2). Target 1, v = 0: the result is alpha * phi(s0).
        [TestMethod]
        public void PlayGame_ZeroWeightsImmediateWin_TakesWinAndLearnsAlphaPhi()
        {
            // Arrange
            double alpha = 0.25;
            Board s0 = CreateBoard(BlackWinsByD6Text);
            double[] phi = ExpectedFeatures(s0, PlayerColor.Black);
            var expected = new double[389];
            for (int index = 0; index < 389; index++)
            {
                expected[index] = alpha * phi[index];
            }

            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(389), s0, PlayerColor.Black, alpha, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            AssertWeights(expected, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("d6") }, transitions);
        }

        // L10: White must pass: the update for s0 = (board, white) has target V(board, black); null is recorded.
        // Then black plays f8 greedily and wins (target +1). The generator is called once, for the move of black only.
        [TestMethod]
        public void PlayGame_Pass_UpdatesWithOpponentValueWithoutGenerator()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(WhiteMustPassText);
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.White), ExpectedValue(w0, s0, PlayerColor.Black), alpha);
            double[] w2 = ExpectedStep(w1, ExpectedFeatures(s0, PlayerColor.Black), 1.0, alpha);
            var random = new ScriptedRandom(new[] { 0.5 }, new int[0]);
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.White, alpha, 0.0, random, transitions, CancellationToken.None);

            // Assert
            AssertWeights(w2, result);
            CollectionAssert.AreEqual(new Move?[] { null, Move.Parse("f8") }, transitions);
            Assert.AreEqual(1, random.Calls);
        }

        // L11: Epsilon 1: the pass is updated (target V(board, black)); the exploratory f8 that ends the game is not.
        // Calls: NextDouble and Next(1) for f8.
        [TestMethod]
        public void PlayGame_EpsilonOneAfterPass_SkipsUpdateAfterExploratoryEnd()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(WhiteMustPassText);
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.White), ExpectedValue(w0, s0, PlayerColor.Black), alpha);
            var random = new ScriptedRandom(new[] { 0.0 }, new[] { 0 });
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.White, alpha, 1.0, random, transitions, CancellationToken.None);

            // Assert
            AssertWeights(w1, result);
            CollectionAssert.AreEqual(new Move?[] { null, Move.Parse("f8") }, transitions);
            Assert.AreEqual(2, random.Calls);
            CollectionAssert.AreEqual(new[] { 1 }, random.MaxValues);
        }

        // L11: Epsilon 1 without passes: both moves are exploratory, there is no update, and the result is
        // a new vector equal to the input. Calls: two per move, Next(1) each time.
        [TestMethod]
        public void PlayGame_EpsilonOneNoPasses_ReturnsEqualWeights()
        {
            // Arrange
            double[] w0 = CreateWeightsArray();
            var weights = new SparseVector(w0);
            var random = new ScriptedRandom(new[] { 0.3, 0.9 }, new[] { 0, 0 });
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(weights, CreateBoard(DrawText), PlayerColor.Black, 0.5, 1.0, random, transitions, CancellationToken.None);

            // Assert
            Assert.AreNotSame(weights, result);
            AssertWeights(w0, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1"), Move.Parse("f8") }, transitions);
            Assert.AreEqual(4, random.Calls);
            CollectionAssert.AreEqual(new[] { 1, 1 }, random.MaxValues);
        }

        // L11: Epsilon 0.5: NextDouble 0.5 is not below epsilon, so a1 is greedy and updated (target V(s1));
        // NextDouble 0.25 is below epsilon, so f8 is exploratory, ends the game and is not updated.
        [TestMethod]
        public void PlayGame_GreedyThenExploratoryEnd_UpdatesOnlyGreedy()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(DrawText);
            Board s1 = Rules.Apply(s0, PlayerColor.Black, Move.Parse("a1"));
            double[] w0 = CreateWeightsArray();
            double[] w1 = ExpectedStep(w0, ExpectedFeatures(s0, PlayerColor.Black), ExpectedValue(w0, s1, PlayerColor.White), alpha);
            var random = new ScriptedRandom(new[] { 0.5, 0.25 }, new[] { 0 });
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(w0), s0, PlayerColor.Black, alpha, 0.5, random, transitions, CancellationToken.None);

            // Assert
            AssertWeights(w1, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1"), Move.Parse("f8") }, transitions);
            Assert.AreEqual(3, random.Calls);
        }

        // L11: An exploratory move is moves[Next(n)]: black has c4, c6, d6, so Next(3) is called; it returns 1 - c6.
        // The generator cancels the token on this second call, so the game stops before the next transition.
        [TestMethod]
        public void PlayGame_ExploratoryMove_TakesMoveByNextIndex()
        {
            // Arrange
            var source = new CancellationTokenSource();
            var random = new ScriptedRandom(new[] { 0.0 }, new[] { 1 });
            random.CancelAtCall = 2;
            random.CancelSource = source;
            var transitions = new List<Move?>();

            // Act
            Assert.ThrowsException<OperationCanceledException>(
                () => TdTrainer.PlayGame(new SparseVector(389), CreateBoard(BlackWinsByD6Text), PlayerColor.Black, 0.1, 0.5, random, transitions, source.Token));

            // Assert
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("c6") }, transitions);
            CollectionAssert.AreEqual(new[] { 3 }, random.MaxValues);
        }

        // L12: Zero weights, epsilon 0, initial position, black to move: every child is 0 and none is terminal,
        // so the first move in cell order, d3, is chosen.
        [TestMethod]
        public void PlayGame_EqualValuesBlack_ChoosesFirstMove()
        {
            // Arrange
            var transitions = new List<Move?>();

            // Act
            TdTrainer.PlayGame(new SparseVector(389), CreateBoard(InitialText), PlayerColor.Black, 0.1, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d3"), transitions[0]);
        }

        // L12: Zero weights, epsilon 0, initial position, white to move: the first move in cell order, e3, is chosen.
        [TestMethod]
        public void PlayGame_EqualValuesWhite_ChoosesFirstMove()
        {
            // Arrange
            var transitions = new List<Move?>();

            // Act
            TdTrainer.PlayGame(new SparseVector(389), CreateBoard(InitialText), PlayerColor.White, 0.1, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("e3"), transitions[0]);
        }

        // L12: Weight 388 = 1: V = tanh((dB - dW) / 64). White: a1 gives tanh(-2/64), d8 gives tanh(-4/64);
        // white takes the least value, d8, although a1 comes first.
        [TestMethod]
        public void PlayGame_WhiteGreedy_ChoosesLeastValue()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(388, 1.0);
            Board start = CreateBoard(WhiteBestNotFirstText);
            double[] w = new double[389];
            w[388] = 1.0;
            double a1Value = ExpectedValue(w, Rules.Apply(start, PlayerColor.White, Move.Parse("a1")), PlayerColor.Black);
            double d8Value = ExpectedValue(w, Rules.Apply(start, PlayerColor.White, Move.Parse("d8")), PlayerColor.Black);
            var transitions = new List<Move?>();

            // Act
            TdTrainer.PlayGame(weights, start, PlayerColor.White, 0.1, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            Assert.IsTrue(d8Value < a1Value);
            Assert.AreEqual(Move.Parse("d8"), transitions[0]);
        }

        // L12: Weight 388 = 1: black: a1 gives tanh(2/64), d8 gives tanh(4/64); black takes the greatest value, d8.
        [TestMethod]
        public void PlayGame_BlackGreedy_ChoosesGreatestValue()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(388, 1.0);
            Board start = CreateBoard(BlackBestNotFirstText);
            double[] w = new double[389];
            w[388] = 1.0;
            double a1Value = ExpectedValue(w, Rules.Apply(start, PlayerColor.Black, Move.Parse("a1")), PlayerColor.White);
            double d8Value = ExpectedValue(w, Rules.Apply(start, PlayerColor.Black, Move.Parse("d8")), PlayerColor.White);
            var transitions = new List<Move?>();

            // Act
            TdTrainer.PlayGame(weights, start, PlayerColor.Black, 0.1, 0.0, new Random(1), transitions, CancellationToken.None);

            // Assert
            Assert.IsTrue(d8Value > a1Value);
            Assert.AreEqual(Move.Parse("d8"), transitions[0]);
        }

        // L13: Null weights are rejected with ArgumentNullException before every other check.
        [TestMethod]
        public void PlayGame_NullWeights_ThrowsArgumentNullException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentNullException>(
                () => TdTrainer.PlayGame(null, null, (PlayerColor)0, 0.0, 2.0, null, null, CancellationToken.None));

            // Assert
            Assert.AreEqual("weights", exception.ParamName);
        }

        // L13: A null start board is rejected with ArgumentNullException.
        [TestMethod]
        public void PlayGame_NullStart_ThrowsArgumentNullException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentNullException>(
                () => TdTrainer.PlayGame(new SparseVector(388), null, PlayerColor.Black, 0.1, 0.0, null, null, CancellationToken.None));

            // Assert
            Assert.AreEqual("start", exception.ParamName);
        }

        // L13: A null generator is rejected with ArgumentNullException.
        [TestMethod]
        public void PlayGame_NullRandom_ThrowsArgumentNullException()
        {
            // Arrange

            // Act
            var exception = Assert.ThrowsException<ArgumentNullException>(
                () => TdTrainer.PlayGame(new SparseVector(388), CreateBoard(InitialText), PlayerColor.Black, 0.1, 0.0, null, null, CancellationToken.None));

            // Assert
            Assert.AreEqual("random", exception.ParamName);
        }

        // L13: Weights of dimension 388 are rejected with ArgumentException before the alpha check.
        [TestMethod]
        public void PlayGame_Dimension388_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(
                () => TdTrainer.PlayGame(new SparseVector(388), CreateBoard(InitialText), PlayerColor.Black, 0.0, 0.0, new Random(1), null, CancellationToken.None));
        }

        // L13: An unknown colour is rejected with ArgumentException before the alpha check.
        [TestMethod]
        public void PlayGame_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(
                () => TdTrainer.PlayGame(new SparseVector(389), CreateBoard(InitialText), (PlayerColor)0, 0.0, 0.0, new Random(1), null, CancellationToken.None));
        }

        // L13: Alpha 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_AlphaZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(0.0, 0.0);
        }

        // L13: A negative alpha is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_AlphaNegative_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(-0.1, 0.0);
        }

        // L13: Alpha NaN is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_AlphaNaN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(double.NaN, 0.0);
        }

        // L13: Alpha +Infinity is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_AlphaInfinity_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(double.PositiveInfinity, 0.0);
        }

        // L13: Epsilon below 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_EpsilonNegative_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(0.1, -0.1);
        }

        // L13: Epsilon above 1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_EpsilonAboveOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(0.1, 1.1);
        }

        // L13: Epsilon NaN is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void PlayGame_EpsilonNaN_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            AssertPlayGameOutOfRange(0.1, double.NaN);
        }

        // L13: A cancelled token stops the game at the first transition with OperationCanceledException;
        // the input weights and the board are not changed, and nothing is recorded.
        [TestMethod]
        public void PlayGame_CancelledToken_ThrowsAndKeepsInputs()
        {
            // Arrange
            var weights = new SparseVector(CreateWeightsArray());
            Board start = CreateBoard(DrawText);
            var transitions = new List<Move?>();
            var source = new CancellationTokenSource();
            source.Cancel();

            // Act
            Assert.ThrowsException<OperationCanceledException>(
                () => TdTrainer.PlayGame(weights, start, PlayerColor.Black, 0.5, 0.0, new Random(1), transitions, source.Token));

            // Assert
            Assert.AreEqual(new SparseVector(CreateWeightsArray()), weights);
            Assert.AreEqual(DrawText, start.ToString());
            Assert.AreEqual(0, transitions.Count);
        }

        // L13: The token cancelled during the first move stops the game before the second transition;
        // the first transition stays recorded.
        [TestMethod]
        public void PlayGame_CancelledDuringGame_ThrowsWithRecordedTransitions()
        {
            // Arrange
            var source = new CancellationTokenSource();
            var random = new ScriptedRandom(new[] { 0.5, 0.5 }, new int[0]);
            random.CancelAtCall = 1;
            random.CancelSource = source;
            var transitions = new List<Move?>();

            // Act
            Assert.ThrowsException<OperationCanceledException>(
                () => TdTrainer.PlayGame(new SparseVector(CreateWeightsArray()), CreateBoard(DrawText), PlayerColor.Black, 0.5, 0.0, random, transitions, source.Token));

            // Assert
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("a1") }, transitions);
            Assert.AreEqual(1, random.Calls);
        }

        // L13: An OverflowException of the evaluation is not caught: weights 384 = 1e308 and 385 = -1e308;
        // the child of a1 with white to move gives 1e308 + 1e308.
        [TestMethod]
        public void PlayGame_ValueOverflows_ThrowsOverflowException()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(384, 1e308);
            weights.Set(385, -1e308);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(
                () => TdTrainer.PlayGame(weights, CreateBoard(DrawText), PlayerColor.Black, 0.5, 0.0, new Random(1), null, CancellationToken.None));
        }

        // L18: A null config is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullConfig_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new TdTrainer(null, new Random(1)));
        }

        // L18: A null generator is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullRandom_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new TdTrainer(CreateConfig(3), null));
        }

        // L18: A new trainer keeps the config and has zero weights of dimension 389, no games and an empty last game.
        [TestMethod]
        public void Constructor_Arguments_SetsInitialState()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(3);

            // Act
            var trainer = new TdTrainer(config, new Random(1));

            // Assert
            Assert.AreSame(config, trainer.Config);
            Assert.AreEqual(0, trainer.GamesPlayed);
            Assert.AreEqual(389, trainer.Weights.Dimension);
            Assert.AreEqual(0, trainer.Weights.NonZeroCount);
            Assert.AreEqual(0, trainer.LastGame.Length);
        }

        // L18: TrainGame adds one game and raises GameCompleted once, after the state is updated.
        [TestMethod]
        public void TrainGame_FirstGame_RaisesEventOnceAfterUpdate()
        {
            // Arrange
            var trainer = new TdTrainer(CreateConfig(3), new Random(6));
            int events = 0;
            int gamesInHandler = -1;
            int lastGameLengthInHandler = -1;
            ISparseVector weightsInHandler = null;
            object senderInHandler = null;
            EventArgs argsInHandler = null;
            trainer.GameCompleted += (sender, args) =>
            {
                events++;
                senderInHandler = sender;
                argsInHandler = args;
                gamesInHandler = trainer.GamesPlayed;
                lastGameLengthInHandler = trainer.LastGame.Length;
                weightsInHandler = trainer.Weights;
            };

            // Act
            trainer.TrainGame(CancellationToken.None);

            // Assert
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(1, events);
            Assert.AreSame(trainer, senderInHandler);
            Assert.AreSame(EventArgs.Empty, argsInHandler);
            Assert.AreEqual(1, gamesInHandler);
            Assert.AreEqual(trainer.LastGame.Length, lastGameLengthInHandler);
            Assert.IsTrue(lastGameLengthInHandler > 0);
            Assert.AreEqual(trainer.Weights, weightsInHandler);
        }

        // L18: LastGame is a whole game from the initial position to the end: replaying it through Rules
        // accepts every move, has null exactly where the side to move has no move, and ends the game.
        [TestMethod]
        public void TrainGame_FirstGame_LastGameReplaysToEnd()
        {
            // Arrange
            var trainer = new TdTrainer(CreateConfig(3), new Random(6));

            // Act
            trainer.TrainGame(CancellationToken.None);

            // Assert
            Board board = Board.CreateInitial();
            PlayerColor side = PlayerColor.Black;
            foreach (Move? transition in trainer.LastGame)
            {
                Assert.IsFalse(Rules.IsGameOver(board));
                if (transition.HasValue)
                {
                    Assert.IsTrue(Rules.IsValidMove(board, side, transition.Value));
                    board = Rules.Apply(board, side, transition.Value);
                }
                else
                {
                    Assert.IsFalse(Rules.HasValidMove(board, side));
                }

                side = Rules.Opponent(side);
            }

            Assert.IsTrue(Rules.IsGameOver(board));
        }

        // L18: The weights after a game are finite and equal PlayGame from zero weights, the initial position,
        // black, AlphaAt(1), EpsilonAt(1) and a generator with the same seed.
        [TestMethod]
        public void TrainGame_FirstGame_WeightsEqualPlayGame()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(3);
            var trainer = new TdTrainer(config, new Random(6));
            var transitions = new List<Move?>();
            ISparseVector expected = TdTrainer.PlayGame(new SparseVector(389), Board.CreateInitial(), PlayerColor.Black, config.AlphaAt(1), config.EpsilonAt(1), new Random(6), transitions, CancellationToken.None);

            // Act
            trainer.TrainGame(CancellationToken.None);

            // Assert
            ISparseVector weights = trainer.Weights;
            Assert.AreEqual(expected, weights);
            Assert.IsTrue(weights.NonZeroCount > 0);
            foreach (SparseEntry entry in weights.NonZeroEntries())
            {
                Assert.IsFalse(double.IsNaN(entry.Value) || double.IsInfinity(entry.Value));
            }

            CollectionAssert.AreEqual(transitions, trainer.LastGame);
        }

        // L18: Weights and LastGame return a new copy on every call; changing a copy does not affect the trainer.
        [TestMethod]
        public void WeightsAndLastGame_ChangedCopies_DoNotAffectTrainer()
        {
            // Arrange
            var trainer = new TdTrainer(CreateConfig(3), new Random(6));
            trainer.TrainGame(CancellationToken.None);
            ISparseVector firstWeights = trainer.Weights;
            Move?[] firstGame = trainer.LastGame;
            ISparseVector savedWeights = trainer.Weights;
            Move? savedMove = firstGame[0];

            // Act
            firstWeights.Set(384, 123.0);
            firstGame[0] = null;

            // Assert
            Assert.AreNotSame(firstWeights, trainer.Weights);
            Assert.AreNotSame(firstGame, trainer.LastGame);
            Assert.AreEqual(savedWeights, trainer.Weights);
            Assert.AreEqual(savedMove, trainer.LastGame[0]);
        }

        // L18: Two trainers with the same seed have equal weights and last games after three games.
        [TestMethod]
        public void TrainGame_SameSeedThreeGames_GivesEqualWeights()
        {
            // Arrange
            var first = new TdTrainer(CreateConfig(3), new Random(11));
            var second = new TdTrainer(CreateConfig(3), new Random(11));

            // Act
            for (int game = 0; game < 3; game++)
            {
                first.TrainGame(CancellationToken.None);
                second.TrainGame(CancellationToken.None);
            }

            // Assert
            Assert.AreEqual(3, first.GamesPlayed);
            Assert.AreEqual(first.Weights, second.Weights);
            CollectionAssert.AreEqual(first.LastGame, second.LastGame);
        }

        // L18: When Games are played, TrainGame throws InvalidOperationException and changes nothing.
        [TestMethod]
        public void TrainGame_GamesExhausted_ThrowsInvalidOperationException()
        {
            // Arrange
            var trainer = new TdTrainer(CreateConfig(1), new Random(6));
            trainer.TrainGame(CancellationToken.None);
            ISparseVector weights = trainer.Weights;
            int events = 0;
            trainer.GameCompleted += (sender, args) => events++;

            // Act
            Assert.ThrowsException<InvalidOperationException>(() => trainer.TrainGame(CancellationToken.None));

            // Assert
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(weights, trainer.Weights);
            Assert.AreEqual(0, events);
        }

        // L19: The generator throws OverflowException on its 20th call in the second game: the exception passes through,
        // and the weights, GamesPlayed and LastGame stay as after the first game; no event is raised.
        [TestMethod]
        public void TrainGame_OverflowInSecondGame_KeepsFirstGameState()
        {
            // Arrange
            var random = new FaultyRandom(6);
            var trainer = new TdTrainer(CreateConfig(3), random);
            int events = 0;
            trainer.GameCompleted += (sender, args) => events++;
            trainer.TrainGame(CancellationToken.None);
            ISparseVector weights = trainer.Weights;
            Move?[] lastGame = trainer.LastGame;
            random.FailAtCall = random.Calls + 20;

            // Act
            Assert.ThrowsException<OverflowException>(() => trainer.TrainGame(CancellationToken.None));

            // Assert
            Assert.AreEqual(random.FailAtCall, random.Calls);
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(weights, trainer.Weights);
            CollectionAssert.AreEqual(lastGame, trainer.LastGame);
            Assert.AreEqual(1, events);
        }

        // L19: The generator cancels the token on its 20th call in the second game: OperationCanceledException
        // passes through, and the state stays as after the first game; no event is raised.
        [TestMethod]
        public void TrainGame_CancelledInSecondGame_KeepsFirstGameState()
        {
            // Arrange
            var source = new CancellationTokenSource();
            var random = new FaultyRandom(6);
            var trainer = new TdTrainer(CreateConfig(3), random);
            int events = 0;
            trainer.GameCompleted += (sender, args) => events++;
            trainer.TrainGame(source.Token);
            ISparseVector weights = trainer.Weights;
            Move?[] lastGame = trainer.LastGame;
            random.CancelSource = source;
            random.CancelAtCall = random.Calls + 20;

            // Act
            Assert.ThrowsException<OperationCanceledException>(() => trainer.TrainGame(source.Token));

            // Assert
            Assert.AreEqual(random.CancelAtCall, random.Calls);
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(weights, trainer.Weights);
            CollectionAssert.AreEqual(lastGame, trainer.LastGame);
            Assert.AreEqual(1, events);
        }

        // L23: The cancellation is observed before every move: from WhiteMustPassText with black to move the only move f8
        // ends the game, and the generator cancels the token on its NextDouble (0.5, epsilon 0). PlayGame throws nothing:
        // with zero weights and alpha 0.5 it returns the weights after the terminal update with target +1, because the game
        // is finished before the next check of the token.
        [TestMethod]
        public void PlayGame_CancelledDuringLastMove_ReturnsTerminalUpdate()
        {
            // Arrange
            double alpha = 0.5;
            Board s0 = CreateBoard(WhiteMustPassText);
            double[] expected = ExpectedStep(new double[389], ExpectedFeatures(s0, PlayerColor.Black), 1.0, alpha);
            var source = new CancellationTokenSource();
            var random = new ScriptedRandom(new[] { 0.5 }, new int[0]);
            random.CancelAtCall = 1;
            random.CancelSource = source;
            var transitions = new List<Move?>();

            // Act
            ISparseVector result = TdTrainer.PlayGame(new SparseVector(389), s0, PlayerColor.Black, alpha, 0.0, random, transitions, source.Token);

            // Assert
            Assert.IsTrue(source.IsCancellationRequested);
            Assert.AreEqual(1, random.Calls);
            AssertWeights(expected, result);
            CollectionAssert.AreEqual(new Move?[] { Move.Parse("f8") }, transitions);
        }

        // L24: The generator (new Random(6) with a counter) cancels the token on its last call in the first game, that is
        // during the last move, after the last check of the token: the game is counted - GamesPlayed 1, GameCompleted once,
        // LastGame and the weights of the reference trainer. The next TrainGame with the same token throws
        // OperationCanceledException and changes neither the weights nor the counter.
        [TestMethod]
        public void TrainGame_CancelledDuringLastMove_CountsGame()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(3);
            var counting = new FaultyRandom(6);
            var reference = new TdTrainer(config, counting);
            reference.TrainGame(CancellationToken.None);
            var source = new CancellationTokenSource();
            var random = new FaultyRandom(6);
            random.CancelSource = source;
            random.CancelAtCall = counting.Calls;
            var trainer = new TdTrainer(config, random);
            int events = 0;
            trainer.GameCompleted += (sender, args) => events++;

            // Act
            trainer.TrainGame(source.Token);

            // Assert
            Assert.IsTrue(source.IsCancellationRequested);
            Assert.AreEqual(counting.Calls, random.Calls);
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(1, events);
            CollectionAssert.AreEqual(reference.LastGame, trainer.LastGame);
            Assert.AreEqual(reference.Weights, trainer.Weights);
            ISparseVector weights = trainer.Weights;
            Assert.ThrowsException<OperationCanceledException>(() => trainer.TrainGame(source.Token));
            Assert.AreEqual(1, trainer.GamesPlayed);
            Assert.AreEqual(weights, trainer.Weights);
            Assert.AreEqual(1, events);
        }

        // L20: Schedule of games k >= 2 by A.4 with K = 3: alpha_k = 0.1 + (0.05 - 0.1) * (k - 1) / 2 gives 0.1, 0.075, 0.05;
        // epsilon_k = 0.6 + (0.0 - 0.6) * (k - 1) / 2 gives 0.6, 0.3, 0.0. After each TrainGame the trainer equals a chain
        // of PlayGame calls with these literals on one generator new Random(7), each game from the initial position with
        // black to move and the weights of the previous game. In double AlphaAt(2) is 0.07500000000000001, one unit
        // in the last place from the literal 0.075, so the weights are compared with the tolerance 1e-12.
        [TestMethod]
        public void TrainGame_ThreeGames_FollowsAlphaAndEpsilonSchedule()
        {
            // Arrange
            var trainer = new TdTrainer(new ExperimentConfig(3, 0.1, 0.05, 0.6, 0.0, 1, 1, 100.0, 7), new Random(7));
            double[] alphas = { 0.1, 0.075, 0.05 };
            double[] epsilons = { 0.6, 0.3, 0.0 };
            var chainRandom = new Random(7);
            ISparseVector chainWeights = new SparseVector(389);

            for (int game = 0; game < 3; game++)
            {
                var transitions = new List<Move?>();
                chainWeights = TdTrainer.PlayGame(chainWeights, Board.CreateInitial(), PlayerColor.Black, alphas[game], epsilons[game], chainRandom, transitions, CancellationToken.None);

                // Act
                trainer.TrainGame(CancellationToken.None);

                // Assert
                Assert.AreEqual(game + 1, trainer.GamesPlayed);
                Assert.IsTrue(chainWeights.ApproximatelyEquals(trainer.Weights, Tolerance), "Game " + (game + 1));
                CollectionAssert.AreEqual(transitions, trainer.LastGame, "Game " + (game + 1));
            }
        }

        // L22: With 4 games and epsilon 0.1 to 0.0 the last game gets epsilon exactly 0.0: four TrainGame calls
        // throw nothing and GamesPlayed is 4.
        [TestMethod]
        public void TrainGame_FourGamesEpsilonToZero_PlaysAllGames()
        {
            // Arrange
            var trainer = new TdTrainer(new ExperimentConfig(4, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 8), new Random(8));

            // Act
            for (int game = 0; game < 4; game++)
            {
                trainer.TrainGame(CancellationToken.None);
            }

            // Assert
            Assert.AreEqual(4, trainer.GamesPlayed);
        }

        // Asserts that PlayGame with valid other arguments rejects alpha or epsilon with ArgumentOutOfRangeException.
        private static void AssertPlayGameOutOfRange(double alpha, double epsilon)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => TdTrainer.PlayGame(new SparseVector(389), CreateBoard(InitialText), PlayerColor.Black, alpha, epsilon, new Random(1), null, CancellationToken.None));
        }

        // Config with the given number of games: alpha 0.1 to 0.05, epsilon 0.1 to 0, seed 7.
        private static ExperimentConfig CreateConfig(int games)
        {
            return new ExperimentConfig(games, 0.1, 0.05, 0.1, 0.0, 1, 1, 100.0, 7);
        }

        // Step weights: 28 = 0.4, 100 = 0.7, 384 = 0.6, 385 = 0.5.
        private static SparseVector CreateStepWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(28, 0.4);
            weights.Set(100, 0.7);
            weights.Set(384, 0.6);
            weights.Set(385, 0.5);
            return weights;
        }

        // Step features: 28 = 1, 384 = 1, 385 = -1.
        private static SparseVector CreateStepFeatures()
        {
            var features = new SparseVector(389);
            features.Set(28, 1.0);
            features.Set(384, 1.0);
            features.Set(385, -1.0);
            return features;
        }

        // Non-zero starting weights for the short games: black a1, white b1, black g8 and white h8 at stage 0,
        // bias, side, mobility, corners and discs.
        private static double[] CreateWeightsArray()
        {
            var weights = new double[389];
            weights[0] = 0.3;
            weights[64 + 1] = -0.4;
            weights[62] = 0.2;
            weights[64 + 63] = -0.1;
            weights[384] = 0.05;
            weights[385] = 0.15;
            weights[386] = 0.5;
            weights[387] = 0.7;
            weights[388] = 1.2;
            return weights;
        }

        // Independent features by schema v1 as an array.
        private static double[] ExpectedFeatures(Board board, PlayerColor sideToMove)
        {
            var features = new double[389];
            int black = board.Count(PlayerColor.Black);
            int white = board.Count(PlayerColor.White);
            int discs = black + white;
            int stage = discs <= 20 ? 0 : discs <= 40 ? 1 : 2;
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    PlayerColor? disc = board[row, column];
                    if (disc.HasValue)
                    {
                        features[128 * stage + (disc.Value == PlayerColor.Black ? 0 : 64) + 8 * row + column] = 1.0;
                    }
                }
            }

            features[384] = 1.0;
            features[385] = sideToMove == PlayerColor.Black ? 1.0 : -1.0;
            int blackMoves = Rules.GetValidMoves(board, PlayerColor.Black).Length;
            int whiteMoves = Rules.GetValidMoves(board, PlayerColor.White).Length;
            features[386] = blackMoves + whiteMoves == 0 ? 0.0 : (blackMoves - whiteMoves) / (double)(blackMoves + whiteMoves);
            int corners = 0;
            foreach (PlayerColor? disc in new[] { board[0, 0], board[0, 7], board[7, 0], board[7, 7] })
            {
                corners += disc == PlayerColor.Black ? 1 : disc == PlayerColor.White ? -1 : 0;
            }

            features[387] = corners / 4.0;
            features[388] = (black - white) / 64.0;
            return features;
        }

        // Independent V(s; w) = tanh(w . phi(s)).
        private static double ExpectedValue(double[] weights, Board board, PlayerColor sideToMove)
        {
            return Math.Tanh(Dot(weights, ExpectedFeatures(board, sideToMove)));
        }

        // Independent update by B.3: w + alpha * (target - v) * (1 - v^2) * phi, v = tanh(w . phi).
        private static double[] ExpectedStep(double[] weights, double[] features, double target, double alpha)
        {
            double v = Math.Tanh(Dot(weights, features));
            double q = alpha * (target - v) * (1.0 - v * v);
            var result = new double[weights.Length];
            for (int index = 0; index < weights.Length; index++)
            {
                result[index] = weights[index] + q * features[index];
            }

            return result;
        }

        private static double Dot(double[] left, double[] right)
        {
            double sum = 0.0;
            for (int index = 0; index < left.Length; index++)
            {
                sum += left[index] * right[index];
            }

            return sum;
        }

        // Compares every coordinate with the tolerance 1e-12.
        private static void AssertWeights(double[] expected, ISparseVector actual)
        {
            Assert.AreEqual(389, actual.Dimension);
            for (int index = 0; index < expected.Length; index++)
            {
                Assert.AreEqual(expected[index], actual.Get(index), Tolerance, "Index " + index);
            }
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

        // Test generator: returns the scripted NextDouble and Next values in order, counts the calls,
        // records the bounds of Next and may cancel a source on the given call.
        private sealed class ScriptedRandom : Random
        {
            private readonly double[] doubles;
            private readonly int[] integers;
            private int nextDouble;
            private int nextInteger;

            public ScriptedRandom(double[] doubles, int[] integers)
            {
                this.doubles = doubles;
                this.integers = integers;
            }

            public int Calls { get; private set; }

            public List<int> MaxValues { get; } = new List<int>();

            public int CancelAtCall { get; set; }

            public CancellationTokenSource CancelSource { get; set; }

            public override double NextDouble()
            {
                Count();
                return doubles[nextDouble++];
            }

            public override int Next(int maxValue)
            {
                Count();
                MaxValues.Add(maxValue);
                return integers[nextInteger++];
            }

            private void Count()
            {
                Calls++;
                if (Calls == CancelAtCall)
                {
                    CancelSource.Cancel();
                }
            }
        }

        // Test generator: a seeded generator that counts the calls and throws OverflowException
        // or cancels a source on the given call.
        private sealed class FaultyRandom : Random
        {
            public FaultyRandom(int seed)
                : base(seed)
            {
            }

            public int Calls { get; private set; }

            public int FailAtCall { get; set; }

            public int CancelAtCall { get; set; }

            public CancellationTokenSource CancelSource { get; set; }

            public override double NextDouble()
            {
                Count();
                return base.NextDouble();
            }

            public override int Next(int maxValue)
            {
                Count();
                return base.Next(maxValue);
            }

            private void Count()
            {
                Calls++;
                if (Calls == FailAtCall)
                {
                    throw new OverflowException("Test generator overflow.");
                }

                if (Calls == CancelAtCall)
                {
                    CancelSource.Cancel();
                }
            }
        }
    }
}
