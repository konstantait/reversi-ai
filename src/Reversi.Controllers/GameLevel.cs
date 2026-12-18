using System;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Controllers
{
    /// <summary>
    /// Level of the computer opponent: the name and the factory of the player. The number in the name is the position
    /// in the list, not a measured strength.
    /// </summary>
    public sealed class GameLevel
    {
        private readonly Func<PlayerColor, LinearEvaluator, Player> factory;

        private GameLevel(string name, Func<PlayerColor, LinearEvaluator, Player> factory)
        {
            Name = name;
            this.factory = factory;
        }

        /// <summary>
        /// Gets the name of the level, for example "1. Greedy".
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Returns a new array of the five levels: GreedyPlayer, AlphaBetaPlayer with the hand-made evaluation
        /// and depth 4, LearnedPlayer of depth 2, 4 and 5.
        /// </summary>
        public static GameLevel[] GetAll()
        {
            return new[]
            {
                new GameLevel("1. Greedy", (color, model) => new GreedyPlayer(color)),
                new GameLevel("2. Alpha-beta, depth 4", (color, model) => new AlphaBetaPlayer(color, new HeuristicEvaluator(), 4)),
                new GameLevel("3. Learned, depth 2", (color, model) => new LearnedPlayer(color, model, 2)),
                new GameLevel("4. Learned, depth 4", (color, model) => new LearnedPlayer(color, model, 4)),
                new GameLevel("5. Learned, depth 5", (color, model) => new LearnedPlayer(color, model, 5)),
            };
        }

        /// <summary>
        /// Creates the opponent of the level; the model is used by the levels with LearnedPlayer and required by all.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="model"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public Player CreatePlayer(PlayerColor color, LinearEvaluator model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            return factory(color, model);
        }

        /// <summary>
        /// Returns the name of the level.
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
