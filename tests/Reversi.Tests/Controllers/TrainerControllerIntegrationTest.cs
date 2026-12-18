using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class TrainerControllerIntegrationTest
    {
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

        // K04: Short training (6 games, N = 3, control 2): Idle, GamesPlayed 6, the registry holds the finite weights
        // of the reference trainer after 6 games and ModelConfig = config.ToString(); no error.
        [TestMethod]
        public void StartTraining_ShortRun_PublishesReferenceWeights()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(6, controller.GamesPlayed);
            ISparseVector weights = ModelRegistry.Instance.GetWeights();
            Assert.AreEqual(ReferenceTrainer(config, 6).Weights, weights);
            Assert.IsTrue(weights.NonZeroCount > 0);
            foreach (SparseEntry entry in weights.NonZeroEntries())
            {
                Assert.IsFalse(double.IsNaN(entry.Value) || double.IsInfinity(entry.Value));
            }

            Assert.AreEqual(config.ToString(), ModelRegistry.Instance.ModelConfig);
            Assert.AreEqual(config.ToString(), ModelRegistry.Instance.Config.ToString());
            Assert.AreEqual(0, view.Errors.Count);
        }

        // K04: The view gets ShowMode(Training), ShowProgress (3, 6) and (6, 6), a learning curve after each control point
        // and ShowMode(Idle), in this order.
        [TestMethod]
        public void StartTraining_ShortRun_ShowsProgressAndModesInOrder()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Training)", "ShowProgress(0, 6)", "ShowLearningCurve()", "ShowProgress(3, 6)", "ShowLearningCurve(3)",
                    "ShowProgress(6, 6)", "ShowLearningCurve(3, 6)", "ShowMode(Idle)",
                },
                view.Calls);
        }

        // K04: The learning curve has the games {3, 6}; its scores equal reference matches of MatchRunner:
        // LearnedPlayer of depth 1 on the reference weights after the game against RandomPlayer
        // (player generator seed + 2, openings seed + 1) and against GreedyPlayer (openings seed + 1), 2 games each.
        [TestMethod]
        public void StartTraining_ShortRun_LearningCurveEqualsReferenceMatches()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            double[] third = ReferenceScores(config, ReferenceTrainer(config, 3).Weights);
            double[] sixth = ReferenceScores(config, ReferenceTrainer(config, 6).Weights);

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            CollectionAssert.AreEqual(new[] { 3, 6 }, view.CurveGames);
            CollectionAssert.AreEqual(new[] { third[0], sixth[0] }, view.CurveRandom);
            CollectionAssert.AreEqual(new[] { third[1], sixth[1] }, view.CurveGreedy);
        }

        // K04: SaveWeights after the short training writes a file that WeightsStorage.Load reads back
        // as the reference weights and the config line of the run.
        [TestMethod]
        public void SaveWeights_AfterShortRun_WritesReferenceFile()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            string path = TempPath();
            try
            {
                // Act
                controller.SaveWeights(path);

                // Assert
                string fileConfig;
                ISparseVector weights = WeightsStorage.Load(path, out fileConfig);
                Assert.AreEqual(ReferenceTrainer(config, 6).Weights, weights);
                Assert.AreEqual(config.ToString(), fileConfig);
                Assert.AreEqual(0, view.Errors.Count);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // K05: Pause from ShowProgress after the 2nd game (N = 1, 4 games): the pause takes effect after control point 2;
        // Paused, GamesPlayed 2, the registry holds the reference weights after 2 games.
        [TestMethod]
        public void Pause_FromProgressAfterSecondGame_PausesWithTwoGames()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Pause());

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Paused, controller.Mode);
            Assert.AreEqual(2, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Training)", "ShowProgress(0, 4)", "ShowLearningCurve()", "ShowProgress(1, 4)", "ShowLearningCurve(1)",
                    "ShowProgress(2, 4)", "ShowLearningCurve(1, 2)", "ShowProgress(2, 4)", "ShowMode(Paused)",
                },
                view.Calls);
        }

        // K05: Resume after the pause finishes the run: Idle, the registry holds the reference weights after 4 games
        // without a pause, and the curve has the points 1, 2, 3 and 4.
        [TestMethod]
        public void Resume_AfterPause_FinishesWithUninterruptedWeights()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Pause());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));

            // Act
            Task task = controller.Resume();

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(4, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 4).Weights, ModelRegistry.Instance.GetWeights());
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, view.CurveGames);
            Assert.AreEqual("ShowMode(Training)", view.Calls[9]);
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 1]);
            Assert.AreEqual(0, view.Errors.Count);
        }

        // K06: Stop from ShowProgress after the 2nd game: Idle, GamesPlayed 2, the reference weights after 2 games, no error.
        [TestMethod]
        public void Stop_FromProgressAfterSecondGame_IdleWithTwoGames()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Stop());

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(2, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Training)", "ShowProgress(0, 4)", "ShowLearningCurve()", "ShowProgress(1, 4)", "ShowLearningCurve(1)",
                    "ShowProgress(2, 4)", "ShowProgress(2, 4)", "ShowMode(Idle)",
                },
                view.Calls);
        }

        // K06: Resume after Stop does nothing: a completed task, no view calls, Idle, the weights stay.
        [TestMethod]
        public void Resume_AfterStop_DoesNothing()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Stop());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int calls = view.Calls.Count;

            // Act
            Task task = controller.Resume();

            // Assert
            Assert.IsTrue(task.IsCompleted);
            Assert.AreEqual(calls, view.Calls.Count);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
        }

        // K06: A new StartTraining after Stop starts from zero weights: the result equals the reference run of 4 games.
        [TestMethod]
        public void StartTraining_AfterStop_StartsFromZeroWeights()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Stop());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(4, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 4).Weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual(0, view.Errors.Count);
        }

        // K06: Stop of a paused training drops it at once: ShowMode(Idle), Idle, the weights after 2 games stay,
        // and Resume does nothing afterwards.
        [TestMethod]
        public void Stop_FromPaused_DropsTrainingAndKeepsWeights()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => controller.Pause());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int calls = view.Calls.Count;

            // Act
            controller.Stop();
            Task resume = controller.Resume();

            // Assert
            Assert.IsTrue(resume.IsCompleted);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(calls + 1, view.Calls.Count);
            Assert.AreEqual("ShowMode(Idle)", view.Calls[calls]);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual(0, view.Errors.Count);
        }

        // K07: The training generator throws OverflowException on its 5th call in the 3rd game: Idle, GamesPlayed 2,
        // the reference weights after 2 games, ShowError starts with "OverflowException: ", Paused never appears.
        [TestMethod]
        public void Training_OverflowInThirdGame_IdleWithTwoGamesAndError()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var random = new ActingRandom(config.Seed);
            random.ActAtCall = CountTrainingCalls(config, 2) + 5;
            random.Act = () => { throw new OverflowException("Test generator overflow."); };
            var view = new FakeTrainerView();
            var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(random.ActAtCall, random.Calls);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(2, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual(1, view.Errors.Count);
            StringAssert.StartsWith(view.Errors[0], "OverflowException: ");
            CollectionAssert.DoesNotContain(view.Calls, "ShowMode(Paused)");
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 2]);
        }

        // K08: The training generator calls Stop on its 5th call in the 3rd game (cancellation inside the game):
        // Idle, GamesPlayed 2, the reference weights after 2 games, no error.
        [TestMethod]
        public void Training_StopInsideThirdGame_IdleWithTwoGames()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var random = new ActingRandom(config.Seed);
            var view = new FakeTrainerView();
            var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);
            random.ActAtCall = CountTrainingCalls(config, 2) + 5;
            random.Act = () => controller.Stop();

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(2, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual(0, view.Errors.Count);
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 1]);
        }

        // K09: The view throws InvalidOperationException in ShowProgress after the 2nd game (N = 1): the game is counted,
        // Idle, GamesPlayed 2, the reference weights after 2 games, ShowError starts with "InvalidOperationException: ".
        [TestMethod]
        public void Training_ViewThrowsInProgress_IdleWithCountedGameAndError()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(2, 4)", () => { throw new InvalidOperationException("Test view failure."); });

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(2, controller.GamesPlayed);
            Assert.AreEqual(ReferenceTrainer(config, 2).Weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual(1, view.Errors.Count);
            StringAssert.StartsWith(view.Errors[0], "InvalidOperationException: ");
            CollectionAssert.DoesNotContain(view.Calls, "ShowMode(Paused)");
        }

        // K10: Greedy against Random, depth 1, 4 games, seed 31: Match during the games, ShowMatchProgress 0 to 4,
        // ShowMatchResult equal to the reference MatchRunner (Random generator seed + 2, openings seed), then Idle.
        [TestMethod]
        public void StartMatch_GreedyAgainstRandom_ShowsReferenceResult()
        {
            // Arrange
            var playerRandom = new Random(31 + 2);
            MatchResult expected = new MatchRunner(color => new GreedyPlayer(color), color => new RandomPlayer(color, playerRandom), new Random(31))
                .Run(4, CancellationToken.None);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Controller = controller;

            // Act
            Task task = controller.StartMatch(1, 0, 1, 4, 31);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            AssertMatchCalls(view, expected);
            CollectionAssert.AreEqual(new[] { TrainerMode.Match, TrainerMode.Match, TrainerMode.Match, TrainerMode.Match, TrainerMode.Match }, view.ModesInMatchProgress);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K10: Learned (weights set by SetModel) against AlphaBeta with HeuristicEvaluator(Config.HeuristicScale), depth 1,
        // 4 games, seed 17: ShowMatchResult equals the reference MatchRunner (openings seed), then Idle.
        [TestMethod]
        public void StartMatch_LearnedAgainstAlphaBeta_ShowsReferenceResult()
        {
            // Arrange
            ISparseVector weights = CreateWeights();
            ModelRegistry.Instance.SetModel(weights, "games=5");
            var evaluator = new LinearEvaluator(weights);
            var heuristic = new HeuristicEvaluator(ExperimentConfig.Default.HeuristicScale);
            MatchResult expected = new MatchRunner(
                color => new LearnedPlayer(color, evaluator, 1),
                color => new AlphaBetaPlayer(color, heuristic, 1),
                new Random(17)).Run(4, CancellationToken.None);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Controller = controller;

            // Act
            Task task = controller.StartMatch(3, 2, 1, 4, 17);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            AssertMatchCalls(view, expected);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K10: A first index outside 0 to 3 is rejected: ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        [TestMethod]
        public void StartMatch_WrongFirstIndex_ShowsError()
        {
            // Arrange

            // Act & Assert
            AssertStartMatchRejected(-1, 0, 1, 4);
        }

        // K10: A second index outside 0 to 3 is rejected: ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        [TestMethod]
        public void StartMatch_WrongSecondIndex_ShowsError()
        {
            // Arrange

            // Act & Assert
            AssertStartMatchRejected(0, 4, 1, 4);
        }

        // K10: Depth 0 is rejected: ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        [TestMethod]
        public void StartMatch_DepthZero_ShowsError()
        {
            // Arrange

            // Act & Assert
            AssertStartMatchRejected(0, 1, 0, 4);
        }

        // K10: Depth 7 is rejected: ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        [TestMethod]
        public void StartMatch_DepthSeven_ShowsError()
        {
            // Arrange

            // Act & Assert
            AssertStartMatchRejected(0, 1, 7, 4);
        }

        // K10: Games 0 is rejected: ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        [TestMethod]
        public void StartMatch_GamesZero_ShowsError()
        {
            // Arrange

            // Act & Assert
            AssertStartMatchRejected(0, 1, 1, 0);
        }

        // K10: Stop from ShowMatchProgress after the 2nd game: Idle without a result and without an error.
        [TestMethod]
        public void Stop_FromMatchProgressAfterSecondGame_IdleWithoutResult()
        {
            // Arrange
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowMatchProgress(2, 4)", () => controller.Stop());

            // Act
            Task task = controller.StartMatch(1, 1, 1, 4, 31);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            CollectionAssert.AreEqual(
                new[] { "ShowMode(Match)", "ShowMatchProgress(0, 4)", "ShowMatchProgress(1, 4)", "ShowMatchProgress(2, 4)", "ShowMode(Idle)" },
                view.Calls);
        }

        // K10: An error during the match (the view throws InvalidOperationException in ShowMatchProgress after the 2nd game):
        // Idle, ShowError starts with "InvalidOperationException: ", no result is shown.
        [TestMethod]
        public void StartMatch_ErrorDuringMatch_IdleWithErrorWithoutResult()
        {
            // Arrange
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowMatchProgress(2, 4)", () => { throw new InvalidOperationException("Test view failure."); });

            // Act
            Task task = controller.StartMatch(1, 1, 1, 4, 31);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(1, view.Errors.Count);
            StringAssert.StartsWith(view.Errors[0], "InvalidOperationException: ");
            CollectionAssert.AreEqual(
                new[] { "ShowMode(Match)", "ShowMatchProgress(0, 4)", "ShowMatchProgress(1, 4)", "ShowMatchProgress(2, 4)", "ShowMode(Idle)", "ShowError(" + view.Errors[0] + ")" },
                view.Calls);
        }

        // K11: LoadWeights of a file with NaN: ShowError starts with "InvalidDataException: "; the registry and the mode stay.
        [TestMethod]
        public void LoadWeights_InvalidFile_ShowsErrorAndKeepsModel()
        {
            // Arrange
            ModelRegistry.Instance.SetModel(CreateWeights(), "games=5");
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            string path = TempPath();
            File.WriteAllText(path, "REVERSI-WEIGHTS v1\nschema 1\ndim 389\nconfig games=1\n5 NaN\n");
            try
            {
                // Act
                controller.LoadWeights(path);

                // Assert
                Assert.AreEqual(1, view.Calls.Count);
                StringAssert.StartsWith(view.Errors[0], "InvalidDataException: ");
                Assert.AreEqual(CreateWeights(), ModelRegistry.Instance.GetWeights());
                Assert.AreEqual("games=5", ModelRegistry.Instance.ModelConfig);
                Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // K11: LoadWeights of a valid file makes its weights and config line active without view calls.
        [TestMethod]
        public void LoadWeights_ValidFile_SetsRegistryWeights()
        {
            // Arrange
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            string path = TempPath();
            WeightsStorage.Save(path, CreateWeights(), "games=7 seed=2");
            try
            {
                // Act
                controller.LoadWeights(path);

                // Assert
                Assert.AreEqual(0, view.Calls.Count);
                Assert.AreEqual(CreateWeights(), ModelRegistry.Instance.GetWeights());
                Assert.AreEqual("games=7 seed=2", ModelRegistry.Instance.ModelConfig);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // K11: SaveWeights into a missing folder: ShowError starts with "DirectoryNotFoundException: "; Idle stays.
        [TestMethod]
        public void SaveWeights_MissingFolder_ShowsError()
        {
            // Arrange
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            string path = Path.Combine(folder, "model.weights");

            // Act
            controller.SaveWeights(path);

            // Assert
            Assert.AreEqual(1, view.Calls.Count);
            StringAssert.StartsWith(view.Errors[0], "DirectoryNotFoundException: ");
            Assert.IsFalse(File.Exists(path));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K12: Close from ShowProgress after the 1st game: the view gets no further calls, the task completes, Idle.
        [TestMethod]
        public void Close_FromProgressAfterFirstGame_StopsViewCalls()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(1, 4)", () => controller.Close());

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            CollectionAssert.AreEqual(new[] { "ShowMode(Training)", "ShowProgress(0, 4)", "ShowLearningCurve()", "ShowProgress(1, 4)" }, view.Calls);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K12: After Close every method does nothing: no calls of either view, completed tasks, Idle, no file is written.
        [TestMethod]
        public void Methods_AfterClose_DoNothing()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var boardView = new FakeBoardView();
            var controller = CreateController(view, boardView);
            view.Trigger("ShowProgress(1, 4)", () => controller.Close());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int calls = view.Calls.Count;
            string path = TempPath();

            // Act
            Task training = Start(controller, config);
            controller.Pause();
            Task resume = controller.Resume();
            controller.Stop();
            Task match = controller.StartMatch(1, 1, 1, 2, 3);
            controller.SaveWeights(path);
            controller.LoadWeights(path);
            controller.ShowLastTrainingGame();
            controller.ShowLastMatchGame();
            controller.Close();

            // Assert
            Assert.IsTrue(training.IsCompleted);
            Assert.IsTrue(resume.IsCompleted);
            Assert.IsTrue(match.IsCompleted);
            Assert.AreEqual(calls, view.Calls.Count);
            Assert.AreEqual(0, boardView.Positions.Count);
            Assert.IsFalse(File.Exists(path));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K13: ShowLastTrainingGame after a short training loads the last published game (the 6th):
        // PositionCount = its length + 1, and the view shows the initial position.
        [TestMethod]
        public void ShowLastTrainingGame_AfterShortRun_LoadsLastPublishedGame()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var boardView = new FakeBoardView();
            var replay = new ReplayController(boardView);
            var controller = new TrainerController(new FakeTrainerView(), replay);
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int expectedCount = ReferenceTrainer(config, 6).LastGame.Length + 1;

            // Act
            controller.ShowLastTrainingGame();

            // Assert
            Assert.AreEqual(expectedCount, replay.PositionCount);
            AssertSingleInitialPosition(boardView, expectedCount);
        }

        // K13: ShowLastMatchGame after a Greedy against Greedy match of 2 games loads its last game; both games of the pair
        // are the same moves: the 4 opening transitions of new Random(31) and greedy play to the end.
        [TestMethod]
        public void ShowLastMatchGame_AfterMatch_LoadsLastMatchGame()
        {
            // Arrange
            var boardView = new FakeBoardView();
            var replay = new ReplayController(boardView);
            var controller = new TrainerController(new FakeTrainerView(), replay);
            Assert.IsTrue(controller.StartMatch(1, 1, 1, 2, 31).Wait(TimeSpan.FromSeconds(120)));
            int expectedCount = ReferenceGreedyGameLength(new Random(31)) + 1;

            // Act
            controller.ShowLastMatchGame();

            // Assert
            Assert.AreEqual(expectedCount, replay.PositionCount);
            AssertSingleInitialPosition(boardView, expectedCount);
        }

        // K13: Before the first training game ShowLastTrainingGame loads an empty game: one position, the initial one.
        [TestMethod]
        public void ShowLastTrainingGame_BeforeTraining_ShowsInitialPosition()
        {
            // Arrange
            var boardView = new FakeBoardView();
            var replay = new ReplayController(boardView);
            var controller = new TrainerController(new FakeTrainerView(), replay);

            // Act
            controller.ShowLastTrainingGame();

            // Assert
            Assert.AreEqual(1, replay.PositionCount);
            AssertSingleInitialPosition(boardView, 1);
        }

        // K13: Before the first match ShowLastMatchGame loads an empty game: one position, the initial one.
        [TestMethod]
        public void ShowLastMatchGame_BeforeMatch_ShowsInitialPosition()
        {
            // Arrange
            var boardView = new FakeBoardView();
            var replay = new ReplayController(boardView);
            var controller = new TrainerController(new FakeTrainerView(), replay);

            // Act
            controller.ShowLastMatchGame();

            // Assert
            Assert.AreEqual(1, replay.PositionCount);
            AssertSingleInitialPosition(boardView, 1);
        }

        // K14: A new StartTraining after a finished run with a curve of two points (3 and 6) resets the view at once:
        // right after ShowMode(Training) come ShowProgress(0, 6) and an empty curve (three empty arrays), then the
        // second run repeats the calls of the first.
        [TestMethod]
        public void StartTraining_AfterFinishedRun_ShowsZeroProgressAndEmptyCurve()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            CollectionAssert.AreEqual(new[] { 3, 6 }, view.CurveGames);
            int calls = view.Calls.Count;
            int[] emptyLengths = null;
            view.Trigger("ShowLearningCurve()", () => emptyLengths = new[] { view.CurveGames.Length, view.CurveRandom.Length, view.CurveGreedy.Length });

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Training)", "ShowProgress(0, 6)", "ShowLearningCurve()", "ShowProgress(3, 6)", "ShowLearningCurve(3)",
                    "ShowProgress(6, 6)", "ShowLearningCurve(3, 6)", "ShowMode(Idle)",
                },
                view.Calls.GetRange(calls, view.Calls.Count - calls));
            CollectionAssert.AreEqual(new[] { 0, 0, 0 }, emptyLengths);
            CollectionAssert.AreEqual(new[] { 3, 6 }, view.CurveGames);
            Assert.AreEqual(0, view.Errors.Count);
        }

        // K14: A rejected configuration after a finished run does not reset the view: only ShowError, no ShowProgress(0, N),
        // no empty curve; the mode and the published weights stay.
        [TestMethod]
        public void StartTraining_RejectedAfterFinishedRun_DoesNotResetView()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int calls = view.Calls.Count;

            // Act
            Task task = controller.StartTraining(0, 0.1, 0.05, 0.1, 0.05, 3, 2, 100.0, 5);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(calls + 1, view.Calls.Count);
            StringAssert.StartsWith(view.Calls[calls], "ShowError(ArgumentOutOfRangeException: ");
            CollectionAssert.AreEqual(new[] { 3, 6 }, view.CurveGames);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(ReferenceTrainer(config, 6).Weights, ModelRegistry.Instance.GetWeights());
        }

        // K15: Pause requested from the training generator inside games 3, 10 (the last game before control point 10) and 25,
        // then Resume to the end: each run pauses after the game (and its control point), and finishes Idle with 40 games,
        // the registry weights and the learning curve of the run without a pause.
        [TestMethod]
        public void Resume_AfterPauseInsideGame_EqualsRunWithoutPause()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(40, 10, 2, 11);
            FakeTrainerView reference = RunWithoutPause(config);

            foreach (int game in new[] { 3, 10, 25 })
            {
                ModelRegistry.Instance.Reset();
                var random = new ActingRandom(config.Seed);
                var view = new FakeTrainerView();
                var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);
                random.ActAtCall = CountTrainingCalls(config, game - 1) + 5;
                random.Act = () => controller.Pause();

                // Act
                Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
                Assert.AreEqual(TrainerMode.Paused, controller.Mode, "Pause in game " + game);
                Assert.AreEqual(game, controller.GamesPlayed, "Pause in game " + game);
                Assert.IsTrue(controller.Resume().Wait(TimeSpan.FromSeconds(120)));

                // Assert
                AssertRunWithoutPause(config, reference, controller, view, "Pause in game " + game);
            }
        }

        // K15: Pause after a delay of 0, 10, 50, 200 and 600 ms from the start (any moment: inside a game, in a control match
        // or after the end), then Resume when paused: the result never depends on the moment of the pause.
        [TestMethod]
        public void Resume_AfterPauseAtAnyMoment_EqualsRunWithoutPause()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(40, 10, 2, 11);
            FakeTrainerView reference = RunWithoutPause(config);

            foreach (int delay in new[] { 0, 10, 50, 200, 600 })
            {
                ModelRegistry.Instance.Reset();
                var view = new FakeTrainerView();
                var controller = CreateController(view, new FakeBoardView());

                // Act
                Task task = Start(controller, config);
                Thread.Sleep(delay);
                controller.Pause();
                Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
                if (controller.Mode == TrainerMode.Paused)
                {
                    Assert.IsTrue(controller.Resume().Wait(TimeSpan.FromSeconds(120)));
                }

                // Assert
                AssertRunWithoutPause(config, reference, controller, view, "Pause after " + delay + " ms");
            }
        }

        // K16: Stop and at once Pause from ShowProgress after the 1st game (N = 1, 4 games): Idle, the last view call is
        // ShowMode(Idle), ShowMode(Paused) never appears; Resume does nothing.
        [TestMethod]
        public void Pause_AfterStop_EndsIdle()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            view.Trigger("ShowProgress(1, 4)", () =>
            {
                controller.Stop();
                controller.Pause();
            });

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 1]);
            CollectionAssert.DoesNotContain(view.Calls, "ShowMode(Paused)");
            Assert.IsTrue(controller.Resume().IsCompleted);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K16: Stop and at once Pause from the training generator on its 5th call in the 2nd game (inside a game):
        // Idle with 1 game, the last view call is ShowMode(Idle), ShowMode(Paused) never appears.
        [TestMethod]
        public void Pause_AfterStopInsideGame_EndsIdle()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            var random = new ActingRandom(config.Seed);
            var view = new FakeTrainerView();
            var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);
            random.ActAtCall = CountTrainingCalls(config, 1) + 5;
            random.Act = () =>
            {
                controller.Stop();
                controller.Pause();
            };

            // Act
            Task task = Start(controller, config);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
            Assert.AreEqual(1, controller.GamesPlayed);
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 1]);
            CollectionAssert.DoesNotContain(view.Calls, "ShowMode(Paused)");
        }

        // K17: A match of 300 games (Greedy against Greedy, depth 1, seed 31): right after ShowMode(Match) comes
        // ShowMatchProgress(0, 300); during the match ShowMatchProgress is called 100 times, every 3 games, the last one
        // (300, 300); then ShowMatchResult and ShowMode(Idle).
        [TestMethod]
        public void StartMatch_ThreeHundredGames_ShowsProgressEveryThreeGames()
        {
            // Arrange
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());

            // Act
            Task task = controller.StartMatch(1, 1, 1, 300, 31);

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual("ShowMode(Match)", view.Calls[0]);
            Assert.AreEqual("ShowMatchProgress(0, 300)", view.Calls[1]);
            var expected = new List<string>();
            for (int games = 3; games <= 300; games += 3)
            {
                expected.Add(string.Format(CultureInfo.InvariantCulture, "ShowMatchProgress({0}, 300)", games));
            }

            Assert.AreEqual(100, expected.Count);
            CollectionAssert.AreEqual(expected, view.Calls.GetRange(2, view.Calls.Count - 4));
            StringAssert.StartsWith(view.Calls[view.Calls.Count - 2], "ShowMatchResult(");
            Assert.AreEqual("ShowMode(Idle)", view.Calls[view.Calls.Count - 1]);
        }

        // K18: A controller created under a SynchronizationContext that queues every Post: the short training
        // (6 games, N = 3, control 2) ends without any view call; running the queue then calls the view in the order
        // of the run without a context.
        [TestMethod]
        public void StartTraining_WithQueuedContext_CallsViewOnlyThroughContext()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var context = new QueuedContext();
            TrainerController controller = CreateUnderContext(context, view);

            // Act
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            int callsBeforeQueue = view.Calls.Count;
            int posted = context.Count;
            context.RunAll();

            // Assert
            Assert.AreEqual(0, callsBeforeQueue);
            Assert.AreEqual(8, posted);
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Training)", "ShowProgress(0, 6)", "ShowLearningCurve()", "ShowProgress(3, 6)", "ShowLearningCurve(3)",
                    "ShowProgress(6, 6)", "ShowLearningCurve(3, 6)", "ShowMode(Idle)",
                },
                view.Calls);
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        // K18: Close before the queue of the context runs: the posted calls do not reach the view.
        [TestMethod]
        public void Close_BeforeQueuedCallsRun_ViewGetsNoCalls()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(6, 3, 2, 5);
            var view = new FakeTrainerView();
            var context = new QueuedContext();
            TrainerController controller = CreateUnderContext(context, view);
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));

            // Act
            controller.Close();
            int posted = context.Count;
            context.RunAll();

            // Assert
            Assert.IsTrue(posted > 0);
            Assert.AreEqual(0, view.Calls.Count);
        }

        // Runs the configuration without a pause and returns its view with the final learning curve.
        private static FakeTrainerView RunWithoutPause(ExperimentConfig config)
        {
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());
            Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(config.Games / config.ControlInterval, view.CurveGames.Length);
            return view;
        }

        // Asserts Idle, all games, the registry weights of the reference trainer and the learning curve of the reference run.
        private static void AssertRunWithoutPause(ExperimentConfig config, FakeTrainerView reference, TrainerController controller,
            FakeTrainerView view, string message)
        {
            Assert.AreEqual(TrainerMode.Idle, controller.Mode, message);
            Assert.AreEqual(config.Games, controller.GamesPlayed, message);
            Assert.AreEqual(ReferenceTrainer(config, config.Games).Weights, ModelRegistry.Instance.GetWeights(), message);
            CollectionAssert.AreEqual(reference.CurveGames, view.CurveGames, message);
            CollectionAssert.AreEqual(reference.CurveRandom, view.CurveRandom, message);
            CollectionAssert.AreEqual(reference.CurveGreedy, view.CurveGreedy, message);
            Assert.AreEqual(0, view.Errors.Count, message);
        }

        // Creates a controller while the context is current, then restores the previous context.
        private static TrainerController CreateUnderContext(SynchronizationContext context, FakeTrainerView view)
        {
            SynchronizationContext previous = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                return CreateController(view, new FakeBoardView());
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }
        }

        // K19: The weights file saved before the training keeps its bytes after an OverflowException of the training
        // generator on its 5th call in the 3rd game (N = 1, 4 games).
        [TestMethod]
        public void Training_OverflowInsideGame_KeepsSavedWeightsFile()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            ModelRegistry.Instance.SetModel(CreateWeights(), config.ToString());
            var random = new ActingRandom(config.Seed);
            random.ActAtCall = CountTrainingCalls(config, 2) + 5;
            random.Act = () => { throw new OverflowException("Test generator overflow."); };
            var view = new FakeTrainerView();
            var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);
            string path = TempPath();
            try
            {
                controller.SaveWeights(path);
                byte[] before = File.ReadAllBytes(path);

                // Act
                Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));

                // Assert
                Assert.AreEqual(2, controller.GamesPlayed);
                Assert.AreEqual(1, view.Errors.Count);
                StringAssert.StartsWith(view.Errors[0], "OverflowException: ");
                CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        // K19: The weights file saved before the training keeps its bytes after Stop from the training generator on its
        // 5th call in the 3rd game (N = 1, 4 games).
        [TestMethod]
        public void Training_StopInsideGame_KeepsSavedWeightsFile()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(4, 1, 1, 8);
            ModelRegistry.Instance.SetModel(CreateWeights(), config.ToString());
            var random = new ActingRandom(config.Seed);
            var view = new FakeTrainerView();
            var controller = new TrainerController(view, new ReplayController(new FakeBoardView()), seed => random);
            random.ActAtCall = CountTrainingCalls(config, 2) + 5;
            random.Act = () => controller.Stop();
            string path = TempPath();
            try
            {
                controller.SaveWeights(path);
                byte[] before = File.ReadAllBytes(path);

                // Act
                Assert.IsTrue(Start(controller, config).Wait(TimeSpan.FromSeconds(120)));

                // Assert
                Assert.AreEqual(TrainerMode.Idle, controller.Mode);
                Assert.AreEqual(2, controller.GamesPlayed);
                Assert.AreEqual(0, view.Errors.Count);
                CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        // K20: Training of 200 games, N = 200, control 1: while it runs, GamesPlayed is read before and after
        // ModelRegistry.GetWeights. At least one read is consistent (the same k before and after, 0 < k < 200), and every
        // consistent read holds the weights of the reference trainer after k or k + 1 games.
        [TestMethod]
        public void Training_EveryGame_PublishesWeights()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(200, 200, 1, 13);
            List<ISparseVector> reference = ReferenceWeightsByGame(config);
            var controller = CreateController(new FakeTrainerView(), new FakeBoardView());
            int consistent = 0;
            var wrong = new List<int>();

            // Act
            Task task = Start(controller, config);
            while (!task.IsCompleted)
            {
                int before = controller.GamesPlayed;
                ISparseVector weights = ModelRegistry.Instance.GetWeights();
                int after = controller.GamesPlayed;
                if (before != after || before <= 0 || before >= config.Games)
                {
                    continue;
                }

                consistent++;
                if (!weights.Equals(reference[before]) && !weights.Equals(reference[before + 1]) && wrong.Count < 10)
                {
                    wrong.Add(before);
                }
            }

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(config.Games, controller.GamesPlayed);
            Assert.IsTrue(consistent > 0, "No consistent read during the training");
            Assert.AreEqual(0, wrong.Count, "Other weights after games " + string.Join(", ", wrong));
        }

        // K21: In the same run (200 games, N = 200), ShowLastTrainingGame while 0 < GamesPlayed < 200 shows a game that is
        // not empty: positionCount > 1.
        [TestMethod]
        public void ShowLastTrainingGame_DuringTraining_ShowsCompletedGame()
        {
            // Arrange
            ExperimentConfig config = CreateConfig(200, 200, 1, 13);
            var boardView = new FakeBoardView();
            var controller = CreateController(new FakeTrainerView(), boardView);
            int shown = -1;

            // Act
            Task task = Start(controller, config);
            while (!task.IsCompleted && shown < 0)
            {
                if (controller.GamesPlayed <= 0)
                {
                    continue;
                }

                controller.ShowLastTrainingGame();
                if (controller.GamesPlayed < config.Games)
                {
                    shown = boardView.Positions.Count - 1;
                }
            }

            // Assert
            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.IsTrue(shown >= 0, "ShowLastTrainingGame was not called during the training");
            Assert.IsTrue(boardView.Positions[shown].PositionCount > 1, "Position count " + boardView.Positions[shown].PositionCount);
        }

        // Weights of the reference trainer after 0, 1, ..., Games games.
        private static List<ISparseVector> ReferenceWeightsByGame(ExperimentConfig config)
        {
            var trainer = new TdTrainer(config, new Random(config.Seed));
            var weights = new List<ISparseVector> { trainer.Weights };
            while (trainer.GamesPlayed < config.Games)
            {
                trainer.TrainGame(CancellationToken.None);
                weights.Add(trainer.Weights);
            }

            return weights;
        }

        // Config with alpha 0.1 to 0.05, epsilon 0.1 to 0.05, scale 100. Epsilon ends above 0: with the end 0 and 4 games
        // EpsilonAt(4) rounds to -1.4e-17, and the last game is rejected by PlayGame.
        private static ExperimentConfig CreateConfig(int games, int controlInterval, int controlGames, int seed)
        {
            return new ExperimentConfig(games, 0.1, 0.05, 0.1, 0.05, controlInterval, controlGames, 100.0, seed);
        }

        private static TrainerController CreateController(FakeTrainerView view, FakeBoardView boardView)
        {
            return new TrainerController(view, new ReplayController(boardView));
        }

        private static Task Start(TrainerController controller, ExperimentConfig config)
        {
            return controller.StartTraining(config.Games, config.AlphaStart, config.AlphaEnd, config.EpsilonStart,
                config.EpsilonEnd, config.ControlInterval, config.ControlGames, config.HeuristicScale, config.Seed);
        }

        // Reference trainer: the same config, new Random(Seed), the given number of games.
        private static TdTrainer ReferenceTrainer(ExperimentConfig config, int games)
        {
            var trainer = new TdTrainer(config, new Random(config.Seed));
            for (int game = 0; game < games; game++)
            {
                trainer.TrainGame(CancellationToken.None);
            }

            return trainer;
        }

        // Number of generator calls of the reference trainer in the given number of games.
        private static int CountTrainingCalls(ExperimentConfig config, int games)
        {
            var random = new ActingRandom(config.Seed);
            var trainer = new TdTrainer(config, random);
            for (int game = 0; game < games; game++)
            {
                trainer.TrainGame(CancellationToken.None);
            }

            return random.Calls;
        }

        // Reference control point: scores of LearnedPlayer of depth 1 against Random and Greedy.
        private static double[] ReferenceScores(ExperimentConfig config, ISparseVector weights)
        {
            var evaluator = new LinearEvaluator(weights);
            var playerRandom = new Random(unchecked(config.Seed + 2));
            double random = new MatchRunner(
                color => new LearnedPlayer(color, evaluator, 1),
                color => new RandomPlayer(color, playerRandom),
                new Random(unchecked(config.Seed + 1))).Run(config.ControlGames, CancellationToken.None).Score;
            double greedy = new MatchRunner(
                color => new LearnedPlayer(color, evaluator, 1),
                color => new GreedyPlayer(color),
                new Random(unchecked(config.Seed + 1))).Run(config.ControlGames, CancellationToken.None).Score;
            return new[] { random, greedy };
        }

        // Length of a Greedy against Greedy game: 4 opening transitions from the generator, then greedy play to the end.
        private static int ReferenceGreedyGameLength(Random openings)
        {
            Board board = Board.CreateInitial();
            PlayerColor side = PlayerColor.Black;
            int length = 0;
            while (!Rules.IsGameOver(board))
            {
                Move[] moves = Rules.GetValidMoves(board, side);
                if (moves.Length > 0)
                {
                    Move move = length < 4 ? moves[openings.Next(moves.Length)] : new GreedyPlayer(side).ChooseMove(board, CancellationToken.None);
                    board = Rules.Apply(board, side, move);
                }

                side = Rules.Opponent(side);
                length++;
            }

            return length;
        }

        // Weights 384 = 0.1, 387 = 0.8, 388 = 1.5.
        private static ISparseVector CreateWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(384, 0.1);
            weights.Set(387, 0.8);
            weights.Set(388, 1.5);
            return weights;
        }

        private static string TempPath()
        {
            return Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".weights");
        }

        private static void AssertMatchCalls(FakeTrainerView view, MatchResult expected)
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    "ShowMode(Match)", "ShowMatchProgress(0, 4)", "ShowMatchProgress(1, 4)", "ShowMatchProgress(2, 4)",
                    "ShowMatchProgress(3, 4)", "ShowMatchProgress(4, 4)",
                    string.Format(CultureInfo.InvariantCulture, "ShowMatchResult({0}, {1}, {2})", expected.Wins, expected.Draws, expected.Losses),
                    "ShowMode(Idle)",
                },
                view.Calls);
            Assert.AreEqual(expected.Score, view.MatchScore);
        }

        // Starts a match with wrong arguments and asserts one ShowError with ArgumentOutOfRangeException, Idle, no ShowMode.
        private static void AssertStartMatchRejected(int first, int second, int depth, int games)
        {
            var view = new FakeTrainerView();
            var controller = CreateController(view, new FakeBoardView());

            Task task = controller.StartMatch(first, second, depth, games, 3);

            Assert.IsTrue(task.Wait(TimeSpan.FromSeconds(120)));
            Assert.AreEqual(1, view.Calls.Count);
            StringAssert.StartsWith(view.Errors[0], "ArgumentOutOfRangeException: ");
            Assert.AreEqual(TrainerMode.Idle, controller.Mode);
        }

        private static void AssertSingleInitialPosition(FakeBoardView boardView, int positionCount)
        {
            Assert.AreEqual(1, boardView.Positions.Count);
            ShownPosition shown = boardView.Positions[0];
            Assert.AreEqual(InitialText, shown.Board);
            Assert.AreEqual(PlayerColor.Black, shown.SideToMove);
            Assert.AreEqual(1, shown.MoveNumber);
            Assert.AreEqual(positionCount, shown.PositionCount);
            Assert.IsFalse(shown.CanStepBack);
            Assert.AreEqual(positionCount > 1, shown.CanStepForward);
        }

        // Fake trainer view: records the calls in order and on the first call equal to the trigger text runs the action
        // (a method of the controller or an exception).
        private sealed class FakeTrainerView : ITrainerView
        {
            private string triggerCall;
            private Action triggerAction;

            public List<string> Calls { get; } = new List<string>();

            public List<string> Errors { get; } = new List<string>();

            public List<TrainerMode> ModesInMatchProgress { get; } = new List<TrainerMode>();

            public TrainerController Controller { get; set; }

            public int[] CurveGames { get; private set; }

            public double[] CurveRandom { get; private set; }

            public double[] CurveGreedy { get; private set; }

            public double MatchScore { get; private set; }

            public void Trigger(string call, Action action)
            {
                triggerCall = call;
                triggerAction = action;
            }

            public void ShowMode(TrainerMode mode)
            {
                Record("ShowMode(" + mode + ")");
            }

            public void ShowProgress(int gamesPlayed, int totalGames)
            {
                Record(string.Format(CultureInfo.InvariantCulture, "ShowProgress({0}, {1})", gamesPlayed, totalGames));
            }

            public void ShowLearningCurve(int[] games, double[] randomScores, double[] greedyScores)
            {
                CurveGames = games;
                CurveRandom = randomScores;
                CurveGreedy = greedyScores;
                Record("ShowLearningCurve(" + string.Join(", ", games) + ")");
            }

            public void ShowMatchProgress(int gamesPlayed, int totalGames)
            {
                if (Controller != null)
                {
                    ModesInMatchProgress.Add(Controller.Mode);
                }

                Record(string.Format(CultureInfo.InvariantCulture, "ShowMatchProgress({0}, {1})", gamesPlayed, totalGames));
            }

            public void ShowMatchResult(int wins, int draws, int losses, double score)
            {
                MatchScore = score;
                Record(string.Format(CultureInfo.InvariantCulture, "ShowMatchResult({0}, {1}, {2})", wins, draws, losses));
            }

            public void ShowError(string message)
            {
                Errors.Add(message);
                Record("ShowError(" + message + ")");
            }

            private void Record(string call)
            {
                Calls.Add(call);
                if (triggerAction != null && call == triggerCall)
                {
                    Action action = triggerAction;
                    triggerAction = null;
                    action();
                }
            }
        }

        // Position shown by the board view.
        private sealed class ShownPosition
        {
            public string Board { get; set; }

            public PlayerColor SideToMove { get; set; }

            public int MoveNumber { get; set; }

            public int PositionCount { get; set; }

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
                    CanStepBack = canStepBack,
                    CanStepForward = canStepForward,
                });
            }
        }

        // Test generator: a seeded generator that counts the calls and runs the action on the given call
        // (throws an exception or calls a method of the controller).
        private sealed class ActingRandom : Random
        {
            public ActingRandom(int seed)
                : base(seed)
            {
            }

            public int Calls { get; private set; }

            public int ActAtCall { get; set; }

            public Action Act { get; set; }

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
                if (Calls == ActAtCall)
                {
                    Act();
                }
            }
        }

        // Synchronization context that keeps every Post in a queue until RunAll runs the queue in order.
        private sealed class QueuedContext : SynchronizationContext
        {
            private readonly Queue<KeyValuePair<SendOrPostCallback, object>> queue = new Queue<KeyValuePair<SendOrPostCallback, object>>();

            public int Count
            {
                get
                {
                    lock (queue)
                    {
                        return queue.Count;
                    }
                }
            }

            public override void Post(SendOrPostCallback d, object state)
            {
                lock (queue)
                {
                    queue.Enqueue(new KeyValuePair<SendOrPostCallback, object>(d, state));
                }
            }

            public void RunAll()
            {
                while (true)
                {
                    KeyValuePair<SendOrPostCallback, object> item;
                    lock (queue)
                    {
                        if (queue.Count == 0)
                        {
                            return;
                        }

                        item = queue.Dequeue();
                    }

                    item.Key(item.Value);
                }
            }
        }
    }
}
