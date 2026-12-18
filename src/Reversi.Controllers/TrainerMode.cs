namespace Reversi.Controllers
{
    /// <summary>
    /// Mode of the trainer; it defines which actions are available (<see cref="TrainerController.IsAvailable"/>).
    /// </summary>
    public enum TrainerMode
    {
        /// <summary>No operation runs: training, match and the weights file are available.</summary>
        Idle,

        /// <summary>A training runs in the background.</summary>
        Training,

        /// <summary>The training is paused between finished games and can be resumed.</summary>
        Paused,

        /// <summary>A match runs in the background.</summary>
        Match,
    }
}
