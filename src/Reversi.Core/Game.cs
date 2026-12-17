using System;
using Reversi.History;

namespace Reversi.Core
{
    /// <summary>
    /// Game of Reversi: the current position, moves and passes, the history of snapshots
    /// and the Changed event (Observer publisher).
    /// </summary>
    public sealed class Game
    {
        private readonly SnapshotStack history;
        private Board board;
        private PlayerColor sideToMove;
        private int moveNumber;

        /// <summary>
        /// Creates a game in the initial position with black to move and MoveNumber 1.
        /// </summary>
        public Game()
            : this(Board.CreateInitial().ToSnapshot(PlayerColor.Black, 1))
        {
        }

        /// <summary>
        /// Creates a game from a position: the board, the side to move and MoveNumber come from the snapshot;
        /// the history holds this snapshot only.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="position"/> is null.</exception>
        public Game(GameSnapshot position)
        {
            if (position == null)
            {
                throw new ArgumentNullException(nameof(position));
            }

            board = Board.FromSnapshot(position);
            sideToMove = position.SideToMove == 1 ? PlayerColor.Black : PlayerColor.White;
            moveNumber = position.MoveNumber;
            history = position;
        }

        /// <summary>
        /// Occurs after each successful move or pass.
        /// </summary>
        public event EventHandler Changed;

        /// <summary>
        /// Gets a copy of the current board.
        /// </summary>
        public Board Board
        {
            get { return new Board(board); }
        }

        /// <summary>
        /// Gets the side to move.
        /// </summary>
        public PlayerColor SideToMove
        {
            get { return sideToMove; }
        }

        /// <summary>
        /// Gets the number of the current position.
        /// </summary>
        public int MoveNumber
        {
            get { return moveNumber; }
        }

        /// <summary>
        /// Gets a value indicating whether neither side has a valid move.
        /// </summary>
        public bool IsOver
        {
            get { return Rules.IsGameOver(board); }
        }

        /// <summary>
        /// Gets a value indicating whether the side to move has no valid move while the game is not over.
        /// </summary>
        public bool MustPass
        {
            get { return !Rules.HasValidMove(board, sideToMove) && !IsOver; }
        }

        /// <summary>
        /// Gets the snapshot of the current position (the top of the history).
        /// </summary>
        public GameSnapshot Current
        {
            get { return history.Peek; }
        }

        /// <summary>
        /// Gets a copy of the history: depth 0 is the current position, the last element is the start position.
        /// </summary>
        public SnapshotStack History
        {
            get { return new SnapshotStack(history); }
        }

        /// <summary>
        /// Returns the valid moves of the side to move in ascending cell order.
        /// </summary>
        public Move[] GetValidMoves()
        {
            return Rules.GetValidMoves(board, sideToMove);
        }

        /// <summary>
        /// Makes a move of the side to move, passes the turn, adds 1 to MoveNumber,
        /// puts the new snapshot into the history and raises Changed.
        /// After an exception the game is not changed.
        /// </summary>
        /// <exception cref="InvalidOperationException">The game is over or the side to move must pass.</exception>
        /// <exception cref="ArgumentException">The move is not valid.</exception>
        public void MakeMove(Move move)
        {
            if (IsOver || MustPass)
            {
                throw new InvalidOperationException("No move is possible: the game is over or the side to move must pass.");
            }

            if (!Rules.IsValidMove(board, sideToMove, move))
            {
                throw new ArgumentException("The move " + move + " is not valid.", nameof(move));
            }

            Advance(Rules.Apply(board, sideToMove, move));
        }

        /// <summary>
        /// Passes when the side to move has no valid move: passes the turn, adds 1 to MoveNumber,
        /// puts the new snapshot into the history and raises Changed.
        /// </summary>
        /// <exception cref="InvalidOperationException">The side to move is not required to pass.</exception>
        public void Pass()
        {
            if (!MustPass)
            {
                throw new InvalidOperationException("A pass is allowed only when the side to move has no valid move.");
            }

            Advance(board);
        }

        // Moves the game to the given board with the opponent to move and the next number, then raises Changed.
        private void Advance(Board next)
        {
            PlayerColor nextSide = Rules.Opponent(sideToMove);
            int nextNumber = moveNumber + 1;
            GameSnapshot snapshot = next.ToSnapshot(nextSide, nextNumber);
            _ = history < snapshot;
            board = next;
            sideToMove = nextSide;
            moveNumber = nextNumber;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
