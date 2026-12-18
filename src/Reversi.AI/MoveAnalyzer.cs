using System;
using System.Threading;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Values of all valid moves of a position and the best of them, by the search of <see cref="AlphaBetaPlayer"/>.
    /// </summary>
    public static class MoveAnalyzer
    {
        /// <summary>
        /// Returns a score for each valid move of the side in cell order; an empty array when there are none.
        /// The value is the one by which AlphaBetaPlayer.ChooseMove of the same depth compares the moves.
        /// The board is not changed; exceptions of the evaluator are not caught.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> or <paramref name="evaluator"/> is null.</exception>
        /// <exception cref="ArgumentException">The side to move is neither Black nor White.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is outside 1 to 8.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        public static MoveScore[] Analyze(Board board, PlayerColor sideToMove, IEvaluator evaluator, int depth,
            CancellationToken cancellationToken)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (evaluator == null)
            {
                throw new ArgumentNullException(nameof(evaluator));
            }

            CheckSide(sideToMove);

            // The constructor of the player checks the depth.
            var searcher = new AlphaBetaPlayer(sideToMove, evaluator, depth);
            cancellationToken.ThrowIfCancellationRequested();
            PlayerColor opponent = Rules.Opponent(sideToMove);
            Move[] moves = Rules.GetValidMoves(board, sideToMove);
            var scores = new MoveScore[moves.Length];
            for (int index = 0; index < moves.Length; index++)
            {
                Board next = Rules.Apply(board, sideToMove, moves[index]);
                scores[index] = new MoveScore(moves[index], searcher.Search(next, opponent, depth - 1, cancellationToken));
            }

            return scores;
        }

        /// <summary>
        /// Returns the score with the greatest value for black or the least value for white;
        /// the first one in the array when values are equal. The array is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="scores"/> is null.</exception>
        /// <exception cref="ArgumentException">The array is empty, or the side to move is neither Black nor White.</exception>
        public static MoveScore GetBest(MoveScore[] scores, PlayerColor sideToMove)
        {
            if (scores == null)
            {
                throw new ArgumentNullException(nameof(scores));
            }

            if (scores.Length == 0)
            {
                throw new ArgumentException("The array must hold at least one score.", nameof(scores));
            }

            CheckSide(sideToMove);
            MoveScore best = scores[0];
            for (int index = 1; index < scores.Length; index++)
            {
                double value = scores[index].Value;
                if (sideToMove == PlayerColor.Black ? value > best.Value : value < best.Value)
                {
                    best = scores[index];
                }
            }

            return best;
        }

        private static void CheckSide(PlayerColor sideToMove)
        {
            if (sideToMove != PlayerColor.Black && sideToMove != PlayerColor.White)
            {
                throw new ArgumentException("The side to move must be Black or White.", nameof(sideToMove));
            }
        }
    }
}
