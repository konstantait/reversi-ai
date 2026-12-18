using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class LinearEvaluatorUnitTest
    {
        // d4 and e5 white, e4 and d5 black; features 28, 35, 91, 100, 384 and 385 (+1 black, -1 white).
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // L05: Zero weights evaluate every position to 0.
        [TestMethod]
        public void Evaluate_ZeroWeights_ReturnsZero()
        {
            // Arrange
            var evaluator = new LinearEvaluator(new SparseVector(389));

            // Act
            double value = evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.Black);

            // Assert
            Assert.AreEqual(0.0, value);
        }

        // L05: Black to move: w28 + w384 + w385 = 0.5 + 0.3 - 0.2 = 0.6; the value is tanh(0.6).
        [TestMethod]
        public void Evaluate_GivenWeightsBlackToMove_ReturnsTanhOfSum()
        {
            // Arrange
            var evaluator = new LinearEvaluator(CreateWeights());

            // Act
            double value = evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.Black);

            // Assert
            Assert.AreEqual(Math.Tanh(0.6), value, 1e-12);
        }

        // L05: White to move: w28 + w384 - w385 = 0.5 + 0.3 + 0.2 = 1.0; the value is tanh(1.0).
        [TestMethod]
        public void Evaluate_GivenWeightsWhiteToMove_ReturnsTanhOfSum()
        {
            // Arrange
            var evaluator = new LinearEvaluator(CreateWeights());

            // Act
            double value = evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.White);

            // Assert
            Assert.AreEqual(Math.Tanh(1.0), value, 1e-12);
        }

        // L05: The constructor keeps a copy: a later change of the source vector does not affect the evaluator.
        [TestMethod]
        public void Constructor_SourceChangedLater_KeepsCopy()
        {
            // Arrange
            ISparseVector source = CreateWeights();
            var evaluator = new LinearEvaluator(source);

            // Act
            source.Set(384, 5.0);
            double value = evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.Black);

            // Assert
            Assert.AreEqual(Math.Tanh(0.6), value, 1e-12);
            Assert.AreEqual(0.3, evaluator.Weights.Get(384));
        }

        // L05: Weights returns a new copy equal to the source on every call; changing it does not affect the evaluator.
        [TestMethod]
        public void Weights_ChangedCopy_DoesNotAffectEvaluator()
        {
            // Arrange
            var evaluator = new LinearEvaluator(CreateWeights());

            // Act
            ISparseVector first = evaluator.Weights;
            first.Set(384, 5.0);
            ISparseVector second = evaluator.Weights;

            // Assert
            Assert.AreNotSame(first, second);
            Assert.AreEqual(CreateWeights(), second);
            Assert.AreEqual(Math.Tanh(0.6), evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.Black), 1e-12);
        }

        // L05: A null weights vector is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullWeights_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new LinearEvaluator(null));
        }

        // L05: Dimension 388 is rejected with ArgumentException.
        [TestMethod]
        public void Constructor_Dimension388_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new LinearEvaluator(new SparseVector(388)));
        }

        // L05: Evaluate rejects a null board with ArgumentNullException, as Extract.
        [TestMethod]
        public void Evaluate_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var evaluator = new LinearEvaluator(CreateWeights());

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => evaluator.Evaluate(null, PlayerColor.Black));
        }

        // L05: Evaluate rejects an unknown colour with ArgumentException, as Extract.
        [TestMethod]
        public void Evaluate_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            var evaluator = new LinearEvaluator(CreateWeights());

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => evaluator.Evaluate(CreateBoard(InitialText), (PlayerColor)0));
        }

        // L06: Finite weights 1e308 on the bias 384 and the side 385 with black to move: 1e308 + 1e308
        // overflows in Dot, and the OverflowException is not caught.
        [TestMethod]
        public void Evaluate_DotOverflows_ThrowsOverflowException()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(384, 1e308);
            weights.Set(385, 1e308);
            var evaluator = new LinearEvaluator(weights);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(() => evaluator.Evaluate(CreateBoard(InitialText), PlayerColor.Black));
        }

        // Weights 28 (black e4 at stage 0) = 0.5, bias 384 = 0.3, side 385 = -0.2, 200 (unused) = 7.
        private static ISparseVector CreateWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(28, 0.5);
            weights.Set(200, 7.0);
            weights.Set(384, 0.3);
            weights.Set(385, -0.2);
            return weights;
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
