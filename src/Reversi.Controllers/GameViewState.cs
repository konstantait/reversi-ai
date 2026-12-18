using Reversi.Core;

namespace Reversi.Controllers
{
    /// <summary>
    /// Immutable state of the game for the view: the position, the available actions and the status line.
    /// The board and the arrays are copied on every read.
    /// </summary>
    public sealed class GameViewState
    {
        private readonly Board board;
        private readonly Move[] validMoves;
        private readonly Move[] flips;

        // The caller gives its board and arrays away and does not change them afterwards.
        internal GameViewState(Board board, PlayerColor sideToMove, PlayerColor humanColor, int moveNumber, Move[] validMoves,
            Move? lastMove, Move[] flips, bool isOver, bool isBusy, bool canUndo, bool canRedo, bool canAnalyze, string status)
        {
            this.board = board;
            this.validMoves = validMoves;
            this.flips = flips;
            SideToMove = sideToMove;
            HumanColor = humanColor;
            MoveNumber = moveNumber;
            LastMove = lastMove;
            IsOver = isOver;
            IsBusy = isBusy;
            CanUndo = canUndo;
            CanRedo = canRedo;
            CanAnalyze = canAnalyze;
            Status = status;
        }

        /// <summary>
        /// Gets a copy of the board.
        /// </summary>
        public Board Board
        {
            get { return new Board(board); }
        }

        /// <summary>
        /// Gets the side to move.
        /// </summary>
        public PlayerColor SideToMove { get; }

        /// <summary>
        /// Gets the colour of the human.
        /// </summary>
        public PlayerColor HumanColor { get; }

        /// <summary>
        /// Gets the number of the position.
        /// </summary>
        public int MoveNumber { get; }

        /// <summary>
        /// Gets a copy of the valid moves of the human in cell order; empty when the human is not to move.
        /// </summary>
        public Move[] ValidMoves
        {
            get { return (Move[])validMoves.Clone(); }
        }

        /// <summary>
        /// Gets the last move of either side; null after a new game, a loading, undo and redo.
        /// </summary>
        public Move? LastMove { get; }

        /// <summary>
        /// Gets a copy of the discs flipped by the move that has just been made; empty in every other state.
        /// </summary>
        public Move[] Flips
        {
            get { return (Move[])flips.Clone(); }
        }

        /// <summary>
        /// Gets a value indicating whether the game is over.
        /// </summary>
        public bool IsOver { get; }

        /// <summary>
        /// Gets a value indicating whether a move, a hint or an analysis is being calculated.
        /// </summary>
        public bool IsBusy { get; }

        /// <summary>
        /// Gets a value indicating whether undo is available.
        /// </summary>
        public bool CanUndo { get; }

        /// <summary>
        /// Gets a value indicating whether redo is available.
        /// </summary>
        public bool CanRedo { get; }

        /// <summary>
        /// Gets a value indicating whether the hint and the analysis are available.
        /// </summary>
        public bool CanAnalyze { get; }

        /// <summary>
        /// Gets the status line: the turn, the running calculation or the result of the game.
        /// </summary>
        public string Status { get; }
    }
}
