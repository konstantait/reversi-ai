using System;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Features of a position by schema v1: discs by stage, bias, side to move, mobility, corners and discs.
    /// </summary>
    public static class FeatureExtractor
    {
        /// <summary>
        /// Dimension of the feature vector.
        /// </summary>
        public const int Dimension = 389;

        /// <summary>
        /// Version of the feature schema.
        /// </summary>
        public const int SchemaVersion = 1;

        private const int BoardSize = 8;
        private const int CellCount = BoardSize * BoardSize;
        private const int StageSize = 2 * CellCount;
        private const int BiasIndex = 384;
        private const int SideIndex = 385;
        private const int MobilityIndex = 386;
        private const int CornersIndex = 387;
        private const int DiscsIndex = 388;

        /// <summary>
        /// Returns a new vector of dimension 389. With n discs on the board the stage g is 0 for n up to 20,
        /// 1 for n from 21 to 40 and 2 for n from 41; a disc on cell c = 8 * row + column gives index
        /// 128 * g + 64 * col + c (col 0 black, 1 white) with value 1. Index 384 is 1; 385 is +1 for black to move
        /// and -1 for white; 386 is (mB - mW) / (mB + mW) by the valid moves of both colours (0 when both are 0);
        /// 387 is (cB - cW) / 4 by the corners; 388 is (dB - dW) / 64 by the discs. The board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The side to move is neither Black nor White.</exception>
        public static ISparseVector Extract(Board board, PlayerColor sideToMove)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (sideToMove != PlayerColor.Black && sideToMove != PlayerColor.White)
            {
                throw new ArgumentException("The side to move must be Black or White.", nameof(sideToMove));
            }

            int black = board.Count(PlayerColor.Black);
            int white = board.Count(PlayerColor.White);
            int discs = black + white;
            int stage = discs <= 20 ? 0 : discs <= 40 ? 1 : 2;
            var values = new double[Dimension];
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    PlayerColor? disc = board[row, column];
                    if (disc.HasValue)
                    {
                        int colour = disc.Value == PlayerColor.Black ? 0 : 1;
                        values[StageSize * stage + CellCount * colour + BoardSize * row + column] = 1.0;
                    }
                }
            }

            values[BiasIndex] = 1.0;
            values[SideIndex] = sideToMove == PlayerColor.Black ? 1.0 : -1.0;

            int blackMoves = Rules.GetValidMoves(board, PlayerColor.Black).Length;
            int whiteMoves = Rules.GetValidMoves(board, PlayerColor.White).Length;
            if (blackMoves + whiteMoves > 0)
            {
                values[MobilityIndex] = (blackMoves - whiteMoves) / (double)(blackMoves + whiteMoves);
            }

            int corners = CornerCode(board[0, 0]) + CornerCode(board[0, BoardSize - 1]) +
                CornerCode(board[BoardSize - 1, 0]) + CornerCode(board[BoardSize - 1, BoardSize - 1]);
            values[CornersIndex] = corners / 4.0;
            values[DiscsIndex] = (black - white) / (double)CellCount;
            return new SparseVector(values);
        }

        // +1 for a black disc, -1 for a white disc, 0 for an empty cell.
        private static int CornerCode(PlayerColor? disc)
        {
            if (disc == PlayerColor.Black)
            {
                return 1;
            }

            return disc == PlayerColor.White ? -1 : 0;
        }
    }
}
