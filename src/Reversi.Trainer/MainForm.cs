using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Reversi.Controllers;
using Reversi.Core;
using Reversi.Rendering;

namespace Reversi.Trainer
{
    /// <summary>
    /// Main window of the trainer: a thin view of TrainerController and ReplayController with the pages Training,
    /// Board and Match. The event handlers only call the controllers; the view methods only update the controls.
    /// </summary>
    public partial class MainForm : Form, ITrainerView, IBoardView
    {
        private const int MinBoardSide = 8;
        private const int MinChartWidth = 60;
        private const int MinChartHeight = 65;

        private readonly ReplayController replay;
        private readonly TrainerController controller;
        private int[] curveGames = new int[0];
        private double[] curveRandomScores = new double[0];
        private double[] curveGreedyScores = new double[0];
        private Board shownBoard;

        /// <summary>
        /// Creates the main window and its controllers, fills the opponent lists and shows mode Idle
        /// and the initial position.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            replay = new ReplayController(this);
            controller = new TrainerController(this, replay);
            string[] opponents = controller.Opponents;
            firstCombo.Items.AddRange(opponents);
            secondCombo.Items.AddRange(opponents);
            firstCombo.SelectedIndex = 3;
            secondCombo.SelectedIndex = 0;
            ShowMode(TrainerMode.Idle);
            controller.ShowLastTrainingGame();
        }

        /// <summary>
        /// Enables the buttons available in the mode; the fields are enabled only in Idle. A new match (Match)
        /// clears the result of the previous one.
        /// </summary>
        public void ShowMode(TrainerMode mode)
        {
            startButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.StartTraining);
            pauseButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Pause);
            resumeButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Resume);
            stopButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Stop) && mode != TrainerMode.Match;
            matchStopButton.Enabled = mode == TrainerMode.Match;
            saveButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Save);
            loadButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Load);
            matchButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.StartMatch);
            trainingGameButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Replay);
            matchGameButton.Enabled = TrainerController.IsAvailable(mode, TrainerAction.Replay);

            bool idle = mode == TrainerMode.Idle;
            foreach (Control input in new Control[]
            {
                gamesInput, alphaStartInput, alphaEndInput, epsilonStartInput, epsilonEndInput, intervalInput,
                controlGamesInput, scaleInput, seedInput, depthInput, matchGamesInput, matchSeedInput, firstCombo, secondCombo,
            })
            {
                input.Enabled = idle;
            }

            if (mode == TrainerMode.Match)
            {
                resultLabel.Text = string.Empty;
            }
        }

        /// <summary>
        /// Shows the training progress in the progress bar and the text "Games: k / n".
        /// </summary>
        public void ShowProgress(int gamesPlayed, int totalGames)
        {
            progressBar.Maximum = totalGames;
            progressBar.Value = gamesPlayed;
            progressLabel.Text = FormatProgress(gamesPlayed, totalGames);
        }

        /// <summary>
        /// Keeps the learning curve and repaints the chart.
        /// </summary>
        public void ShowLearningCurve(int[] games, double[] randomScores, double[] greedyScores)
        {
            curveGames = games;
            curveRandomScores = randomScores;
            curveGreedyScores = greedyScores;
            chartPanel.Invalidate();
        }

        /// <summary>
        /// Shows the match progress in the match progress bar and the text "Games: k / n".
        /// </summary>
        public void ShowMatchProgress(int gamesPlayed, int totalGames)
        {
            matchProgressBar.Maximum = totalGames;
            matchProgressBar.Value = gamesPlayed;
            matchProgressLabel.Text = FormatProgress(gamesPlayed, totalGames);
        }

        /// <summary>
        /// Shows the result of the match as "W w D d L l score s".
        /// </summary>
        public void ShowMatchResult(int wins, int draws, int losses, double score)
        {
            resultLabel.Text = string.Format(CultureInfo.InvariantCulture, "W {0} D {1} L {2} score {3:F3}", wins, draws, losses, score);
        }

        /// <summary>
        /// Shows the message in a message box.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Keeps the board and repaints it; shows the position number, the side to move, the evaluation
        /// and the available navigation.
        /// </summary>
        public void ShowPosition(Board board, PlayerColor sideToMove, int moveNumber, int positionCount,
            double evaluation, bool canStepBack, bool canStepForward)
        {
            shownBoard = board;
            boardPanel.Invalidate();
            positionLabel.Text = string.Format(CultureInfo.InvariantCulture, "Position {0} / {1}", moveNumber, positionCount);
            sideLabel.Text = sideToMove == PlayerColor.Black ? "Black to move" : "White to move";
            evaluationLabel.Text = "Evaluation: " +
                (double.IsNaN(evaluation) ? "n/a" : evaluation.ToString("F3", CultureInfo.InvariantCulture));
            toStartButton.Enabled = canStepBack;
            backButton.Enabled = canStepBack;
            forwardButton.Enabled = canStepForward;
            toEndButton.Enabled = canStepForward;
        }

        private static string FormatProgress(int gamesPlayed, int totalGames)
        {
            return string.Format(CultureInfo.InvariantCulture, "Games: {0} / {1}", gamesPlayed, totalGames);
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            _ = controller.StartTraining(
                (int)gamesInput.Value,
                (double)alphaStartInput.Value,
                (double)alphaEndInput.Value,
                (double)epsilonStartInput.Value,
                (double)epsilonEndInput.Value,
                (int)intervalInput.Value,
                (int)controlGamesInput.Value,
                (double)scaleInput.Value,
                (int)seedInput.Value);
        }

        private void pauseButton_Click(object sender, EventArgs e)
        {
            controller.Pause();
        }

        private void resumeButton_Click(object sender, EventArgs e)
        {
            _ = controller.Resume();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            controller.Stop();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                controller.SaveWeights(saveDialog.FileName);
            }
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            if (openDialog.ShowDialog(this) == DialogResult.OK)
            {
                controller.LoadWeights(openDialog.FileName);
            }
        }

        private void toStartButton_Click(object sender, EventArgs e)
        {
            replay.ToStart();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            replay.StepBack();
        }

        private void forwardButton_Click(object sender, EventArgs e)
        {
            replay.StepForward();
        }

        private void toEndButton_Click(object sender, EventArgs e)
        {
            replay.ToEnd();
        }

        private void trainingGameButton_Click(object sender, EventArgs e)
        {
            controller.ShowLastTrainingGame();
            tabs.SelectedTab = boardPage;
        }

        private void matchGameButton_Click(object sender, EventArgs e)
        {
            controller.ShowLastMatchGame();
            tabs.SelectedTab = boardPage;
        }

        private void matchButton_Click(object sender, EventArgs e)
        {
            _ = controller.StartMatch(
                firstCombo.SelectedIndex,
                secondCombo.SelectedIndex,
                (int)depthInput.Value,
                (int)matchGamesInput.Value,
                (int)matchSeedInput.Value);
        }

        private void matchStopButton_Click(object sender, EventArgs e)
        {
            controller.Stop();
        }

        private void chartPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = chartPanel.ClientRectangle;
            if (bounds.Width >= MinChartWidth && bounds.Height >= MinChartHeight)
            {
                LearningCurveChart.Draw(e.Graphics, bounds, curveGames, curveRandomScores, curveGreedyScores);
            }
        }

        private void boardPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = boardPanel.ClientRectangle;
            if (shownBoard != null && bounds.Width >= MinBoardSide && bounds.Height >= MinBoardSide)
            {
                BoardRenderer.Draw(e.Graphics, bounds, shownBoard);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controller.Close();
        }
    }
}
