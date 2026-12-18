using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Controllers;
using Reversi.Core;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class TrainerControllerUnitTest
    {
        private static readonly TrainerAction[] AllActions =
        {
            TrainerAction.StartTraining, TrainerAction.Pause, TrainerAction.Resume, TrainerAction.Stop,
            TrainerAction.StartMatch, TrainerAction.Save, TrainerAction.Load, TrainerAction.Replay,
        };

        [TestInitialize]
        public void Initialize()
        {
            ModelRegistry.Instance.Reset();
        }

        // K01: Idle allows StartTraining, StartMatch, Save, Load and Replay.
        [TestMethod]
        public void IsAvailable_Idle_MatchesTable()
        {
            // Arrange
            bool[] expected = { true, false, false, false, true, true, true, true };

            // Act
            bool[] actual = Availability(TrainerMode.Idle);

            // Assert
            CollectionAssert.AreEqual(expected, actual);
        }

        // K01: Training allows Pause, Stop and Replay.
        [TestMethod]
        public void IsAvailable_Training_MatchesTable()
        {
            // Arrange
            bool[] expected = { false, true, false, true, false, false, false, true };

            // Act
            bool[] actual = Availability(TrainerMode.Training);

            // Assert
            CollectionAssert.AreEqual(expected, actual);
        }

        // K01: Paused allows Resume, Stop, Save and Replay.
        [TestMethod]
        public void IsAvailable_Paused_MatchesTable()
        {
            // Arrange
            bool[] expected = { false, false, true, true, false, true, false, true };

            // Act
            bool[] actual = Availability(TrainerMode.Paused);

            // Assert
            CollectionAssert.AreEqual(expected, actual);
        }

        // K01: Match allows Stop and Replay.
        [TestMethod]
        public void IsAvailable_Match_MatchesTable()
        {
            // Arrange
            bool[] expected = { false, false, false, true, false, false, false, true };

            // Act
            bool[] actual = Availability(TrainerMode.Match);

            // Assert
            CollectionAssert.AreEqual(expected, actual);
        }

        // K01: An unknown mode is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IsAvailable_UnknownMode_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TrainerController.IsAvailable((TrainerMode)99, TrainerAction.Replay));
        }

        // K01: An unknown action is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void IsAvailable_UnknownAction_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => TrainerController.IsAvailable(TrainerMode.Idle, (TrainerAction)99));
        }

        // K02: A new controller is Idle with no games and does not call the view.
        [TestMethod]
        public void Constructor_NewController_IdleWithoutViewCalls()
        {
            // Arrange
            var view = new RecordingView();

            // Act
            var controller = new TrainerController(view, new ReplayController(new SilentBoardView()));

            // Assert
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(0, controller.GamesPlayed);
            Assert.AreEqual(0, view.Calls.Count);
        }

        // K02: Opponents holds "Random", "Greedy", "AlphaBeta", "Learned" in a new array on every call.
        [TestMethod]
        public void Opponents_TwoReads_ReturnsNewArrayOfFourNames()
        {
            // Arrange
            var controller = new TrainerController(new RecordingView(), new ReplayController(new SilentBoardView()));
            string[] first = controller.Opponents;

            // Act
            first[0] = "Changed";
            string[] second = controller.Opponents;

            // Assert
            Assert.AreNotSame(first, second);
            CollectionAssert.AreEqual(new[] { "Random", "Greedy", "AlphaBeta", "Learned" }, second);
        }

        // K02: A null view is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new TrainerController(null, new ReplayController(new SilentBoardView())));
        }

        // K02: A null replay controller is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullReplay_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new TrainerController(new RecordingView(), null));
        }

        // K02: A null generator factory is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullTrainingRandom_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => new TrainerController(new RecordingView(), new ReplayController(new SilentBoardView()), null));
        }

        // K02: The three-argument constructor with null view is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullViewWithTrainingRandom_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => new TrainerController(null, new ReplayController(new SilentBoardView()), seed => new Random(seed)));
        }

        // K02: Pause, Resume and Stop are not available in Idle: they do nothing and do not call the view;
        // Resume returns a completed task.
        [TestMethod]
        public void PauseResumeStop_Idle_DoNothing()
        {
            // Arrange
            var view = new RecordingView();
            var controller = new TrainerController(view, new ReplayController(new SilentBoardView()));

            // Act
            controller.Pause();
            Task resume = controller.Resume();
            controller.Stop();

            // Assert
            Assert.IsTrue(resume.IsCompleted);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(0, view.Calls.Count);
        }

        // K03: games 0 is rejected: one ShowError with ArgumentOutOfRangeException, Idle, no ShowMode, registry unchanged.
        [TestMethod]
        public void StartTraining_GamesZero_ShowsErrorAndStaysIdle()
        {
            // Arrange

            // Act & Assert
            AssertStartTrainingRejected(0, 0.1, 0.1);
        }

        // K03: epsilon 1.5 is rejected: one ShowError with ArgumentOutOfRangeException, Idle, no ShowMode, registry unchanged.
        [TestMethod]
        public void StartTraining_EpsilonAboveOne_ShowsErrorAndStaysIdle()
        {
            // Arrange

            // Act & Assert
            AssertStartTrainingRejected(4, 0.1, 1.5);
        }

        // K03: alpha NaN is rejected: one ShowError with ArgumentOutOfRangeException, Idle, no ShowMode, registry unchanged.
        [TestMethod]
        public void StartTraining_AlphaNaN_ShowsErrorAndStaysIdle()
        {
            // Arrange

            // Act & Assert
            AssertStartTrainingRejected(4, double.NaN, 0.1);
        }

        private static bool[] Availability(TrainerMode mode)
        {
            var result = new bool[AllActions.Length];
            for (int index = 0; index < AllActions.Length; index++)
            {
                result[index] = TrainerController.IsAvailable(mode, AllActions[index]);
            }

            return result;
        }

        // Starts training with the given games, alpha start and epsilon start and asserts the rejection.
        private static void AssertStartTrainingRejected(int games, double alphaStart, double epsilonStart)
        {
            var view = new RecordingView();
            var controller = new TrainerController(view, new ReplayController(new SilentBoardView()));

            Task task = controller.StartTraining(games, alphaStart, 0.05, epsilonStart, 0.0, 1, 1, 100.0, 3);

            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(1, view.Calls.Count);
            StringAssert.StartsWith(view.Calls[0], "ShowError(ArgumentOutOfRangeException: ");
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(ExperimentConfig.Default.ToString(), ModelRegistry.Instance.Config.ToString());
            Assert.AreEqual(ModelRegistry.UntrainedConfig, ModelRegistry.Instance.ModelConfig);
            Assert.AreEqual(0, ModelRegistry.Instance.GetWeights().NonZeroCount);
        }

        // Fake trainer view: records every call as text in order.
        private sealed class RecordingView : ITrainerView
        {
            public List<string> Calls { get; } = new List<string>();

            public void ShowMode(TrainerMode mode)
            {
                Calls.Add("ShowMode(" + mode + ")");
            }

            public void ShowProgress(int gamesPlayed, int totalGames)
            {
                Calls.Add(string.Format(CultureInfo.InvariantCulture, "ShowProgress({0}, {1})", gamesPlayed, totalGames));
            }

            public void ShowLearningCurve(int[] games, double[] randomScores, double[] greedyScores)
            {
                Calls.Add("ShowLearningCurve");
            }

            public void ShowMatchProgress(int gamesPlayed, int totalGames)
            {
                Calls.Add(string.Format(CultureInfo.InvariantCulture, "ShowMatchProgress({0}, {1})", gamesPlayed, totalGames));
            }

            public void ShowMatchResult(int wins, int draws, int losses, double score)
            {
                Calls.Add("ShowMatchResult");
            }

            public void ShowError(string message)
            {
                Calls.Add("ShowError(" + message + ")");
            }
        }

        // Fake board view that ignores every position.
        private sealed class SilentBoardView : IBoardView
        {
            public void ShowPosition(Board board, PlayerColor sideToMove, int moveNumber, int positionCount,
                double evaluation, bool canStepBack, bool canStepForward)
            {
            }
        }
    }
}
