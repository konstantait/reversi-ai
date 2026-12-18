using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class ReplayControllerIntegrationTest
    {
        // Random against Random with the opening generator 35, the generator 36 of first and 37 of second:
        // the game passes at transitions 54 and 60 (62 transitions in all).
        private const int PassSeed = 35;

        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        [TestInitialize]
        public void Initialize()
        {
            ModelRegistry.Instance.Reset();
        }

        // S01: A null view is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new ReplayController(null));
        }

        // S01: Before Load there is one position, both steps are unavailable, and no method calls the view.
        [TestMethod]
        public void Constructor_BeforeLoad_HasOnePositionAndNoSteps()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);

            // Act
            replay.StepForward();
            replay.StepBack();
            replay.ToEnd();
            replay.ToStart();

            // Assert
            Assert.AreEqual(1, replay.PositionCount);
            Assert.IsFalse(replay.CanStepBack);
            Assert.IsFalse(replay.CanStepForward);
            Assert.AreEqual(0, view.Positions.Count);
        }

        // S01: Load(null) is rejected with ArgumentNullException without a view call.
        [TestMethod]
        public void Load_Null_ThrowsArgumentNullException()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);

            // Act
            Assert.ThrowsException<ArgumentNullException>(() => replay.Load(null));

            // Assert
            Assert.AreEqual(0, view.Positions.Count);
            Assert.AreEqual(1, replay.PositionCount);
        }

        // S01: After a successful Load and 3 steps, Load of a game with an invalid move (d3 twice) throws ArgumentException
        // from Game; the replay keeps its state and does not call the view.
        [TestMethod]
        public void Load_InvalidMoveAfterLoad_KeepsStateWithoutViewCall()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();
            replay.Load(game);
            replay.StepForward();
            replay.StepForward();
            replay.StepForward();
            int calls = view.Positions.Count;

            // Act
            Assert.ThrowsException<ArgumentException>(() => replay.Load(new Move?[] { Move.Parse("d3"), Move.Parse("d3") }));

            // Assert
            AssertStateKept(view, replay, game, calls);
        }

        // S01: After a successful Load and 3 steps, Load of a game that passes while moves exist throws
        // InvalidOperationException from Game; the replay keeps its state and does not call the view.
        [TestMethod]
        public void Load_PassWithMovesAfterLoad_KeepsStateWithoutViewCall()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();
            replay.Load(game);
            replay.StepForward();
            replay.StepForward();
            replay.StepForward();
            int calls = view.Positions.Count;

            // Act
            Assert.ThrowsException<InvalidOperationException>(() => replay.Load(new Move?[] { Move.Parse("d3"), null }));

            // Assert
            AssertStateKept(view, replay, game, calls);
        }

        // S02: Load shows the initial position; stepping forward to the end shows every position of the game with
        // passes equal to the reference by Rules (board, side, number, flags); a step at the end does nothing.
        [TestMethod]
        public void StepForward_ToEnd_ShowsReferencePositions()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();
            List<ShownPosition> expected = ReferencePositions(game);

            // Act
            replay.Load(game);
            for (int step = 0; step < game.Length; step++)
            {
                replay.StepForward();
            }

            replay.StepForward();

            // Assert
            Assert.AreEqual(game.Length + 1, replay.PositionCount);
            Assert.AreEqual(expected.Count, view.Positions.Count);
            for (int index = 0; index < expected.Count; index++)
            {
                AssertPosition(expected[index], view.Positions[index], index);
            }

            Assert.IsTrue(replay.CanStepBack);
            Assert.IsFalse(replay.CanStepForward);
        }

        // S02: From the end, stepping back to the start shows the same positions in reverse order;
        // a step back at the start does nothing.
        [TestMethod]
        public void StepBack_ToStart_ShowsPositionsInReverse()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();
            List<ShownPosition> expected = ReferencePositions(game);
            replay.Load(game);
            for (int step = 0; step < game.Length; step++)
            {
                replay.StepForward();
            }

            int calls = view.Positions.Count;

            // Act
            for (int step = 0; step < game.Length; step++)
            {
                replay.StepBack();
            }

            replay.StepBack();

            // Assert
            Assert.AreEqual(calls + game.Length, view.Positions.Count);
            for (int step = 0; step < game.Length; step++)
            {
                int index = game.Length - 1 - step;
                AssertPosition(expected[index], view.Positions[calls + step], index);
            }

            Assert.IsFalse(replay.CanStepBack);
            Assert.IsTrue(replay.CanStepForward);
        }

        // S02: ToEnd shows the last position with one view call, ToStart the initial one;
        // each of them at its own boundary does nothing.
        [TestMethod]
        public void ToEndAndToStart_Boundaries_ShowOnePositionEach()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();
            List<ShownPosition> expected = ReferencePositions(game);
            replay.Load(game);

            // Act
            replay.ToStart();
            replay.ToEnd();
            replay.ToEnd();
            replay.StepForward();
            replay.ToStart();
            replay.ToStart();
            replay.StepBack();

            // Assert
            Assert.AreEqual(3, view.Positions.Count);
            AssertPosition(expected[0], view.Positions[0], 0);
            AssertPosition(expected[game.Length], view.Positions[1], game.Length);
            AssertPosition(expected[0], view.Positions[2], 0);
        }

        // S02: Load of an empty game shows the initial position only; no step is available.
        [TestMethod]
        public void Load_EmptyGame_ShowsInitialPositionOnly()
        {
            // Arrange
            var view = new FakeBoardView();
            var replay = new ReplayController(view);

            // Act
            replay.Load(new Move?[0]);
            replay.StepForward();
            replay.StepBack();
            replay.ToEnd();
            replay.ToStart();

            // Assert
            Assert.AreEqual(1, replay.PositionCount);
            Assert.IsFalse(replay.CanStepBack);
            Assert.IsFalse(replay.CanStepForward);
            Assert.AreEqual(1, view.Positions.Count);
            AssertPosition(ReferencePositions(new Move?[0])[0], view.Positions[0], 0);
            Assert.AreEqual(InitialText, view.Positions[0].Board);
        }

        // S03: The evaluation of every position equals LinearEvaluator on the registry weights at the time of Load.
        [TestMethod]
        public void Load_Evaluation_EqualsLinearEvaluatorOfRegistry()
        {
            // Arrange
            ISparseVector weights = CreateWeights();
            ModelRegistry.Instance.SetModel(weights, "games=5");
            var evaluator = new LinearEvaluator(weights);
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            Move?[] game = PassGame();

            // Act
            replay.Load(game);
            for (int step = 0; step < game.Length; step++)
            {
                replay.StepForward();
            }

            // Assert
            Assert.AreEqual(game.Length + 1, view.Positions.Count);
            foreach (ShownPosition shown in view.Positions)
            {
                Assert.AreEqual(evaluator.Evaluate(CreateBoard(shown.Board), shown.SideToMove), shown.Evaluation);
            }
        }

        // S03: SetModel after Load does not change the evaluation of the loaded game.
        [TestMethod]
        public void SetModel_AfterLoad_KeepsEvaluation()
        {
            // Arrange
            ISparseVector weights = CreateWeights();
            ModelRegistry.Instance.SetModel(weights, "games=5");
            var evaluator = new LinearEvaluator(weights);
            var view = new FakeBoardView();
            var replay = new ReplayController(view);
            replay.Load(PassGame());
            var other = new SparseVector(389);
            other.Set(388, -2.0);

            // Act
            ModelRegistry.Instance.SetModel(other, "games=6");
            replay.StepForward();

            // Assert
            ShownPosition shown = view.Positions[1];
            Assert.AreEqual(evaluator.Evaluate(CreateBoard(shown.Board), shown.SideToMove), shown.Evaluation);
        }

        // S03: Weights 1e308 on 384 and 385 overflow the evaluation of the initial position with black to move
        // (1e308 + 1e308): the view gets NaN.
        [TestMethod]
        public void Load_OverflowingWeights_ShowsNaN()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(384, 1e308);
            weights.Set(385, 1e308);
            ModelRegistry.Instance.SetModel(weights, "games=5");
            var view = new FakeBoardView();
            var replay = new ReplayController(view);

            // Act
            replay.Load(PassGame());

            // Assert
            Assert.AreEqual(1, view.Positions.Count);
            Assert.IsTrue(double.IsNaN(view.Positions[0].Evaluation));
        }

        // The game with passes: one game of Random against Random by PassSeed; it must contain a pass.
        private static Move?[] PassGame()
        {
            var firstRandom = new Random(PassSeed + 1);
            var secondRandom = new Random(PassSeed + 2);
            Move?[] game = new MatchRunner(
                color => new RandomPlayer(color, firstRandom),
                color => new RandomPlayer(color, secondRandom),
                new Random(PassSeed)).Run(1, CancellationToken.None).LastGame;
            Assert.IsNull(game[54]);
            Assert.IsNull(game[60]);
            return game;
        }

        // Reference positions by Rules: position i after i transitions, number i + 1, a pass gives the turn to the opponent.
        private static List<ShownPosition> ReferencePositions(Move?[] game)
        {
            var positions = new List<ShownPosition>();
            Board board = Board.CreateInitial();
            PlayerColor side = PlayerColor.Black;
            for (int index = 0; index <= game.Length; index++)
            {
                positions.Add(new ShownPosition
                {
                    Board = board.ToString(),
                    SideToMove = side,
                    MoveNumber = index + 1,
                    PositionCount = game.Length + 1,
                    CanStepBack = index > 0,
                    CanStepForward = index < game.Length,
                });
                if (index < game.Length)
                {
                    if (game[index].HasValue)
                    {
                        board = Rules.Apply(board, side, game[index].Value);
                    }

                    side = Rules.Opponent(side);
                }
            }

            return positions;
        }

        private static void AssertPosition(ShownPosition expected, ShownPosition actual, int index)
        {
            string message = "Position " + index;
            Assert.AreEqual(expected.Board, actual.Board, message);
            Assert.AreEqual(expected.SideToMove, actual.SideToMove, message);
            Assert.AreEqual(expected.MoveNumber, actual.MoveNumber, message);
            Assert.AreEqual(expected.PositionCount, actual.PositionCount, message);
            Assert.AreEqual(expected.CanStepBack, actual.CanStepBack, message);
            Assert.AreEqual(expected.CanStepForward, actual.CanStepForward, message);
        }

        // Asserts that the replay still shows position 3 of the game: same count, flags, no new view call,
        // and the next step shows position 4.
        private static void AssertStateKept(FakeBoardView view, ReplayController replay, Move?[] game, int calls)
        {
            Assert.AreEqual(calls, view.Positions.Count);
            Assert.AreEqual(game.Length + 1, replay.PositionCount);
            Assert.IsTrue(replay.CanStepBack);
            Assert.IsTrue(replay.CanStepForward);
            replay.StepForward();
            AssertPosition(ReferencePositions(game)[4], view.Positions[calls], 4);
        }

        // Weights 384 = 0.1, 385 = -0.2, 386 = 0.7, 387 = 0.8, 388 = 1.5.
        private static ISparseVector CreateWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(384, 0.1);
            weights.Set(385, -0.2);
            weights.Set(386, 0.7);
            weights.Set(387, 0.8);
            weights.Set(388, 1.5);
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

        // Position shown by the board view.
        private sealed class ShownPosition
        {
            public string Board { get; set; }

            public PlayerColor SideToMove { get; set; }

            public int MoveNumber { get; set; }

            public int PositionCount { get; set; }

            public double Evaluation { get; set; }

            public bool CanStepBack { get; set; }

            public bool CanStepForward { get; set; }
        }

        // Fake board view: records every shown position.
        private sealed class FakeBoardView : IBoardView
        {
            public List<ShownPosition> Positions { get; } = new List<ShownPosition>();

            public void ShowPosition(Board board, PlayerColor sideToMove, int moveNumber, int positionCount,
                double evaluation, bool canStepBack, bool canStepForward)
            {
                Positions.Add(new ShownPosition
                {
                    Board = board.ToString(),
                    SideToMove = sideToMove,
                    MoveNumber = moveNumber,
                    PositionCount = positionCount,
                    Evaluation = evaluation,
                    CanStepBack = canStepBack,
                    CanStepForward = canStepForward,
                });
            }
        }
    }
}
