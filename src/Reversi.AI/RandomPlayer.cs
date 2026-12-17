using System;
using System.Threading;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Player that chooses a random valid move with the given generator.
    /// </summary>
    public sealed class RandomPlayer : Player
    {
        private readonly Random random;

        /// <summary>
        /// Creates a random player with the name "Random".
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="random"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public RandomPlayer(PlayerColor color, Random random)
            : base(color, "Random")
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            this.random = random;
        }

        /// <summary>
        /// Returns moves[random.Next(moves.Length)], where moves are the valid moves of the colour in cell order;
        /// the generator is called once. The board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        /// <exception cref="InvalidOperationException">The colour has no valid move.</exception>
        public override Move ChooseMove(Board board, CancellationToken cancellationToken)
        {
            Move[] moves = GetMovesToChoose(board, cancellationToken);
            return moves[random.Next(moves.Length)];
        }

        // Checks the arguments in the order board, token, valid moves and returns the valid moves of the colour.
        private Move[] GetMovesToChoose(Board board, CancellationToken cancellationToken)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            cancellationToken.ThrowIfCancellationRequested();
            Move[] moves = Rules.GetValidMoves(board, Color);
            if (moves.Length == 0)
            {
                throw new InvalidOperationException("The player has no valid move.");
            }

            return moves;
        }
    }
}
