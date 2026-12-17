using System;
using System.Threading;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Player that chooses the move flipping the most discs; among equal moves the first in cell order.
    /// </summary>
    public sealed class GreedyPlayer : Player
    {
        /// <summary>
        /// Creates a greedy player with the name "Greedy".
        /// </summary>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public GreedyPlayer(PlayerColor color)
            : base(color, "Greedy")
        {
        }

        /// <summary>
        /// Returns the valid move with the most flipped discs; among equal moves the first in cell order.
        /// The board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        /// <exception cref="InvalidOperationException">The colour has no valid move.</exception>
        public override Move ChooseMove(Board board, CancellationToken cancellationToken)
        {
            Move[] moves = GetMovesToChoose(board, cancellationToken);
            Move best = moves[0];
            int bestFlips = Rules.GetFlips(board, Color, best).Length;
            for (int index = 1; index < moves.Length; index++)
            {
                int flips = Rules.GetFlips(board, Color, moves[index]).Length;
                if (flips > bestFlips)
                {
                    best = moves[index];
                    bestFlips = flips;
                }
            }

            return best;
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
