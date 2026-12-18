using System;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Player that chooses a move by alpha-beta search with the learned evaluation on the leaves; the name is "Learned".
    /// </summary>
    public sealed class LearnedPlayer : AlphaBetaPlayer
    {
        private const int MaxDepth = 6;

        /// <summary>
        /// Creates a player with the name "Learned".
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="evaluator"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is outside 1 to 6.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public LearnedPlayer(PlayerColor color, LinearEvaluator evaluator, int depth)
            : base(color, evaluator, depth, "Learned")
        {
            if (depth > MaxDepth)
            {
                throw new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must be from 1 to 6.");
            }
        }
    }
}
