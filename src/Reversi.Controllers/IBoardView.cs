using Reversi.Core;

namespace Reversi.Controllers
{
    /// <summary>
    /// View of the board (MVC): shows a position of the replayed game. <see cref="ReplayController"/> calls it.
    /// </summary>
    public interface IBoardView
    {
        /// <summary>
        /// Shows a position of the replay with its evaluation and the available steps.
        /// </summary>
        /// <param name="board">Board of the position.</param>
        /// <param name="sideToMove">Side to move in the position.</param>
        /// <param name="moveNumber">Number of the position in the game, 1 for the initial one.</param>
        /// <param name="positionCount">Number of positions of the game, the initial one included.</param>
        /// <param name="evaluation">Evaluation of the position by the active model from the point of view of black,
        /// or NaN when it cannot be computed.</param>
        /// <param name="canStepBack">True when a step back is available.</param>
        /// <param name="canStepForward">True when a step forward is available.</param>
        void ShowPosition(Board board, PlayerColor sideToMove, int moveNumber, int positionCount,
            double evaluation, bool canStepBack, bool canStepForward);
    }
}
