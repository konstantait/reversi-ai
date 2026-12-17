using System;
using System.Collections.Generic;

namespace Reversi.Core
{
    /// <summary>
    /// Rules of Reversi: valid moves, flipped discs, passes, the end of the game and the count.
    /// Cells are always visited in ascending order of 8 * row + column.
    /// </summary>
    public static class Rules
    {
        private const int BoardSize = 8;

        private static readonly int[] RowSteps = { -1, -1, -1, 0, 0, 1, 1, 1 };
        private static readonly int[] ColumnSteps = { -1, 0, 1, -1, 1, -1, 0, 1 };

        /// <summary>
        /// Returns the opposite colour.
        /// </summary>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public static PlayerColor Opponent(PlayerColor color)
        {
            CheckColor(color, nameof(color));
            return color == PlayerColor.Black ? PlayerColor.White : PlayerColor.Black;
        }

        /// <summary>
        /// Returns the valid moves of a colour in ascending cell order; an empty array when there are none.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public static Move[] GetValidMoves(Board board, PlayerColor color)
        {
            CheckArguments(board, color);
            var moves = new List<Move>();
            for (int cell = 0; cell < BoardSize * BoardSize; cell++)
            {
                Move move = Move.FromCell(cell);
                if (CollectFlips(board, color, move, null))
                {
                    moves.Add(move);
                }
            }

            return moves.ToArray();
        }

        /// <summary>
        /// Returns true when the move goes to an empty cell and flips at least one disc.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public static bool IsValidMove(Board board, PlayerColor color, Move move)
        {
            CheckArguments(board, color);
            return CollectFlips(board, color, move, null);
        }

        /// <summary>
        /// Returns the discs the move flips in ascending cell order; an empty array for an invalid move.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public static Move[] GetFlips(Board board, PlayerColor color, Move move)
        {
            CheckArguments(board, color);
            var flips = new List<Move>();
            CollectFlips(board, color, move, flips);
            flips.Sort((first, second) => first.Cell.CompareTo(second.Cell));
            return flips.ToArray();
        }

        /// <summary>
        /// Returns a new board after the move; the source board is not changed.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White, or the move is not valid.</exception>
        public static Board Apply(Board board, PlayerColor color, Move move)
        {
            CheckArguments(board, color);
            var flips = new List<Move>();
            if (!CollectFlips(board, color, move, flips))
            {
                throw new ArgumentException("The move " + move + " is not valid.", nameof(move));
            }

            var result = new Board(board);
            result[move.Row, move.Column] = color;
            foreach (Move flip in flips)
            {
                result[flip.Row, flip.Column] = color;
            }

            return result;
        }

        /// <summary>
        /// Returns true when the colour has at least one valid move.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        /// <exception cref="ArgumentException">The colour is neither Black nor White.</exception>
        public static bool HasValidMove(Board board, PlayerColor color)
        {
            CheckArguments(board, color);
            for (int cell = 0; cell < BoardSize * BoardSize; cell++)
            {
                if (CollectFlips(board, color, Move.FromCell(cell), null))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns true when neither side has a valid move.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        public static bool IsGameOver(Board board)
        {
            CheckBoard(board);
            return !HasValidMove(board, PlayerColor.Black) && !HasValidMove(board, PlayerColor.White);
        }

        /// <summary>
        /// Returns the colour with more discs; null for equal counts.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="board"/> is null.</exception>
        public static PlayerColor? GetWinner(Board board)
        {
            CheckBoard(board);
            int black = board.Count(PlayerColor.Black);
            int white = board.Count(PlayerColor.White);
            if (black > white)
            {
                return PlayerColor.Black;
            }

            if (white > black)
            {
                return PlayerColor.White;
            }

            return null;
        }

        // Rejects a PlayerColor value other than Black and White.
        internal static void CheckColor(PlayerColor color, string parameterName)
        {
            if (color != PlayerColor.Black && color != PlayerColor.White)
            {
                throw new ArgumentException("The colour must be Black or White.", parameterName);
            }
        }

        private static void CheckBoard(Board board)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }
        }

        private static void CheckArguments(Board board, PlayerColor color)
        {
            CheckBoard(board);
            CheckColor(color, nameof(color));
        }

        // Returns true when the move goes to an empty cell and closes at least one run of opponent discs;
        // adds the discs of all closed runs to flips when flips is not null.
        private static bool CollectFlips(Board board, PlayerColor color, Move move, List<Move> flips)
        {
            if (board[move.Row, move.Column] != null)
            {
                return false;
            }

            PlayerColor opponent = Opponent(color);
            bool found = false;
            for (int direction = 0; direction < RowSteps.Length; direction++)
            {
                int row = move.Row + RowSteps[direction];
                int column = move.Column + ColumnSteps[direction];
                int length = 0;
                while (IsInside(row, column) && board[row, column] == opponent)
                {
                    row += RowSteps[direction];
                    column += ColumnSteps[direction];
                    length++;
                }

                if (length == 0 || !IsInside(row, column) || board[row, column] != color)
                {
                    continue;
                }

                found = true;
                if (flips == null)
                {
                    return true;
                }

                for (int step = 1; step <= length; step++)
                {
                    flips.Add(new Move(move.Row + step * RowSteps[direction], move.Column + step * ColumnSteps[direction]));
                }
            }

            return found;
        }

        private static bool IsInside(int row, int column)
        {
            return row >= 0 && row < BoardSize && column >= 0 && column < BoardSize;
        }
    }
}
