using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;
using Reversi.GameApp;
using Reversi.Rendering;

namespace Reversi.Tests.GameApp
{
    [TestClass]
    public class GameMainFormIntegrationTest
    {
        private const string ModelFile = "pilot-weights.txt";
        private const string ModelHash = "486b00dfc6f355c2b029876b159f4f18a91f0685aefef7709ba623e49d9a00fb";

        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        // Longer than the 10 frames of 30 ms of one animation.
        private static readonly TimeSpan QuietTime = TimeSpan.FromMilliseconds(600);

        private readonly List<Exception> threadExceptions = new List<Exception>();
        private SynchronizationContext savedContext;

        // Creating a form and Application.DoEvents change the current synchronization context: the previous one is restored
        // in Cleanup. The tests start without a context, so the controller of StateSource calls its view directly.
        // An exception of an event handler is collected instead of the dialog of Windows Forms.
        [TestInitialize]
        public void Initialize()
        {
            savedContext = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(null);
            ModelRegistry.Instance.Reset();
            Application.ThreadException += OnThreadException;
        }

        [TestCleanup]
        public void Cleanup()
        {
            Application.ThreadException -= OnThreadException;
            ModelRegistry.Instance.Reset();
            SynchronizationContext.SetSynchronizationContext(savedContext);
            Assert.AreEqual(0, threadExceptions.Count, string.Join(Environment.NewLine, threadExceptions));
        }

        // F07: A new form is the view of the game.
        [TestMethod]
        public void Constructor_NewForm_ImplementsGameView()
        {
            // Arrange

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                Assert.IsInstanceOfType(form, typeof(IGameView));
            }
        }

        // F07: The controls exist with these names, types and captions; the board is at least 560 x 560.
        [TestMethod]
        public void Constructor_NewForm_HasNamedControls()
        {
            // Arrange

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                Assert.AreEqual("Score", Find<GroupBox>(form, "scoreGroup").Text);
                Assert.AreEqual("Game", Find<GroupBox>(form, "gameGroup").Text);
                Assert.AreEqual("Next game", Find<GroupBox>(form, "settingsGroup").Text);
                AssertParent(form, "scoreGroup", "blackLabel", "whiteLabel", "moveLabel");
                AssertParent(form, "gameGroup", "undoButton", "redoButton", "hintButton", "analyzeButton", "saveButton");
                AssertParent(form, "settingsGroup",
                    "colorCombo", "levelCombo", "modelButton", "newGameButton", "loadButton", "modelLabel");
                Assert.AreEqual("Undo", Find<Button>(form, "undoButton").Text);
                Assert.AreEqual("Redo", Find<Button>(form, "redoButton").Text);
                Assert.AreEqual("Hint", Find<Button>(form, "hintButton").Text);
                Assert.AreEqual("Analyze", Find<Button>(form, "analyzeButton").Text);
                Assert.AreEqual("Save game...", Find<Button>(form, "saveButton").Text);
                Assert.AreEqual("Load weights...", Find<Button>(form, "modelButton").Text);
                Assert.AreEqual("New game", Find<Button>(form, "newGameButton").Text);
                Assert.AreEqual("Load game...", Find<Button>(form, "loadButton").Text);
                foreach (string name in new[] { "statusLabel", "blackLabel", "whiteLabel", "moveLabel", "modelLabel" })
                {
                    Find<Label>(form, name);
                }

                Size board = Find<PictureBox>(form, "boardBox").ClientSize;
                Assert.IsTrue(board.Width >= 560 && board.Height >= 560, "Board " + board);
            }
        }

        // F07: Both lists are drop-down lists: the colours with Black selected and the five levels with the fourth one selected.
        [TestMethod]
        public void Constructor_NewForm_FillsLists()
        {
            // Arrange
            string[] levels = Array.ConvertAll(GameLevel.GetAll(), level => level.Name);

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                var colorCombo = Find<ComboBox>(form, "colorCombo");
                var levelCombo = Find<ComboBox>(form, "levelCombo");
                Assert.AreEqual(ComboBoxStyle.DropDownList, colorCombo.DropDownStyle);
                Assert.AreEqual(ComboBoxStyle.DropDownList, levelCombo.DropDownStyle);
                CollectionAssert.AreEqual(new object[] { PlayerColor.Black, PlayerColor.White }, colorCombo.Items);
                Assert.AreEqual(PlayerColor.Black, colorCombo.SelectedItem);
                CollectionAssert.AreEqual(levels, levelCombo.Items.Cast<object>().Select(levelCombo.GetItemText).ToArray());
                Assert.AreEqual(3, levelCombo.SelectedIndex);
                Assert.AreEqual("4. Learned, depth 4", levelCombo.Text);
            }
        }

        // F07: The first game has started: the black human is to move; hint and analysis are available, undo and redo are not.
        [TestMethod]
        public void Constructor_NewForm_StartsGame()
        {
            // Arrange

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
                AssertButtons(form, false, false, true);
            }
        }

        // F07: The board box shows the initial position with the valid moves of black.
        [TestMethod]
        public void Constructor_NewForm_DrawsInitialPosition()
        {
            // Arrange
            GameViewState initial = new StateSource().Initial;

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                AssertPicture(Expected(form, initial), form, "Initial position");
            }
        }

        // F07: With the minimum size the board is at least 560 x 560, the controls are inside their containers and do not overlap,
        // and the captions, the longest status included, are not cut off.
        [TestMethod]
        public void MinimumSize_Controls_FitWithoutOverlap()
        {
            // Arrange
            using (MainForm form = CreateForm())
            {
                // Act
                form.Size = form.MinimumSize;

                // Assert
                Size board = Find<PictureBox>(form, "boardBox").ClientSize;
                Assert.IsTrue(board.Width >= 560 && board.Height >= 560, "Board " + board);
                AssertLayout(form);
                var status = Find<Label>(form, "statusLabel");
                Assert.IsTrue(status.Width >= TextWidth(status, "White passes. Computer (Black) is thinking..."));
            }
        }

        // F07: The board box grows together with the form.
        [TestMethod]
        public void Size_LargerForm_BoardGrows()
        {
            // Arrange
            using (MainForm form = CreateForm())
            {
                var box = Find<PictureBox>(form, "boardBox");
                Size before = box.Size;

                // Act
                form.Size += new Size(60, 40);

                // Assert
                Assert.AreEqual(before + new Size(60, 40), box.Size);
                AssertLayout(form);
            }
        }

        // F08: The published model is in the output folder: SHA-256 of its text with LF is the expected one, the dimension is 389.
        [TestMethod]
        public void ModelFile_OutputFolder_IsPublishedModel()
        {
            // Arrange
            string path = ModelPath();

            // Act
            string text = File.ReadAllText(path).Replace("\r\n", "\n");
            string config;
            ISparseVector weights = WeightsStorage.Load(path, out config);

            // Assert
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(new UTF8Encoding(false).GetBytes(text));
                Assert.AreEqual(ModelHash, BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant());
            }

            Assert.AreEqual(389, weights.Dimension);
        }

        // F08: A new form makes the weights of this file the active model and shows its name.
        [TestMethod]
        public void Constructor_NewForm_LoadsPublishedModel()
        {
            // Arrange
            string config;
            ISparseVector expected = WeightsStorage.Load(ModelPath(), out config);

            // Act
            using (MainForm form = CreateForm())
            {
                // Assert
                ISparseVector actual = ModelRegistry.Instance.GetWeights();
                Assert.AreEqual(expected.Dimension, actual.Dimension);
                for (int index = 0; index < expected.Dimension; index++)
                {
                    Assert.AreEqual(expected.Get(index), actual.Get(index), "Weight " + index);
                }

                Assert.IsTrue(actual.NonZeroCount > 0);
                Assert.AreEqual(config, ModelRegistry.Instance.ModelConfig);
                Assert.AreEqual("Model: pilot-weights.txt", Find<Label>(form, "modelLabel").Text);
            }
        }

        // F09: The state after the move of the human: the computer is thinking, only undo is available.
        [TestMethod]
        public void ShowState_HumanMove_ShowsThinkingComputer()
        {
            // Arrange
            GameViewState[] states = new StateSource("c3").Play("d3");

            using (MainForm form = CreateForm())
            {
                // Act
                form.ShowState(states[0]);

                // Assert
                AssertLabels(form, "Computer (White) is thinking...", 4, 1, 2);
                AssertButtons(form, true, false, false);
            }
        }

        // F09: The state after the answer of the computer: the human is to move, undo, hint and analysis are available.
        [TestMethod]
        public void ShowState_ComputerMove_ShowsTurnOfHuman()
        {
            // Arrange
            GameViewState[] states = new StateSource("c3").Play("d3");

            using (MainForm form = CreateForm())
            {
                // Act
                form.ShowState(states[1]);

                // Assert
                AssertLabels(form, "Your move (Black)", 3, 3, 3);
                AssertButtons(form, true, false, true);
            }
        }

        // F09: The end of the game e6 f4 e3 f6 g5 d6 e7 f5 c5, in which white loses all the discs.
        [TestMethod]
        public void ShowState_GameOver_ShowsResult()
        {
            // Arrange
            var source = new StateSource("f4", "f6", "d6", "f5");
            foreach (string cell in new[] { "e6", "e3", "g5", "e7" })
            {
                source.Play(cell);
            }

            GameViewState over = source.Play("c5").Single();

            using (MainForm form = CreateForm())
            {
                // Act
                form.ShowState(over);

                // Assert
                Assert.IsTrue(over.IsOver);
                AssertLabels(form, "Game over: Black wins 13:0", 13, 0, 10);
                AssertButtons(form, true, false, false);
            }
        }

        // F09: The state after undo: the initial position again, redo is available and undo is not.
        [TestMethod]
        public void ShowState_AfterUndo_EnablesRedo()
        {
            // Arrange
            var source = new StateSource("c3");
            GameViewState[] states = source.Play("d3");
            GameViewState undone = source.Undo();

            using (MainForm form = CreateForm())
            {
                form.ShowState(states[1]);

                // Act
                form.ShowState(undone);

                // Assert
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
                AssertButtons(form, false, true, true);
            }
        }

        // F10: ShowHint draws the frame in the cell of the move over the same picture; ShowState removes it.
        [TestMethod]
        public void ShowHint_ThenShowState_DrawsAndRemovesFrame()
        {
            // Arrange
            GameViewState initial = new StateSource().Initial;
            Move hint = Move.Parse("e6");

            using (MainForm form = CreateForm())
            {
                form.ShowState(initial);

                // Act
                form.ShowHint(hint);
                int[] withHint = Render(form);
                form.ShowState(initial);

                // Assert
                int[] expected = Expected(form, initial, (graphics, bounds) => BoardOverlay.DrawHint(graphics, bounds, hint));
                Assert.IsTrue(AreSame(expected, withHint), "Hint");
                AssertPicture(Expected(form, initial), form, "Without the hint");
            }
        }

        // F10: ShowAnalysis draws the heat map instead of the points of the valid moves; ShowState removes it.
        [TestMethod]
        public void ShowAnalysis_ThenShowState_DrawsAndRemovesHeatMap()
        {
            // Arrange
            GameViewState initial = new StateSource().Initial;
            MoveScore[] scores = Scores(initial.ValidMoves, 0.5, -0.25, 0.1, 0.3);

            using (MainForm form = CreateForm())
            {
                form.ShowState(initial);
                int point = BoardOverlay.ValidMoveColor.ToArgb();
                Assert.IsTrue(Render(form).Contains(point), "Points before the analysis");

                // Act
                form.ShowAnalysis(scores);
                int[] withMap = Render(form);
                form.ShowState(initial);

                // Assert
                Assert.IsTrue(AreSame(ExpectedAnalysis(form, initial, scores), withMap), "Heat map");
                Assert.IsFalse(withMap.Contains(point), "Points with the heat map");
                AssertPicture(Expected(form, initial), form, "Without the heat map");
            }
        }

        // F11: After a state with flips the labels are new at once, d4 has the previous colour first and the new one
        // after the animation; then the picture is the one of the state.
        [TestMethod]
        public void ShowState_Flips_AnimatesFromPreviousColor()
        {
            // Arrange
            GameViewState state = new StateSource("c3").Play("d3")[0];

            using (MainForm form = CreateForm())
            {
                // Act
                form.ShowState(state);

                // Assert
                AssertLabels(form, "Computer (White) is thinking...", 4, 1, 2);
                Assert.AreEqual(BoardRenderer.WhiteDiscColor.ToArgb(), CentrePixel(form, Render(form), "d4"));
                int[] expected = Expected(form, state);
                PumpUntil(() => AreSame(expected, Render(form)), "The animation did not finish.");
                Assert.AreEqual(BoardRenderer.BlackDiscColor.ToArgb(), CentrePixel(form, Render(form), "d4"));
            }
        }

        // F12: Two more states with flips during the animation of d3 are shown one by one, each after the previous animation.
        [TestMethod]
        public void ShowState_FlipsDuringAnimation_ShownInTurn()
        {
            // Arrange
            var source = new StateSource("c3", "d2");
            GameViewState[] states = source.Play("d3").Concat(source.Play("c4")).ToArray();
            var shown = new List<string>();
            bool firstFinished = false;

            using (MainForm form = CreateForm())
            {
                var moveLabel = Find<Label>(form, "moveLabel");
                int[] first = Expected(form, states[0]);
                form.ShowState(states[0]);
                moveLabel.TextChanged += (sender, e) => shown.Add(moveLabel.Text);

                // Act
                form.ShowState(states[1]);
                form.ShowState(states[2]);

                // Assert
                Assert.AreEqual("Move 2", moveLabel.Text);
                Assert.AreEqual(BoardRenderer.WhiteDiscColor.ToArgb(), CentrePixel(form, Render(form), "d4"));
                PumpUntil(() =>
                {
                    int[] picture = Render(form);
                    if (moveLabel.Text == "Move 2")
                    {
                        firstFinished |= CentrePixel(form, picture, "d4") == CentrePixel(form, first, "d4");
                    }

                    return AreSame(Expected(form, states[2]), picture);
                }, "The last state was not shown.");
                CollectionAssert.AreEqual(new[] { "Move 3", "Move 4" }, shown);
                Assert.IsTrue(firstFinished, "The first animation was interrupted.");
            }
        }

        // F12: A state without flips during the animation is shown at once and clears the queue: the next state with flips
        // is shown at once, too, and nothing comes after its animation.
        [TestMethod]
        public void ShowState_NoFlipsDuringAnimation_ShownAtOnceAndClearsQueue()
        {
            // Arrange
            var source = new StateSource("c3");
            GameViewState[] states = source.Play("d3");
            GameViewState undone = source.Undo();

            using (MainForm form = CreateForm())
            {
                form.ShowState(states[0]);
                form.ShowState(states[1]);

                // Act
                form.ShowState(undone);

                // Assert
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
                AssertPicture(Expected(form, undone), form, "Animation is interrupted");
                form.ShowState(states[0]);
                Assert.AreEqual("Move 2", Find<Label>(form, "moveLabel").Text);
                PumpUntil(() => AreSame(Expected(form, states[0]), Render(form)), "The animation did not finish.");
                PumpFor(QuietTime);
                Assert.AreEqual("Move 2", Find<Label>(form, "moveLabel").Text);
            }
        }

        // F13: The real context of Windows Forms: white and level 1 are selected and New game is pressed; the computer makes
        // its move by itself, and the animation ends.
        [TestMethod]
        public void NewGameButton_WhiteLevel1_ComputerMovesFirst()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                // Act
                PressNewGame(form, PlayerColor.White, 0);

                // Assert
                AssertLabels(form, "Computer (Black) is thinking...", 2, 2, 1);
                AssertButtons(form, false, false, false);
                WaitForFirstMove(form);
                AssertLabels(form, "Your move (White)", 4, 1, 2);
                AssertButtons(form, false, false, true);
            }
        }

        // F14: Hint in the same game: the buttons are disabled during the calculation, then the frame of the best move is drawn.
        [TestMethod]
        public void HintButton_HumanTurn_DrawsHint()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                PressNewGame(form, PlayerColor.White, 0);
                Board board = WaitForFirstMove(form);
                Move best = MoveAnalyzer.GetBest(Analyze(board), PlayerColor.White).Move;

                // Act
                Find<Button>(form, "hintButton").PerformClick();

                // Assert
                AssertLabels(form, "Analyzing...", 4, 1, 2);
                AssertButtons(form, false, false, false);
                int[] expected = ExpectedFirstMove(form, (graphics, bounds) => BoardOverlay.DrawHint(graphics, bounds, best));
                PumpUntil(() => Find<Button>(form, "hintButton").Enabled, "The hint was not calculated.");
                AssertPicture(expected, form, "Hint " + best);
                AssertLabels(form, "Your move (White)", 4, 1, 2);
                AssertButtons(form, false, false, true);
            }
        }

        // F14: Analyze after the hint: the buttons are disabled during the calculation, then the heat map replaces the hint.
        [TestMethod]
        public void AnalyzeButton_AfterHint_DrawsHeatMap()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                PressNewGame(form, PlayerColor.White, 0);
                Board board = WaitForFirstMove(form);
                Move first = FirstMove();
                MoveScore[] scores = Analyze(board);
                Find<Button>(form, "hintButton").PerformClick();
                PumpUntil(() => Find<Button>(form, "analyzeButton").Enabled, "The hint was not calculated.");

                // Act
                Find<Button>(form, "analyzeButton").PerformClick();

                // Assert
                AssertLabels(form, "Analyzing...", 4, 1, 2);
                AssertButtons(form, false, false, false);
                int[] expected = Draw(form, (graphics, bounds) =>
                {
                    BoardRenderer.Draw(graphics, bounds, board);
                    DrawHeatMap(graphics, bounds, scores, PlayerColor.White);
                    BoardOverlay.DrawLastMove(graphics, bounds, first);
                });
                PumpUntil(() => Find<Button>(form, "analyzeButton").Enabled, "The analysis was not calculated.");
                AssertPicture(expected, form, "Heat map");
                AssertButtons(form, false, false, true);
            }
        }

        // F15: The form is closed while the computer of level 5 is thinking: no exception, the view does not change.
        [TestMethod]
        public void Close_ComputerThinking_ViewDoesNotChange()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                PressNewGame(form, PlayerColor.White, 4);
                Assert.AreEqual("Computer (Black) is thinking...", Find<Label>(form, "statusLabel").Text);

                // Act & Assert
                AssertClosedQuietly(form);
            }
        }

        // F15: The form is closed during the animation with one more state in the queue: no exception, the view does not change.
        [TestMethod]
        public void Close_AnimationRunning_ViewDoesNotChange()
        {
            // Arrange
            GameViewState[] states = new StateSource("c3").Play("d3");

            using (MainForm form = CreateHiddenForm())
            {
                form.ShowState(states[0]);
                form.ShowState(states[1]);
                Assert.AreEqual("Move 2", Find<Label>(form, "moveLabel").Text);

                // Act & Assert
                AssertClosedQuietly(form);
            }
        }

        // F16: A handler cancels the closing: the form stays open, and in the next game the computer makes its move.
        [TestMethod]
        public void Close_CancelledByHandler_GameGoesOn()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                form.FormClosing += (sender, e) => e.Cancel = true;

                // Act
                form.Close();
                PressNewGame(form, PlayerColor.White, 0);

                // Assert
                Assert.IsFalse(form.IsDisposed);
                Assert.IsTrue(form.Visible);
                WaitForFirstMove(form);
                AssertLabels(form, "Your move (White)", 4, 1, 2);
            }
        }

        // F16: The closing is cancelled during the animation: the animation ends with the picture of the state.
        [TestMethod]
        public void Close_CancelledDuringAnimation_AnimationFinishes()
        {
            // Arrange
            GameViewState state = new StateSource("c3").Play("d3")[0];

            using (MainForm form = CreateHiddenForm())
            {
                form.FormClosing += (sender, e) => e.Cancel = true;
                form.ShowState(state);

                // Act
                form.Close();

                // Assert
                Assert.IsFalse(form.IsDisposed);
                Assert.AreEqual(BoardRenderer.WhiteDiscColor.ToArgb(), CentrePixel(form, Render(form), "d4"));
                int[] expected = Expected(form, state);
                PumpUntil(() => AreSame(expected, Render(form)), "The animation did not finish.");
            }
        }

        // F17: A click of the left button in the centre of d3 makes this move. The form is closed at the end, because
        // the computer is thinking.
        [TestMethod]
        public void BoardClick_LeftButtonOnValidMove_MakesMove()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                // Act
                ClickBoard(form, MouseButtons.Left, CellCentre(form, "d3"));

                // Assert
                AssertLabels(form, "Computer (White) is thinking...", 4, 1, 2);
                form.Close();
            }
        }

        // F17: A click of the right button in the same point does nothing.
        [TestMethod]
        public void BoardClick_RightButton_DoesNothing()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                // Act
                ClickBoard(form, MouseButtons.Right, CellCentre(form, "d3"));

                // Assert
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
                PumpFor(QuietTime);
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
            }
        }

        // F17: The form is wider than usual, so there are fields to the left and to the right of the board: a click
        // of the left button in the left one does nothing.
        [TestMethod]
        public void BoardClick_OutsideBoard_DoesNothing()
        {
            // Arrange
            using (MainForm form = CreateHiddenForm())
            {
                form.Size += new Size(60, 0);
                Rectangle bounds = Find<PictureBox>(form, "boardBox").ClientRectangle;
                int field = BoardRenderer.GetCellBounds(bounds, 0, 0).X;
                var point = new Point(field / 2, CellCentre(form, "d3").Y);
                Assert.IsTrue(field > 0, "No field in " + bounds);

                // Act
                ClickBoard(form, MouseButtons.Left, point);

                // Assert
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
                PumpFor(QuietTime);
                AssertLabels(form, "Your move (Black)", 2, 2, 1);
            }
        }

        private static string ModelPath()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ModelFile);
            Assert.IsTrue(File.Exists(path), "No file " + path);
            return path;
        }

        // Without a correct model file the constructor would show a message box and stop the run, so the file is checked first.
        private static MainForm CreateForm()
        {
            string config;
            WeightsStorage.Load(ModelPath(), out config);
            return new MainForm();
        }

        // PerformClick works in a shown form only: the form is transparent, outside the screen and not in the task bar.
        private static MainForm CreateHiddenForm()
        {
            MainForm form = CreateForm();
            form.Opacity = 0;
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-5000, -5000);
            form.Show();
            return form;
        }

        private static void PressNewGame(MainForm form, PlayerColor color, int levelIndex)
        {
            Find<ComboBox>(form, "colorCombo").SelectedItem = color;
            Find<ComboBox>(form, "levelCombo").SelectedIndex = levelIndex;
            Find<Button>(form, "newGameButton").PerformClick();
        }

        // Raises MouseClick of the board box with the handler of the form: mouse messages sent to the hidden form do not raise it.
        private static void ClickBoard(Form form, MouseButtons button, Point point)
        {
            MethodInfo raise = typeof(Control).GetMethod("OnMouseClick", BindingFlags.Instance | BindingFlags.NonPublic);
            raise.Invoke(Find<PictureBox>(form, "boardBox"), new object[] { new MouseEventArgs(button, 1, point.X, point.Y, 0) });
        }

        // The first move of the computer of level 1.
        private static Move FirstMove()
        {
            return new GreedyPlayer(PlayerColor.Black).ChooseMove(Board.CreateInitial(), CancellationToken.None);
        }

        // Waits for the turn of the human and for the end of the animation of the first move; returns the board after it.
        private static Board WaitForFirstMove(MainForm form)
        {
            PumpUntil(() => Find<Label>(form, "statusLabel").Text == "Your move (White)", "The computer did not move.");
            int[] expected = ExpectedFirstMove(form, (graphics, bounds) => { });
            PumpUntil(() => AreSame(expected, Render(form)), "The animation did not finish.");
            return Rules.Apply(Board.CreateInitial(), PlayerColor.Black, FirstMove());
        }

        private static int[] ExpectedFirstMove(MainForm form, Action<Graphics, Rectangle> overlay)
        {
            Move first = FirstMove();
            Board board = Rules.Apply(Board.CreateInitial(), PlayerColor.Black, first);
            return Draw(form, (graphics, bounds) =>
            {
                BoardRenderer.Draw(graphics, bounds, board);
                BoardOverlay.DrawValidMoves(graphics, bounds, Rules.GetValidMoves(board, PlayerColor.White));
                BoardOverlay.DrawLastMove(graphics, bounds, first);
                overlay(graphics, bounds);
            });
        }

        // The scores of the position for white by the active model, as the controller calculates them.
        private static MoveScore[] Analyze(Board board)
        {
            return MoveAnalyzer.Analyze(board, PlayerColor.White, ModelRegistry.Instance.CreateEvaluator(),
                GameController.AnalysisDepth, CancellationToken.None);
        }

        private static MoveScore[] Scores(Move[] moves, params double[] values)
        {
            Assert.AreEqual(moves.Length, values.Length);
            return moves.Select((move, index) => new MoveScore(move, values[index])).ToArray();
        }

        // Every shown state changes the status and the number of the move, so the events of the labels record it,
        // also in a closed form.
        private static void AssertClosedQuietly(MainForm form)
        {
            // Arrange
            var changes = new List<string>();
            foreach (string name in new[] { "statusLabel", "moveLabel" })
            {
                var label = Find<Label>(form, name);
                label.TextChanged += (sender, e) => changes.Add(label.Text);
            }

            // Act
            form.Close();
            PumpFor(QuietTime);

            // Assert
            Assert.IsTrue(form.IsDisposed);
            CollectionAssert.AreEqual(new string[0], changes);
        }

        // Runs the messages of the thread until the condition is true.
        private static void PumpUntil(Func<bool> condition, string message)
        {
            Stopwatch watch = Stopwatch.StartNew();
            while (!condition())
            {
                Assert.IsTrue(watch.Elapsed < Timeout, message);
                Application.DoEvents();
            }
        }

        // Runs the messages of the thread for the given time.
        private static void PumpFor(TimeSpan time)
        {
            Stopwatch watch = Stopwatch.StartNew();
            PumpUntil(() => watch.Elapsed >= time, "The time has not passed.");
        }

        private static void AssertLabels(Form form, string status, int black, int white, int moveNumber)
        {
            Assert.AreEqual(status, Find<Label>(form, "statusLabel").Text);
            Assert.AreEqual("Black: " + black, Find<Label>(form, "blackLabel").Text);
            Assert.AreEqual("White: " + white, Find<Label>(form, "whiteLabel").Text);
            Assert.AreEqual("Move " + moveNumber, Find<Label>(form, "moveLabel").Text);
        }

        // The other buttons and both lists are always enabled.
        private static void AssertButtons(Form form, bool undo, bool redo, bool analyze)
        {
            Assert.AreEqual(undo, Find<Button>(form, "undoButton").Enabled, "Undo");
            Assert.AreEqual(redo, Find<Button>(form, "redoButton").Enabled, "Redo");
            Assert.AreEqual(analyze, Find<Button>(form, "hintButton").Enabled, "Hint");
            Assert.AreEqual(analyze, Find<Button>(form, "analyzeButton").Enabled, "Analyze");
            foreach (string name in new[] { "saveButton", "modelButton", "newGameButton", "loadButton", "colorCombo", "levelCombo" })
            {
                Assert.IsTrue(Find<Control>(form, name).Enabled, name);
            }
        }

        private static void AssertParent(Form form, string group, params string[] names)
        {
            foreach (string name in names)
            {
                Assert.AreEqual(group, Find<Control>(form, name).Parent.Name, name);
            }
        }

        // The children are inside the container and do not overlap; the captions of labels and buttons are not cut off.
        private static void AssertLayout(Control container)
        {
            Control[] children = container.Controls.Cast<Control>().ToArray();
            for (int index = 0; index < children.Length; index++)
            {
                Control child = children[index];
                Assert.IsTrue(container.ClientRectangle.Contains(child.Bounds), child.Name + " is outside " + container.Name);
                for (int other = index + 1; other < children.Length; other++)
                {
                    Assert.IsFalse(child.Bounds.IntersectsWith(children[other].Bounds), child.Name + " and " + children[other].Name);
                }

                if (child is Label || child is Button)
                {
                    Assert.IsTrue(child.Width >= TextWidth(child, child.Text), "Width of " + child.Name);
                    Assert.IsTrue(child.Height >= child.Font.Height, "Height of " + child.Name);
                }

                AssertLayout(child);
            }
        }

        private static int TextWidth(Control control, string text)
        {
            return TextRenderer.MeasureText(text, control.Font).Width;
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

        // The picture of a state after its animation: the board, the valid moves, the last move and the given overlay.
        private static int[] Expected(Form form, GameViewState state, Action<Graphics, Rectangle> overlay = null)
        {
            return Draw(form, (graphics, bounds) =>
            {
                BoardRenderer.Draw(graphics, bounds, state.Board);
                BoardOverlay.DrawValidMoves(graphics, bounds, state.ValidMoves);
                if (state.LastMove.HasValue)
                {
                    BoardOverlay.DrawLastMove(graphics, bounds, state.LastMove.Value);
                }

                overlay?.Invoke(graphics, bounds);
            });
        }

        // The picture of a state without a last move and with the heat map of black instead of the valid moves.
        private static int[] ExpectedAnalysis(Form form, GameViewState state, MoveScore[] scores)
        {
            return Draw(form, (graphics, bounds) =>
            {
                BoardRenderer.Draw(graphics, bounds, state.Board);
                DrawHeatMap(graphics, bounds, scores, PlayerColor.Black);
            });
        }

        private static void DrawHeatMap(Graphics graphics, Rectangle bounds, MoveScore[] scores, PlayerColor side)
        {
            BoardOverlay.DrawHeatMap(graphics, bounds,
                Array.ConvertAll(scores, score => score.Move), Array.ConvertAll(scores, score => score.Value), side);
        }

        private static int[] Draw(Form form, Action<Graphics, Rectangle> draw)
        {
            var box = Find<PictureBox>(form, "boardBox");
            using (var bitmap = new Bitmap(box.Width, box.Height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    draw(graphics, box.ClientRectangle);
                }

                return GetPixels(bitmap);
            }
        }

        // The picture that the board box draws now.
        private static int[] Render(Form form)
        {
            var box = Find<PictureBox>(form, "boardBox");
            using (var bitmap = new Bitmap(box.Width, box.Height))
            {
                box.DrawToBitmap(bitmap, new Rectangle(Point.Empty, box.Size));
                return GetPixels(bitmap);
            }
        }

        private static int[] GetPixels(Bitmap bitmap)
        {
            BitmapData data = bitmap.LockBits(
                new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                var pixels = new int[bitmap.Width * bitmap.Height];
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                return pixels;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        private static void AssertPicture(int[] expected, Form form, string message)
        {
            Assert.IsTrue(AreSame(expected, Render(form)), message);
        }

        // Compares the pictures inside the square of the board. A smoothed edge may differ a little between a bitmap
        // and the buffer of a control, so a difference up to 8 in a component is accepted. The background is not compared.
        private static bool AreSame(int[] expected, int[] actual)
        {
            if (expected.Length != actual.Length)
            {
                return false;
            }

            for (int index = 0; index < expected.Length; index++)
            {
                int first = expected[index];
                int second = actual[index];
                if (first == second || (first >> 24) == 0)
                {
                    continue;
                }

                if (Math.Abs((first >> 16 & 255) - (second >> 16 & 255)) > 8
                    || Math.Abs((first >> 8 & 255) - (second >> 8 & 255)) > 8
                    || Math.Abs((first & 255) - (second & 255)) > 8)
                {
                    return false;
                }
            }

            return true;
        }

        private static Point CellCentre(Form form, string cell)
        {
            Move move = Move.Parse(cell);
            Rectangle bounds = BoardRenderer.GetCellBounds(
                Find<PictureBox>(form, "boardBox").ClientRectangle, move.Row, move.Column);
            return new Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
        }

        private static int CentrePixel(Form form, int[] pixels, string cell)
        {
            var box = Find<PictureBox>(form, "boardBox");
            Move move = Move.Parse(cell);
            Rectangle bounds = BoardRenderer.GetCellBounds(box.ClientRectangle, move.Row, move.Column);
            return pixels[(bounds.Y + bounds.Height / 2) * box.Width + bounds.X + bounds.Width / 2];
        }

        private void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            threadExceptions.Add(e.Exception);
        }

        // A separate game of a black human against a scripted computer; records the states that its controller shows.
        private sealed class StateSource : IGameView
        {
            private readonly List<GameViewState> states = new List<GameViewState>();
            private readonly GameController controller;

            public StateSource(params string[] answers)
            {
                Assert.IsNull(SynchronizationContext.Current);
                var queue = new Queue<string>(answers);
                controller = new GameController(this, (level, color) => new ScriptedPlayer(color, queue), () => new HeuristicEvaluator());
                controller.NewGame(PlayerColor.Black, GameLevel.GetAll()[0]);
            }

            public GameViewState Initial
            {
                get { return states[0]; }
            }

            // Makes the move of the human, waits for the answer and returns the states shown for both.
            public GameViewState[] Play(string cell)
            {
                int count = states.Count;
                controller.MakeMove(Move.Parse(cell));
                Assert.IsTrue(controller.CurrentOperation.Wait(GameMainFormIntegrationTest.Timeout));
                Assert.IsTrue(states.Count > count, "The move " + cell + " was not made.");
                return states.Skip(count).ToArray();
            }

            public GameViewState Undo()
            {
                controller.Undo();
                return states[states.Count - 1];
            }

            public void ShowState(GameViewState state)
            {
                states.Add(state);
            }

            public void ShowHint(Move move)
            {
            }

            public void ShowAnalysis(MoveScore[] scores)
            {
            }

            public void ShowError(string message)
            {
                throw new InvalidOperationException(message);
            }
        }

        // Test opponent: plays the given cells in order.
        private sealed class ScriptedPlayer : Player
        {
            private readonly Queue<string> cells;

            public ScriptedPlayer(PlayerColor color, Queue<string> cells)
                : base(color, "Scripted")
            {
                this.cells = cells;
            }

            public override Move ChooseMove(Board board, CancellationToken cancellationToken)
            {
                return Move.Parse(cells.Dequeue());
            }
        }
    }
}
