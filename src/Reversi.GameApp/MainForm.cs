using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Reversi.AI;
using Reversi.Controllers;
using Reversi.Core;
using Reversi.Rendering;

namespace Reversi.GameApp
{
    /// <summary>
    /// Main window of the game: a thin view of GameController. The event handlers only call the controller; the view methods
    /// only update the controls and the picture of the board. A move made during the animation of the previous one waits
    /// in a queue; any other state is shown at once.
    /// </summary>
    public partial class MainForm : Form, IGameView
    {
        private const string ModelFileName = "pilot-weights.txt";
        private const int DefaultLevelIndex = 3;
        private const int MinBoardSide = 8;

        private readonly GameController controller;
        private readonly Queue<GameViewState> waitingStates = new Queue<GameViewState>();
        private GameViewState shownState;
        private FlipAnimation animation;
        private Move? hint;
        private MoveScore[] analysis;

        /// <summary>
        /// Creates the main window and its controller, fills the lists, loads the model next to the program
        /// and starts a game with the selected settings.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            controller = new GameController(this);
            colorCombo.Items.AddRange(new object[] { PlayerColor.Black, PlayerColor.White });
            colorCombo.SelectedIndex = 0;
            levelCombo.Items.AddRange(GameLevel.GetAll());
            levelCombo.SelectedIndex = DefaultLevelIndex;
            LoadModel(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ModelFileName));
            controller.NewGame(SelectedColor, SelectedLevel);
        }

        private PlayerColor SelectedColor
        {
            get { return (PlayerColor)colorCombo.SelectedItem; }
        }

        private GameLevel SelectedLevel
        {
            get { return (GameLevel)levelCombo.SelectedItem; }
        }

        /// <summary>
        /// Shows the state. A state with flips that comes during the animation of the previous move is shown after it;
        /// any other state is shown at once and clears the queue.
        /// </summary>
        public void ShowState(GameViewState state)
        {
            if (animation != null && state.Flips.Length > 0)
            {
                waitingStates.Enqueue(state);
                return;
            }

            waitingStates.Clear();
            Display(state);
        }

        /// <summary>
        /// Keeps the hint and repaints the board.
        /// </summary>
        public void ShowHint(Move move)
        {
            hint = move;
            boardBox.Invalidate();
        }

        /// <summary>
        /// Keeps the scores of the moves and repaints the board.
        /// </summary>
        public void ShowAnalysis(MoveScore[] scores)
        {
            analysis = scores;
            boardBox.Invalidate();
        }

        /// <summary>
        /// Shows the message in a message box.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Shows the state instead of the current one, its hint, analysis and animation; flips start a new animation.
        private void Display(GameViewState state)
        {
            animationTimer.Stop();
            shownState = state;
            hint = null;
            analysis = null;
            animation = null;
            Move[] flips = state.Flips;
            if (flips.Length > 0)
            {
                animation = new FlipAnimation(state.Board, flips);
                animationTimer.Start();
            }

            statusLabel.Text = state.Status;
            blackLabel.Text = "Black: " + state.Board.Count(PlayerColor.Black);
            whiteLabel.Text = "White: " + state.Board.Count(PlayerColor.White);
            moveLabel.Text = "Move " + state.MoveNumber;
            undoButton.Enabled = state.CanUndo;
            redoButton.Enabled = state.CanRedo;
            hintButton.Enabled = state.CanAnalyze;
            analyzeButton.Enabled = state.CanAnalyze;
            boardBox.Invalidate();
        }

        private void LoadModel(string path)
        {
            if (controller.LoadModel(path))
            {
                modelLabel.Text = "Model: " + Path.GetFileName(path);
            }
        }

        private void animationTimer_Tick(object sender, EventArgs e)
        {
            animation.Advance();
            boardBox.Invalidate();
            if (!animation.IsFinished)
            {
                return;
            }

            animation = null;
            animationTimer.Stop();
            if (waitingStates.Count > 0)
            {
                Display(waitingStates.Dequeue());
            }
        }

        private void boardBox_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = boardBox.ClientRectangle;
            if (shownState == null || bounds.Width < MinBoardSide || bounds.Height < MinBoardSide)
            {
                return;
            }

            BoardRenderer.Draw(e.Graphics, bounds, shownState.Board);
            if (analysis != null)
            {
                BoardOverlay.DrawHeatMap(e.Graphics, bounds, Array.ConvertAll(analysis, score => score.Move),
                    Array.ConvertAll(analysis, score => score.Value), shownState.HumanColor);
            }
            else
            {
                BoardOverlay.DrawValidMoves(e.Graphics, bounds, shownState.ValidMoves);
            }

            if (shownState.LastMove.HasValue)
            {
                BoardOverlay.DrawLastMove(e.Graphics, bounds, shownState.LastMove.Value);
            }

            if (hint.HasValue)
            {
                BoardOverlay.DrawHint(e.Graphics, bounds, hint.Value);
            }

            animation?.Draw(e.Graphics, bounds);
        }

        private void boardBox_Resize(object sender, EventArgs e)
        {
            boardBox.Invalidate();
        }

        private void boardBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || waitingStates.Count > 0)
            {
                return;
            }

            Move? move = BoardRenderer.GetMoveAt(boardBox.ClientRectangle, e.Location);
            if (move.HasValue)
            {
                controller.MakeMove(move.Value);
            }
        }

        private void undoButton_Click(object sender, EventArgs e)
        {
            controller.Undo();
        }

        private void redoButton_Click(object sender, EventArgs e)
        {
            controller.Redo();
        }

        private void hintButton_Click(object sender, EventArgs e)
        {
            controller.RequestHint();
        }

        private void analyzeButton_Click(object sender, EventArgs e)
        {
            controller.RequestAnalysis();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                controller.SaveGame(saveDialog.FileName);
            }
        }

        private void modelButton_Click(object sender, EventArgs e)
        {
            if (modelDialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadModel(modelDialog.FileName);
            }
        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            controller.NewGame(SelectedColor, SelectedLevel);
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            if (openDialog.ShowDialog(this) == DialogResult.OK)
            {
                controller.LoadGame(openDialog.FileName, SelectedColor, SelectedLevel);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            animationTimer.Stop();
            controller.Close();
        }
    }
}
