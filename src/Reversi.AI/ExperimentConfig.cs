using System;
using System.Globalization;

namespace Reversi.AI
{
    /// <summary>
    /// Immutable parameters of a training run: games K, linear schedules of alpha and epsilon, control interval N,
    /// games of a control match, heuristic scale S and seed.
    /// </summary>
    public sealed class ExperimentConfig
    {
        private static readonly ExperimentConfig DefaultConfig =
            new ExperimentConfig(50000, 0.01, 0.001, 0.1, 0.01, 1000, 100, 100.0, 1);

        /// <summary>
        /// Creates a configuration; the checks go in the order of the parameters.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">games, controlInterval or controlGames is less than 1;
        /// alphaStart, alphaEnd or heuristicScale is not finite or not greater than 0;
        /// epsilonStart or epsilonEnd is outside 0 to 1 or NaN. ParamName is the name of the parameter.</exception>
        public ExperimentConfig(int games, double alphaStart, double alphaEnd, double epsilonStart, double epsilonEnd,
            int controlInterval, int controlGames, double heuristicScale, int seed)
        {
            CheckCount(games, nameof(games));
            CheckPositive(alphaStart, nameof(alphaStart));
            CheckPositive(alphaEnd, nameof(alphaEnd));
            CheckProbability(epsilonStart, nameof(epsilonStart));
            CheckProbability(epsilonEnd, nameof(epsilonEnd));
            CheckCount(controlInterval, nameof(controlInterval));
            CheckCount(controlGames, nameof(controlGames));
            CheckPositive(heuristicScale, nameof(heuristicScale));

            Games = games;
            AlphaStart = alphaStart;
            AlphaEnd = alphaEnd;
            EpsilonStart = epsilonStart;
            EpsilonEnd = epsilonEnd;
            ControlInterval = controlInterval;
            ControlGames = controlGames;
            HeuristicScale = heuristicScale;
            Seed = seed;
        }

        /// <summary>
        /// Gets the default configuration (50000, 0.01, 0.001, 0.1, 0.01, 1000, 100, 100, 1).
        /// </summary>
        public static ExperimentConfig Default
        {
            get { return DefaultConfig; }
        }

        /// <summary>
        /// Gets the number of training games K.
        /// </summary>
        public int Games { get; }

        /// <summary>
        /// Gets the learning rate of the first game.
        /// </summary>
        public double AlphaStart { get; }

        /// <summary>
        /// Gets the learning rate of the last game.
        /// </summary>
        public double AlphaEnd { get; }

        /// <summary>
        /// Gets the exploration rate of the first game.
        /// </summary>
        public double EpsilonStart { get; }

        /// <summary>
        /// Gets the exploration rate of the last game.
        /// </summary>
        public double EpsilonEnd { get; }

        /// <summary>
        /// Gets the number of games N between control matches.
        /// </summary>
        public int ControlInterval { get; }

        /// <summary>
        /// Gets the number of games of a control match.
        /// </summary>
        public int ControlGames { get; }

        /// <summary>
        /// Gets the scale S of the heuristic evaluator.
        /// </summary>
        public double HeuristicScale { get; }

        /// <summary>
        /// Gets the seed of the generator.
        /// </summary>
        public int Seed { get; }

        /// <summary>
        /// Returns AlphaStart + (AlphaEnd - AlphaStart) * (game - 1) / (Games - 1); AlphaStart when Games is 1.
        /// The last game gets exactly AlphaEnd, and every other value is kept between AlphaStart and AlphaEnd.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="game"/> is outside 1 to Games.</exception>
        public double AlphaAt(int game)
        {
            return Interpolate(AlphaStart, AlphaEnd, game);
        }

        /// <summary>
        /// Returns EpsilonStart + (EpsilonEnd - EpsilonStart) * (game - 1) / (Games - 1); EpsilonStart when Games is 1.
        /// The last game gets exactly EpsilonEnd, and every other value is kept between EpsilonStart and EpsilonEnd.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="game"/> is outside 1 to Games.</exception>
        public double EpsilonAt(int game)
        {
            return Interpolate(EpsilonStart, EpsilonEnd, game);
        }

        /// <summary>
        /// Returns the config line of the weights file, for example
        /// "games=50000 alpha=0.01:0.001 epsilon=0.1:0.01 interval=1000 control=100 scale=100 seed=1".
        /// </summary>
        public override string ToString()
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            return "games=" + Games.ToString("D", culture) +
                " alpha=" + AlphaStart.ToString("R", culture) + ":" + AlphaEnd.ToString("R", culture) +
                " epsilon=" + EpsilonStart.ToString("R", culture) + ":" + EpsilonEnd.ToString("R", culture) +
                " interval=" + ControlInterval.ToString("D", culture) +
                " control=" + ControlGames.ToString("D", culture) +
                " scale=" + HeuristicScale.ToString("R", culture) +
                " seed=" + Seed.ToString("D", culture);
        }

        private double Interpolate(double start, double end, int game)
        {
            if (game < 1 || game > Games)
            {
                throw new ArgumentOutOfRangeException(nameof(game), game, "The game must be from 1 to Games.");
            }

            if (Games == 1)
            {
                return start;
            }

            if (game == Games)
            {
                return end;
            }

            double value = start + (end - start) * (game - 1) / (Games - 1);
            return Math.Max(Math.Min(start, end), Math.Min(Math.Max(start, end), value));
        }

        private static void CheckCount(int value, string parameterName)
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(parameterName, value, "The value must be at least 1.");
            }
        }

        private static void CheckPositive(double value, string parameterName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0.0)
            {
                throw new ArgumentOutOfRangeException(parameterName, value, "The value must be finite and greater than 0.");
            }
        }

        private static void CheckProbability(double value, string parameterName)
        {
            if (!(value >= 0.0 && value <= 1.0))
            {
                throw new ArgumentOutOfRangeException(parameterName, value, "The value must be from 0 to 1.");
            }
        }
    }
}
