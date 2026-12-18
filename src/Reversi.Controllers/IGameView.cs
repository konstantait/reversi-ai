using Reversi.AI;
using Reversi.Core;

namespace Reversi.Controllers
{
    /// <summary>
    /// View of the game against the computer (MVC): shows the position, the hint, the analysis and errors.
    /// <see cref="GameController"/> calls it from its own methods in the thread of the caller; the result of
    /// a background calculation comes through the SynchronizationContext captured at the creation of the controller,
    /// or directly from the background task without one.
    /// </summary>
    public interface IGameView
    {
        /// <summary>
        /// Shows the state of the game and removes the shown hint and analysis.
        /// </summary>
        /// <param name="state">New state; its Flips are not empty only when a move has just been made.</param>
        void ShowState(GameViewState state);

        /// <summary>
        /// Shows the best move of the human.
        /// </summary>
        /// <param name="move">Best move by the analysis of the current position.</param>
        void ShowHint(Move move);

        /// <summary>
        /// Shows the values of all valid moves of the human.
        /// </summary>
        /// <param name="scores">Scores in cell order; values are from the point of view of black.</param>
        void ShowAnalysis(MoveScore[] scores);

        /// <summary>
        /// Shows an error of an action or of a background calculation.
        /// </summary>
        /// <param name="message">Text "ExceptionType: message".</param>
        void ShowError(string message);
    }
}
