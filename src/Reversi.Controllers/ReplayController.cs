using System;
using Reversi.AI;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Controllers
{
    /// <summary>
    /// Step-by-step replay of a recorded game on two snapshot stacks: "past" holds the shown position on its top
    /// and the positions before it; "future" holds the positions after it, the next one on its top.
    /// Works with the view through <see cref="IBoardView"/>.
    /// </summary>
    public sealed class ReplayController
    {
        private readonly IBoardView view;
        private SnapshotStack past;
        private SnapshotStack future;
        private LinearEvaluator evaluator;
        private int positionCount;

        /// <summary>
        /// Creates a replay of the initial position; no step is available and the view is not called.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="view"/> is null.</exception>
        public ReplayController(IBoardView view)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            this.view = view;
            past = Board.CreateInitial().ToSnapshot(PlayerColor.Black, 1);
            future = new SnapshotStack();
            positionCount = 1;
        }

        /// <summary>
        /// Gets the number of positions of the loaded game, the initial one included; 1 before Load.
        /// </summary>
        public int PositionCount
        {
            get { return positionCount; }
        }

        /// <summary>
        /// Gets a value indicating whether a step back is available: the shown position is not the initial one.
        /// </summary>
        public bool CanStepBack
        {
            get { return past.Count > 1; }
        }

        /// <summary>
        /// Gets a value indicating whether a step forward is available: the shown position is not the last one.
        /// </summary>
        public bool CanStepForward
        {
            get { return future.Count > 0; }
        }

        /// <summary>
        /// Replays the transitions through a new Game (null is a pass), shows the initial position and takes
        /// the evaluator of the active model. An exception of Game passes through and keeps the previous replay.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="transitions"/> is null.</exception>
        /// <exception cref="ArgumentException">A move is not valid.</exception>
        /// <exception cref="InvalidOperationException">A move or a pass is not allowed in its position.</exception>
        public void Load(Move?[] transitions)
        {
            if (transitions == null)
            {
                throw new ArgumentNullException(nameof(transitions));
            }

            var game = new Game();
            foreach (Move? transition in transitions)
            {
                if (transition.HasValue)
                {
                    game.MakeMove(transition.Value);
                }
                else
                {
                    game.Pass();
                }
            }

            // The history array goes from the initial position to the last one; reversed, it puts the initial
            // position on the top of "future", and the first step moves it into "past".
            GameSnapshot[] snapshots = (GameSnapshot[])game.History;
            Array.Reverse(snapshots);
            var newFuture = new SnapshotStack(snapshots);
            var newPast = new SnapshotStack();
            _ = newPast < newFuture;

            evaluator = ModelRegistry.Instance.CreateEvaluator();
            past = newPast;
            future = newFuture;
            positionCount = snapshots.Length;
            Show();
        }

        /// <summary>
        /// Shows the next position (past &lt; future); does nothing at the last position.
        /// </summary>
        public void StepForward()
        {
            if (!CanStepForward)
            {
                return;
            }

            _ = past < future;
            Show();
        }

        /// <summary>
        /// Shows the previous position (past &gt; future); does nothing at the initial position.
        /// </summary>
        public void StepBack()
        {
            if (!CanStepBack)
            {
                return;
            }

            _ = past > future;
            Show();
        }

        /// <summary>
        /// Steps back to the initial position and shows it once; does nothing at the initial position.
        /// </summary>
        public void ToStart()
        {
            if (!CanStepBack)
            {
                return;
            }

            while (CanStepBack)
            {
                _ = past > future;
            }

            Show();
        }

        /// <summary>
        /// Steps forward to the last position and shows it once; does nothing at the last position.
        /// </summary>
        public void ToEnd()
        {
            if (!CanStepForward)
            {
                return;
            }

            while (CanStepForward)
            {
                _ = past < future;
            }

            Show();
        }

        // Shows the top of "past": the board, the side to move, its number and the evaluation of the model
        // (NaN when the evaluation overflows).
        private void Show()
        {
            GameSnapshot current = past.Peek;
            Board board = Board.FromSnapshot(current);
            PlayerColor sideToMove = current.SideToMove == 1 ? PlayerColor.Black : PlayerColor.White;
            double evaluation;
            try
            {
                evaluation = evaluator.Evaluate(board, sideToMove);
            }
            catch (OverflowException)
            {
                evaluation = double.NaN;
            }

            view.ShowPosition(board, sideToMove, current.MoveNumber, positionCount, evaluation, CanStepBack, CanStepForward);
        }
    }
}
