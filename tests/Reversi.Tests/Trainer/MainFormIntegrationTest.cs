using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Controllers;
using Reversi.Core;
using Reversi.Rendering;
using Reversi.Trainer;

namespace Reversi.Tests.Trainer
{
    [TestClass]
    public class MainFormIntegrationTest
    {
        private static readonly string[] Buttons =
        {
            "startButton", "pauseButton", "resumeButton", "stopButton", "matchStopButton",
            "saveButton", "loadButton", "matchButton", "trainingGameButton", "matchGameButton",
        };

        private static readonly string[] Inputs =
        {
            "gamesInput", "alphaStartInput", "alphaEndInput", "epsilonStartInput", "epsilonEndInput",
            "intervalInput", "controlGamesInput", "scaleInput", "seedInput",
            "depthInput", "matchGamesInput", "matchSeedInput", "firstCombo", "secondCombo",
        };

        private SynchronizationContext savedContext;

        // Creating a form installs WindowsFormsSynchronizationContext as the current context: the previous one is saved
        // here and restored in Cleanup, so that the controller tests that run afterwards keep calling their views directly.
        [TestInitialize]
        public void Initialize()
        {
            savedContext = SynchronizationContext.Current;
            ModelRegistry.Instance.Reset();
        }

        [TestCleanup]
        public void Cleanup()
        {
            SynchronizationContext.SetSynchronizationContext(savedContext);
        }

        // F01: A new form is both views of the controllers.
        [TestMethod]
        public void Constructor_NewForm_ImplementsBothViews()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                Assert.IsInstanceOfType(form, typeof(ITrainerView));
                Assert.IsInstanceOfType(form, typeof(IBoardView));
            }
        }

        // F01: The tab control "tabs" holds the pages "Training", "Board" and "Match" in this order; Training is selected.
        [TestMethod]
        public void Constructor_NewForm_HasThreeTabs()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                var tabs = Find<TabControl>(form, "tabs");
                Assert.AreEqual(3, tabs.TabPages.Count);
                Assert.AreEqual("trainingPage", tabs.TabPages[0].Name);
                Assert.AreEqual("Training", tabs.TabPages[0].Text);
                Assert.AreEqual("boardPage", tabs.TabPages[1].Name);
                Assert.AreEqual("Board", tabs.TabPages[1].Text);
                Assert.AreEqual("matchPage", tabs.TabPages[2].Name);
                Assert.AreEqual("Match", tabs.TabPages[2].Text);
                Assert.AreEqual(0, tabs.SelectedIndex);
            }
        }

        // F01: Both combo boxes are drop-down lists of the four opponents; Learned (3) and Random (0) are selected.
        [TestMethod]
        public void Constructor_NewForm_FillsOpponentLists()
        {
            // Arrange
            string[] opponents = { "Random", "Greedy", "AlphaBeta", "Learned" };

            // Act
            using (var form = new MainForm())
            {
                // Assert
                var first = Find<ComboBox>(form, "firstCombo");
                var second = Find<ComboBox>(form, "secondCombo");
                foreach (ComboBox combo in new[] { first, second })
                {
                    Assert.AreEqual(ComboBoxStyle.DropDownList, combo.DropDownStyle, combo.Name);
                    Assert.AreEqual(opponents.Length, combo.Items.Count, combo.Name);
                    for (int index = 0; index < opponents.Length; index++)
                    {
                        Assert.AreEqual(opponents[index], combo.Items[index], combo.Name);
                    }
                }

                Assert.AreEqual(3, first.SelectedIndex);
                Assert.AreEqual(0, second.SelectedIndex);
            }
        }

        // F01: The training fields of the trainer form (specification §5.6) have these ranges, decimal places and defaults:
        [TestMethod]
        public void Constructor_NewForm_TrainingFieldsHaveDefaults()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                AssertInput(form, "gamesInput", 1m, 1000000m, 0, 50000m);
                AssertInput(form, "alphaStartInput", 0.0001m, 1m, 4, 0.01m);
                AssertInput(form, "alphaEndInput", 0.0001m, 1m, 4, 0.001m);
                AssertInput(form, "epsilonStartInput", 0m, 1m, 3, 0.1m);
                AssertInput(form, "epsilonEndInput", 0m, 1m, 3, 0.01m);
                AssertInput(form, "intervalInput", 1m, 100000m, 0, 1000m);
                AssertInput(form, "controlGamesInput", 1m, 10000m, 0, 100m);
                AssertInput(form, "scaleInput", 0.1m, 10000m, 1, 100m);
                AssertInput(form, "seedInput", 0m, 1000000m, 0, 1m);
            }
        }

        // F01: The match fields of the trainer form (specification §5.6) have these ranges and defaults: depth 1 to 6 (1),
        [TestMethod]
        public void Constructor_NewForm_MatchFieldsHaveDefaults()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                AssertInput(form, "depthInput", 1m, 6m, 0, 1m);
                AssertInput(form, "matchGamesInput", 1m, 10000m, 0, 100m);
                AssertInput(form, "matchSeedInput", 0m, 1000000m, 0, 101m);
            }
        }

        // F01: The buttons, panels, progress bars and labels of the trainer form (specification §5.6) exist with these names,
        [TestMethod]
        public void Constructor_NewForm_HasNamedControls()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                foreach (string name in new[] { "startButton", "pauseButton", "resumeButton", "stopButton", "saveButton", "loadButton" })
                {
                    Find<Button>(form, name);
                }

                Assert.AreEqual("|<", Find<Button>(form, "toStartButton").Text);
                Assert.AreEqual("<", Find<Button>(form, "backButton").Text);
                Assert.AreEqual(">", Find<Button>(form, "forwardButton").Text);
                Assert.AreEqual(">|", Find<Button>(form, "toEndButton").Text);
                Assert.AreEqual("Last training game", Find<Button>(form, "trainingGameButton").Text);
                Assert.AreEqual("Last match game", Find<Button>(form, "matchGameButton").Text);
                Assert.AreEqual("Start match", Find<Button>(form, "matchButton").Text);
                Assert.AreEqual("Stop match", Find<Button>(form, "matchStopButton").Text);
                Find<ProgressBar>(form, "progressBar");
                Find<ProgressBar>(form, "matchProgressBar");
                foreach (string name in new[] { "progressLabel", "positionLabel", "sideLabel", "evaluationLabel", "matchProgressLabel", "resultLabel" })
                {
                    Find<Label>(form, name);
                }

                Panel chart = Find<Panel>(form, "chartPanel");
                Panel board = Find<Panel>(form, "boardPanel");
                Assert.IsTrue(board.ClientSize.Width >= 400 && board.ClientSize.Height >= 400, "Board " + board.ClientSize);
                Assert.IsTrue(chart.ClientSize.Width >= 400 && chart.ClientSize.Height >= 250, "Chart " + chart.ClientSize);
            }
        }

        // F01: The board shows the initial position: "Position 1 / 1", "Black to move", no navigation.
        [TestMethod]
        public void Constructor_NewForm_ShowsInitialPosition()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                Assert.AreEqual("Position 1 / 1", Find<Label>(form, "positionLabel").Text);
                Assert.AreEqual("Black to move", Find<Label>(form, "sideLabel").Text);
                foreach (string name in new[] { "toStartButton", "backButton", "forwardButton", "toEndButton" })
                {
                    Assert.IsFalse(Find<Button>(form, name).Enabled, name);
                }
            }
        }

        // F01: The new form is in mode Idle: the buttons and fields are enabled as by ShowMode(Idle).
        [TestMethod]
        public void Constructor_NewForm_ShowsIdleMode()
        {
            // Arrange

            // Act
            using (var form = new MainForm())
            {
                // Assert
                AssertButtons(form, true, false, false, false, false, true, true, true, true, true);
                AssertInputsEnabled(form, true);
            }
        }

        // F02: ShowMode(Idle) after Match: start, save, load, match and both replay buttons enabled; every field enabled.
        [TestMethod]
        public void ShowMode_Idle_EnablesIdleActionsAndFields()
        {
            // Arrange
            using (var form = new MainForm())
            {
                form.ShowMode(TrainerMode.Match);

                // Act
                form.ShowMode(TrainerMode.Idle);

                // Assert
                AssertButtons(form, true, false, false, false, false, true, true, true, true, true);
                AssertInputsEnabled(form, true);
            }
        }

        // F02: ShowMode(Training): pause, stop and both replay buttons enabled; every field disabled.
        [TestMethod]
        public void ShowMode_Training_EnablesTrainingActions()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowMode(TrainerMode.Training);

                // Assert
                AssertButtons(form, false, true, false, true, false, false, false, false, true, true);
                AssertInputsEnabled(form, false);
            }
        }

        // F02: ShowMode(Paused): resume, stop, save and both replay buttons enabled; every field disabled.
        [TestMethod]
        public void ShowMode_Paused_EnablesPausedActions()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowMode(TrainerMode.Paused);

                // Assert
                AssertButtons(form, false, false, true, true, false, true, false, false, true, true);
                AssertInputsEnabled(form, false);
            }
        }

        // F02: ShowMode(Match): only "Stop match" stops, both replay buttons enabled; every field disabled.
        [TestMethod]
        public void ShowMode_Match_EnablesMatchStopOnly()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowMode(TrainerMode.Match);

                // Assert
                AssertButtons(form, false, false, false, false, true, false, false, false, true, true);
                AssertInputsEnabled(form, false);
            }
        }

        // F03: ShowProgress(3, 6) sets Maximum 6, Value 3 and the text "Games: 3 / 6".
        [TestMethod]
        public void ShowProgress_ThreeOfSix_UpdatesBarAndLabel()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowProgress(3, 6);

                // Assert
                var bar = Find<ProgressBar>(form, "progressBar");
                Assert.AreEqual(6, bar.Maximum);
                Assert.AreEqual(3, bar.Value);
                Assert.AreEqual("Games: 3 / 6", Find<Label>(form, "progressLabel").Text);
            }
        }

        // F03: ShowMatchProgress(2, 4) sets Maximum 4, Value 2 and the text "Games: 2 / 4" of the match bar.
        [TestMethod]
        public void ShowMatchProgress_TwoOfFour_UpdatesBarAndLabel()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowMatchProgress(2, 4);

                // Assert
                var bar = Find<ProgressBar>(form, "matchProgressBar");
                Assert.AreEqual(4, bar.Maximum);
                Assert.AreEqual(2, bar.Value);
                Assert.AreEqual("Games: 2 / 4", Find<Label>(form, "matchProgressLabel").Text);
            }
        }

        // F03: ShowMatchResult(3, 1, 2, 3.5 / 6) writes "W 3 D 1 L 2 score 0.583".
        [TestMethod]
        public void ShowMatchResult_ThreeOneTwo_WritesInvariantText()
        {
            // Arrange
            using (var form = new MainForm())
            {
                // Act
                form.ShowMatchResult(3, 1, 2, 3.5 / 6);

                // Assert
                Assert.AreEqual("W 3 D 1 L 2 score 0.583", Find<Label>(form, "resultLabel").Text);
            }
        }

        // F06: A new match clears the result of the previous one: ShowMatchResult(3, 1, 2, 3.5 / 6), then ShowMode(Match)
        // leaves the result label empty.
        [TestMethod]
        public void ShowMode_MatchAfterResult_ClearsResult()
        {
            // Arrange
            using (var form = new MainForm())
            {
                form.ShowMatchResult(3, 1, 2, 3.5 / 6);

                // Act
                form.ShowMode(TrainerMode.Match);

                // Assert
                Assert.AreEqual(string.Empty, Find<Label>(form, "resultLabel").Text);
            }
        }

        // F04: ShowPosition after d3 (white to move), position 2 of 5, evaluation 0.25, back available, forward not.
        [TestMethod]
        public void ShowPosition_AfterMove_UpdatesLabelsAndNavigation()
        {
            // Arrange
            Board board = Rules.Apply(Board.CreateInitial(), PlayerColor.Black, Move.Parse("d3"));

            using (var form = new MainForm())
            {
                // Act
                form.ShowPosition(board, PlayerColor.White, 2, 5, 0.25, true, false);

                // Assert
                Assert.AreEqual("Position 2 / 5", Find<Label>(form, "positionLabel").Text);
                Assert.AreEqual("White to move", Find<Label>(form, "sideLabel").Text);
                Assert.AreEqual("Evaluation: 0.250", Find<Label>(form, "evaluationLabel").Text);
                Assert.IsTrue(Find<Button>(form, "toStartButton").Enabled);
                Assert.IsTrue(Find<Button>(form, "backButton").Enabled);
                Assert.IsFalse(Find<Button>(form, "forwardButton").Enabled);
                Assert.IsFalse(Find<Button>(form, "toEndButton").Enabled);
            }
        }

        // F04: An evaluation NaN is written "Evaluation: n/a"; forward only available, black to move.
        [TestMethod]
        public void ShowPosition_EvaluationNaN_WritesNotAvailable()
        {
            // Arrange
            Board board = Rules.Apply(Board.CreateInitial(), PlayerColor.Black, Move.Parse("d3"));

            using (var form = new MainForm())
            {
                form.ShowPosition(board, PlayerColor.White, 2, 5, 0.25, true, false);

                // Act
                form.ShowPosition(Board.CreateInitial(), PlayerColor.Black, 1, 5, double.NaN, false, true);

                // Assert
                Assert.AreEqual("Position 1 / 5", Find<Label>(form, "positionLabel").Text);
                Assert.AreEqual("Black to move", Find<Label>(form, "sideLabel").Text);
                Assert.AreEqual("Evaluation: n/a", Find<Label>(form, "evaluationLabel").Text);
                Assert.IsFalse(Find<Button>(form, "toStartButton").Enabled);
                Assert.IsFalse(Find<Button>(form, "backButton").Enabled);
                Assert.IsTrue(Find<Button>(form, "forwardButton").Enabled);
                Assert.IsTrue(Find<Button>(form, "toEndButton").Enabled);
            }
        }

        // F05: ShowLearningCurve with two points, then chartPanel.DrawToBitmap: the pixel at Map of each point
        // has the colour of its series.
        [TestMethod]
        public void ShowLearningCurve_TwoPoints_ChartPanelDrawsSeries()
        {
            // Arrange
            int[] games = { 100, 200 };
            double[] randomScores = { 0.6, 0.9 };
            double[] greedyScores = { 0.1, 0.3 };

            using (var form = new MainForm())
            {
                Panel panel = Find<Panel>(form, "chartPanel");

                // Act
                form.ShowLearningCurve(games, randomScores, greedyScores);

                // Assert
                Rectangle plot = LearningCurveChart.GetPlotArea(panel.ClientRectangle);
                using (var bitmap = new Bitmap(panel.Width, panel.Height))
                {
                    panel.DrawToBitmap(bitmap, new Rectangle(0, 0, panel.Width, panel.Height));
                    for (int index = 0; index < games.Length; index++)
                    {
                        AssertPixel(LearningCurveChart.RandomColor, bitmap, LearningCurveChart.Map(plot, 200, games[index], randomScores[index]), "Random point " + index);
                        AssertPixel(LearningCurveChart.GreedyColor, bitmap, LearningCurveChart.Map(plot, 200, games[index], greedyScores[index]), "Greedy point " + index);
                    }
                }
            }
        }

        // F05: ShowPosition of the position after d3, then boardPanel.DrawToBitmap: the centre of d4 has the black disc
        // colour (flipped by d3), the centre of e5 the white one, the centre of a1 BoardColor.
        [TestMethod]
        public void ShowPosition_AfterMove_BoardPanelDrawsDiscs()
        {
            // Arrange
            Board board = Rules.Apply(Board.CreateInitial(), PlayerColor.Black, Move.Parse("d3"));

            using (var form = new MainForm())
            {
                Panel panel = Find<Panel>(form, "boardPanel");

                // Act
                form.ShowPosition(board, PlayerColor.White, 2, 5, 0.25, true, false);

                // Assert
                using (var bitmap = new Bitmap(panel.Width, panel.Height))
                {
                    panel.DrawToBitmap(bitmap, new Rectangle(0, 0, panel.Width, panel.Height));
                    AssertCellCentre(BoardRenderer.BlackDiscColor, bitmap, panel.ClientRectangle, Move.Parse("d4"));
                    AssertCellCentre(BoardRenderer.WhiteDiscColor, bitmap, panel.ClientRectangle, Move.Parse("e5"));
                    AssertCellCentre(BoardRenderer.BoardColor, bitmap, panel.ClientRectangle, Move.Parse("a1"));
                }
            }
        }

        // Finds the only control with the name in the whole form and checks its type.
        private static T Find<T>(Form form, string name)
            where T : Control
        {
            Control[] found = form.Controls.Find(name, true);
            Assert.AreEqual(1, found.Length, "Controls named " + name);
            Assert.IsInstanceOfType(found[0], typeof(T), name);
            return (T)found[0];
        }

        // Asserts the range, decimal places and value of a numeric field.
        private static void AssertInput(Form form, string name, decimal minimum, decimal maximum, int decimals, decimal value)
        {
            var input = Find<NumericUpDown>(form, name);
            Assert.AreEqual(minimum, input.Minimum, name + " Minimum");
            Assert.AreEqual(maximum, input.Maximum, name + " Maximum");
            Assert.AreEqual(decimals, input.DecimalPlaces, name + " DecimalPlaces");
            Assert.AreEqual(value, input.Value, name + " Value");
        }

        // Asserts Enabled of the buttons in the order of the field Buttons.
        private static void AssertButtons(Form form, params bool[] enabled)
        {
            Assert.AreEqual(Buttons.Length, enabled.Length);
            for (int index = 0; index < Buttons.Length; index++)
            {
                Assert.AreEqual(enabled[index], Find<Button>(form, Buttons[index]).Enabled, Buttons[index]);
            }
        }

        // Asserts Enabled of every numeric field and both combo boxes.
        private static void AssertInputsEnabled(Form form, bool enabled)
        {
            foreach (string name in Inputs)
            {
                Assert.AreEqual(enabled, Find<Control>(form, name).Enabled, name);
            }
        }

        // Asserts the colour of the centre of a cell drawn into the panel bitmap.
        private static void AssertCellCentre(Color expected, Bitmap bitmap, Rectangle bounds, Move move)
        {
            Rectangle cell = BoardRenderer.GetCellBounds(bounds, move.Row, move.Column);
            AssertPixel(expected, bitmap, new Point(cell.X + cell.Width / 2, cell.Y + cell.Height / 2), "Cell " + move);
        }

        // Asserts that the pixel has exactly the expected colour.
        private static void AssertPixel(Color expected, Bitmap bitmap, Point point, string message)
        {
            Assert.AreEqual(expected.ToArgb(), bitmap.GetPixel(point.X, point.Y).ToArgb(), message + " at " + point);
        }
    }
}
