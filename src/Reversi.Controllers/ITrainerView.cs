namespace Reversi.Controllers
{
    /// <summary>
    /// View of the trainer (MVC): shows the mode, the progress of the training and the match, the learning curve,
    /// the match result and errors. <see cref="TrainerController"/> calls it through the SynchronizationContext
    /// captured at its creation, or directly without one.
    /// </summary>
    public interface ITrainerView
    {
        /// <summary>
        /// Shows the mode: enables the controls whose actions are available in it.
        /// </summary>
        /// <param name="mode">Current mode of the controller.</param>
        void ShowMode(TrainerMode mode);

        /// <summary>
        /// Shows the training progress.
        /// </summary>
        /// <param name="gamesPlayed">Training games played, from 0 to <paramref name="totalGames"/>.</param>
        /// <param name="totalGames">Training games of the run.</param>
        void ShowProgress(int gamesPlayed, int totalGames);

        /// <summary>
        /// Shows the learning curve: one point per control point; the arrays have equal lengths and are empty
        /// at the start of a training run.
        /// </summary>
        /// <param name="games">Game numbers of the control points in ascending order.</param>
        /// <param name="randomScores">Scores against RandomPlayer, from 0 to 1.</param>
        /// <param name="greedyScores">Scores against GreedyPlayer, from 0 to 1.</param>
        void ShowLearningCurve(int[] games, double[] randomScores, double[] greedyScores);

        /// <summary>
        /// Shows the match progress; (0, games) at the start of a match.
        /// </summary>
        /// <param name="gamesPlayed">Match games played, from 0 to <paramref name="totalGames"/>.</param>
        /// <param name="totalGames">Games of the match.</param>
        void ShowMatchProgress(int gamesPlayed, int totalGames);

        /// <summary>
        /// Shows the result of a finished match for the first opponent.
        /// </summary>
        /// <param name="wins">Wins of the first opponent.</param>
        /// <param name="draws">Draws.</param>
        /// <param name="losses">Losses of the first opponent.</param>
        /// <param name="score">Score (wins + draws / 2) / games.</param>
        void ShowMatchResult(int wins, int draws, int losses, double score);

        /// <summary>
        /// Shows an error of an action or of a background operation.
        /// </summary>
        /// <param name="message">Text "ExceptionType: message".</param>
        void ShowError(string message);
    }
}
