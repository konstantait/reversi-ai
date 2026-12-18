namespace Reversi.Controllers
{
    /// <summary>
    /// Action of the trainer whose availability depends on the mode (<see cref="TrainerController.IsAvailable"/>).
    /// </summary>
    public enum TrainerAction
    {
        /// <summary>Start a new training from zero weights.</summary>
        StartTraining,

        /// <summary>Pause the running training.</summary>
        Pause,

        /// <summary>Resume the paused training.</summary>
        Resume,

        /// <summary>Stop the training or the match.</summary>
        Stop,

        /// <summary>Start a match of two opponents.</summary>
        StartMatch,

        /// <summary>Save the active model to a weights file.</summary>
        Save,

        /// <summary>Load the active model from a weights file.</summary>
        Load,

        /// <summary>Replay the last training or match game.</summary>
        Replay,
    }
}
