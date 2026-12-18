using System;
using System.Collections.Generic;
using System.Threading;
using Reversi.Core;

namespace Reversi.AI
{
    /// <summary>
    /// Match of two opponents in pairs of games with a shared random opening and swapped colours.
    /// Publishes <see cref="GameCompleted"/> after each game (Observer).
    /// </summary>
    public sealed class MatchRunner
    {
        /// <summary>
        /// Number of random transitions from the initial position that open each pair of games.
        /// </summary>
        public const int OpeningLength = 4;

        private readonly Func<PlayerColor, Player> first;
        private readonly Func<PlayerColor, Player> second;
        private readonly Random openings;

        /// <summary>
        /// Creates a runner; the factories create a player of the given colour for each game.
        /// </summary>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        public MatchRunner(Func<PlayerColor, Player> first, Func<PlayerColor, Player> second, Random openings)
        {
            if (first == null)
            {
                throw new ArgumentNullException(nameof(first));
            }

            if (second == null)
            {
                throw new ArgumentNullException(nameof(second));
            }

            if (openings == null)
            {
                throw new ArgumentNullException(nameof(openings));
            }

            this.first = first;
            this.second = second;
            this.openings = openings;
        }

        /// <summary>
        /// Occurs once after each completed game, when GamesPlayed is already updated.
        /// </summary>
        public event EventHandler GameCompleted;

        /// <summary>
        /// Gets the number of completed games of the current or the last Run.
        /// </summary>
        public int GamesPlayed { get; private set; }

        /// <summary>
        /// Plays games 1 to <paramref name="games"/> in pairs (1, 2), (3, 4), ...: the odd game of a pair draws an opening
        /// of <see cref="OpeningLength"/> transitions (a pass is null and does not use the generator, otherwise
        /// moves[openings.Next(count)]), the even game repeats it; first plays black in odd games and white in even ones.
        /// Returns the result of first. Exceptions of players, handlers and cancellation pass through without a result.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="games"/> is less than 1.</exception>
        /// <exception cref="InvalidOperationException">A factory returns null or a player of the other colour,
        /// or a player chooses a move that is not valid.</exception>
        /// <exception cref="OperationCanceledException">The token is cancelled.</exception>
        public MatchResult Run(int games, CancellationToken cancellationToken)
        {
            if (games < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(games), games, "The number of games must be at least 1.");
            }

            GamesPlayed = 0;
            int wins = 0;
            int draws = 0;
            int losses = 0;
            var opening = new Move?[OpeningLength];
            Move?[] lastGame = null;
            for (int game = 1; game <= games; game++)
            {
                bool newPair = game % 2 == 1;
                PlayerColor firstColor = newPair ? PlayerColor.Black : PlayerColor.White;
                Player firstPlayer = CreatePlayer(first, firstColor);
                Player secondPlayer = CreatePlayer(second, Rules.Opponent(firstColor));
                var transitions = new List<Move?>();
                Board board = Board.CreateInitial();
                PlayerColor side = PlayerColor.Black;
                for (int ply = 0; ply < OpeningLength; ply++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (newPair)
                    {
                        Move[] moves = Rules.GetValidMoves(board, side);
                        opening[ply] = moves.Length == 0 ? (Move?)null : moves[openings.Next(moves.Length)];
                    }

                    board = Advance(board, side, opening[ply], transitions);
                    side = Rules.Opponent(side);
                }

                while (!Rules.IsGameOver(board))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Move[] moves = Rules.GetValidMoves(board, side);
                    Move? transition = null;
                    if (moves.Length > 0)
                    {
                        Player player = side == firstColor ? firstPlayer : secondPlayer;
                        Move move = player.ChooseMove(new Board(board), cancellationToken);
                        if (Array.IndexOf(moves, move) < 0)
                        {
                            throw new InvalidOperationException("The player " + player.Name + " chose the move " + move + ", which is not valid.");
                        }

                        transition = move;
                    }

                    board = Advance(board, side, transition, transitions);
                    side = Rules.Opponent(side);
                }

                PlayerColor? winner = Rules.GetWinner(board);
                if (winner == null)
                {
                    draws++;
                }
                else if (winner == firstColor)
                {
                    wins++;
                }
                else
                {
                    losses++;
                }

                lastGame = transitions.ToArray();
                GamesPlayed++;
                GameCompleted?.Invoke(this, EventArgs.Empty);
            }

            return new MatchResult(wins, draws, losses, lastGame);
        }

        // Creates a player with the factory and checks that it exists and has the requested colour.
        private static Player CreatePlayer(Func<PlayerColor, Player> factory, PlayerColor color)
        {
            Player player = factory(color);
            if (player == null)
            {
                throw new InvalidOperationException("The factory returned no player.");
            }

            if (player.Color != color)
            {
                throw new InvalidOperationException("The factory returned a player of the other colour.");
            }

            return player;
        }

        // Records the transition and returns the board after it; null is a pass and keeps the board.
        private static Board Advance(Board board, PlayerColor side, Move? transition, List<Move?> transitions)
        {
            transitions.Add(transition);
            return transition.HasValue ? Rules.Apply(board, side, transition.Value) : board;
        }
    }
}
