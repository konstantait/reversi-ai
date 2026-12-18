using System;
using System.Globalization;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Result of a match from the point of view of the first opponent: wins, draws, losses,
    /// the score (W + D / 2) / N and the transitions of the last game.
    /// </summary>
    public sealed class MatchResult
    {
        private readonly Move?[] lastGame;

        /// <summary>
        /// Creates a result and keeps a copy of the last game.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">A count is negative (ParamName is its name),
        /// or all counts are 0 (ParamName "losses").</exception>
        /// <exception cref="ArgumentNullException"><paramref name="lastGame"/> is null.</exception>
        public MatchResult(int wins, int draws, int losses, Move?[] lastGame)
        {
            CheckCount(wins, nameof(wins));
            CheckCount(draws, nameof(draws));
            CheckCount(losses, nameof(losses));
            if (wins + draws + losses == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(losses), losses, "A match must have at least one game.");
            }

            if (lastGame == null)
            {
                throw new ArgumentNullException(nameof(lastGame));
            }

            Wins = wins;
            Draws = draws;
            Losses = losses;
            Games = wins + draws + losses;
            Score = (wins + draws / 2.0) / Games;
            this.lastGame = (Move?[])lastGame.Clone();
        }

        /// <summary>
        /// Gets the number of wins.
        /// </summary>
        public int Wins { get; }

        /// <summary>
        /// Gets the number of draws.
        /// </summary>
        public int Draws { get; }

        /// <summary>
        /// Gets the number of losses.
        /// </summary>
        public int Losses { get; }

        /// <summary>
        /// Gets the number of games: Wins + Draws + Losses.
        /// </summary>
        public int Games { get; }

        /// <summary>
        /// Gets the score (Wins + Draws / 2) / Games.
        /// </summary>
        public double Score { get; }

        /// <summary>
        /// Gets a new array with the transitions of the last game of the match; null is a pass.
        /// </summary>
        public Move?[] LastGame
        {
            get { return (Move?[])lastGame.Clone(); }
        }

        /// <summary>
        /// Returns the result as text with the invariant culture, for example "W 3 D 1 L 2 score 0.583".
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "W {0} D {1} L {2} score {3:F3}", Wins, Draws, Losses, Score);
        }

        private static void CheckCount(int value, string parameterName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, value, "The count must not be negative.");
            }
        }
    }
}
