namespace Reversi.Controllers
{
    public interface ITrainerView
    {
        void ShowMode(TrainerMode mode);
        void ShowProgress(int gamesPlayed, int totalGames);
        void ShowLearningCurve(int[] games, double[] randomScores, double[] greedyScores);
        void ShowMatchProgress(int gamesPlayed, int totalGames);
        void ShowMatchResult(int wins, int draws, int losses, double score);
        void ShowError(string message);
    }
}
