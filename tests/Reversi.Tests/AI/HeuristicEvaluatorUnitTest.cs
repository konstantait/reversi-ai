using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class HeuristicEvaluatorUnitTest
    {
        private const double Tolerance = 1e-12;

        // Discs on d4, e4, d5, e5 have weight 0; black and white have 4 moves each.
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black owns the corner a1, white is on b1.
        // Discs: a1 black 100 * (+1) = 100; b1 white -20 * (-1) = +20; sum 120.
        // Moves: black has c1 (flips b1), mB = 1; white has none, mW = 0; mobility 5 * (1 - 0) = 5.
        // raw = 120 + 5 = 125.
        private const string BlackCornerText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........";

        // White owns the corner h8, black is on g7 and g8.
        // Discs: g7 black -50 * (+1) = -50; g8 black -20 * (+1) = -20; h8 white 100 * (-1) = -100; sum -170.
        // Moves: black has none, mB = 0; white has f6 (flips g7) and f8 (flips g8), mW = 2; mobility 5 * (0 - 2) = -10.
        // raw = -170 - 10 = -180.
        private const string WhiteCornerText =
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......B.\n" +
            "......BW";

        // All cells black: the sum of the table is 2 * (190 - 148 + 20 + 8) = 140; no moves, mobility 0.
        // raw = 140.
        private const string FullBlackText =
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB";

        // P05: The initial position with black to move is evaluated as 0.
        [TestMethod]
        public void Evaluate_InitialBlackToMove_ReturnsZero()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(0.0, value);
        }

        // P05: The initial position with white to move is evaluated as 0.
        [TestMethod]
        public void Evaluate_InitialWhiteToMove_ReturnsZero()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.White);

            // Assert
            Assert.AreEqual(0.0, value);
        }

        // P06: Black owns a corner: raw = 125 (see BlackCornerText), the value is tanh(125 / 100) and positive.
        [TestMethod]
        public void Evaluate_BlackOwnsCorner_ReturnsTanhOfRaw()
        {
            // Arrange
            Board board = CreateBoard(BlackCornerText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(Math.Tanh(125.0 / 100.0), value, Tolerance);
            Assert.IsTrue(value > 0.0);
        }

        // P06: White owns a corner: raw = -180 (see WhiteCornerText), the value is tanh(-180 / 100) and negative.
        [TestMethod]
        public void Evaluate_WhiteOwnsCorner_ReturnsTanhOfRaw()
        {
            // Arrange
            Board board = CreateBoard(WhiteCornerText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.White);

            // Assert
            Assert.AreEqual(Math.Tanh(-180.0 / 100.0), value, Tolerance);
            Assert.IsTrue(value < 0.0);
        }

        // P06: The side to move does not change the value: raw = 125 with white to move as well.
        [TestMethod]
        public void Evaluate_BlackOwnsCornerWhiteToMove_ReturnsSameValue()
        {
            // Arrange
            Board board = CreateBoard(BlackCornerText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.White);

            // Assert
            Assert.AreEqual(Math.Tanh(125.0 / 100.0), value, Tolerance);
        }

        // P06: The scale divides raw: raw = 125, scale 50, the value is tanh(125 / 50).
        [TestMethod]
        public void Evaluate_Scale50_ReturnsTanhOfRawOverScale()
        {
            // Arrange
            Board board = CreateBoard(BlackCornerText);
            var evaluator = new HeuristicEvaluator(50.0);

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(Math.Tanh(125.0 / 50.0), value, Tolerance);
        }

        // P06: A full black board sums the whole table: raw = 140, the value is tanh(140 / 100).
        [TestMethod]
        public void Evaluate_FullBlackBoard_ReturnsTanhOfTableSum()
        {
            // Arrange
            Board board = CreateBoard(FullBlackText);
            var evaluator = new HeuristicEvaluator();

            // Act
            double value = evaluator.Evaluate(board, PlayerColor.Black);

            // Assert
            Assert.AreEqual(Math.Tanh(140.0 / 100.0), value, Tolerance);
        }

        // P07: The default constructor sets the scale to DefaultScale, which is 100.
        [TestMethod]
        public void Constructor_Default_SetsScale100()
        {
            // Arrange

            // Act
            var evaluator = new HeuristicEvaluator();

            // Assert
            Assert.AreEqual(100.0, HeuristicEvaluator.DefaultScale);
            Assert.AreEqual(100.0, evaluator.Scale);
        }

        // P07: A finite positive scale is kept.
        [TestMethod]
        public void Constructor_PositiveScale_SetsScale()
        {
            // Arrange

            // Act
            var evaluator = new HeuristicEvaluator(2.5);

            // Assert
            Assert.AreEqual(2.5, evaluator.Scale);
        }

        // P07: A zero scale is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_ZeroScale_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HeuristicEvaluator(0.0));
        }

        // P07: A negative scale is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_NegativeScale_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HeuristicEvaluator(-1.0));
        }

        // P07: A NaN scale is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_NaNScale_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HeuristicEvaluator(double.NaN));
        }

        // P07: A positive infinite scale is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_PositiveInfinityScale_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HeuristicEvaluator(double.PositiveInfinity));
        }

        // P07: A negative infinite scale is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_NegativeInfinityScale_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HeuristicEvaluator(double.NegativeInfinity));
        }

        // P07: A null board is rejected with ArgumentNullException.
        [TestMethod]
        public void Evaluate_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => evaluator.Evaluate(null, PlayerColor.Black));
        }

        // P07: An unknown side to move is rejected with ArgumentException.
        [TestMethod]
        public void Evaluate_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => evaluator.Evaluate(board, (PlayerColor)0));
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
