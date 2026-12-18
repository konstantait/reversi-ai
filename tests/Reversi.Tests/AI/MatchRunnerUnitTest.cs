using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class MatchRunnerUnitTest
    {
        private const int GreedySeed = 12;

        // Random against Random with the opening generator 35, the generator 36 of first and 37 of second:
        // the only game passes at transitions 54 and 60 (62 transitions in all).
        private const int PassSeed = 35;

        // M02: A null first factory is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullFirst_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new MatchRunner(null, Greedy, new Random(1)));
        }

        // M02: A null second factory is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullSecond_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new MatchRunner(Greedy, null, new Random(1)));
        }

        // M02: A null opening generator is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullOpenings_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new MatchRunner(Greedy, Greedy, null));
        }

        // M02: Run(0) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Run_ZeroGames_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, Greedy, new Random(1));

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => runner.Run(0, CancellationToken.None));
        }

        // M03: Greedy against Greedy, 4 games: W, D, L and LastGame equal the independent reference.
        [TestMethod]
        public void Run_GreedyAgainstGreedyFourGames_EqualsReference()
        {
            // Arrange
            var counts = new int[3];
            List<Move?[]> expected = PlayReference(Greedy, Greedy, new Random(GreedySeed), 4, counts);
            var runner = new MatchRunner(Greedy, Greedy, new Random(GreedySeed));

            // Act
            MatchResult result = runner.Run(4, CancellationToken.None);

            // Assert
            Assert.AreEqual(counts[0], result.Wins);
            Assert.AreEqual(counts[1], result.Draws);
            Assert.AreEqual(counts[2], result.Losses);
            Assert.AreEqual(4, runner.GamesPlayed);
            CollectionAssert.AreEqual(expected[3], result.LastGame);
        }

        // M03: Each game n of a 4-game match equals reference game n (checked as LastGame of Run(n));
        // games 1 and 2 share the first 4 transitions, games 3 and 4 share another opening.
        [TestMethod]
        public void Run_GreedyPairs_ShareOpeningWithinPair()
        {
            // Arrange
            List<Move?[]> expected = PlayReference(Greedy, Greedy, new Random(GreedySeed), 4, new int[3]);
            var games = new List<Move?[]>();

            // Act
            for (int count = 1; count <= 4; count++)
            {
                games.Add(new MatchRunner(Greedy, Greedy, new Random(GreedySeed)).Run(count, CancellationToken.None).LastGame);
            }

            // Assert
            for (int game = 0; game < 4; game++)
            {
                CollectionAssert.AreEqual(expected[game], games[game], "Game " + (game + 1));
            }

            CollectionAssert.AreEqual(Opening(games[0]), Opening(games[1]));
            CollectionAssert.AreEqual(Opening(games[2]), Opening(games[3]));
            CollectionAssert.AreNotEqual(Opening(games[0]), Opening(games[2]));
        }

        // M03: The opening generator is used only in odd games: after games 1 to 4 it has 4, 4, 8 and 8 calls.
        [TestMethod]
        public void Run_FourGames_DrawsOpeningOnlyInOddGames()
        {
            // Arrange
            var openings = new CountingRandom(GreedySeed);
            var runner = new MatchRunner(Greedy, Greedy, openings);
            var calls = new List<int>();
            runner.GameCompleted += (sender, args) => calls.Add(openings.Calls);

            // Act
            runner.Run(4, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { 4, 4, 8, 8 }, calls);
        }

        // M03: first plays black in odd games and white in even games; second gets the other colour.
        [TestMethod]
        public void Run_FourGames_AlternatesColoursOfFirst()
        {
            // Arrange
            var firstColours = new List<PlayerColor>();
            var secondColours = new List<PlayerColor>();
            var runner = new MatchRunner(
                color => { firstColours.Add(color); return new GreedyPlayer(color); },
                color => { secondColours.Add(color); return new GreedyPlayer(color); },
                new Random(GreedySeed));

            // Act
            runner.Run(4, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { PlayerColor.Black, PlayerColor.White, PlayerColor.Black, PlayerColor.White }, firstColours);
            CollectionAssert.AreEqual(new[] { PlayerColor.White, PlayerColor.Black, PlayerColor.White, PlayerColor.Black }, secondColours);
        }

        // M04: 3 games: the third game opens a new pair with its own opening, first plays black,
        // and the result equals the reference.
        [TestMethod]
        public void Run_ThreeGames_ThirdGameHasNewOpeningAndFirstBlack()
        {
            // Arrange
            var counts = new int[3];
            List<Move?[]> expected = PlayReference(Greedy, Greedy, new Random(GreedySeed), 3, counts);
            var openings = new CountingRandom(GreedySeed);
            var firstColours = new List<PlayerColor>();
            var runner = new MatchRunner(color => { firstColours.Add(color); return new GreedyPlayer(color); }, Greedy, openings);
            var calls = new List<int>();
            runner.GameCompleted += (sender, args) => calls.Add(openings.Calls);

            // Act
            MatchResult result = runner.Run(3, CancellationToken.None);

            // Assert
            Assert.AreEqual(counts[0], result.Wins);
            Assert.AreEqual(counts[1], result.Draws);
            Assert.AreEqual(counts[2], result.Losses);
            Assert.AreEqual(3, result.Games);
            CollectionAssert.AreEqual(expected[2], result.LastGame);
            CollectionAssert.AreNotEqual(Opening(expected[0]), Opening(result.LastGame));
            CollectionAssert.AreEqual(new[] { PlayerColor.Black, PlayerColor.White, PlayerColor.Black }, firstColours);
            CollectionAssert.AreEqual(new[] { 4, 4, 8 }, calls);
        }

        // M05: Random against Random: two runners with the same seeds give equal results, equal to the reference,
        // and W + D + L equals the number of games.
        [TestMethod]
        public void Run_RandomSameSeeds_GiveEqualResults()
        {
            // Arrange
            var counts = new int[3];
            List<Move?[]> expected = PlayReference(RandomFactory(21), RandomFactory(22), new Random(20), 6, counts);
            var firstRunner = new MatchRunner(RandomFactory(21), RandomFactory(22), new Random(20));
            var secondRunner = new MatchRunner(RandomFactory(21), RandomFactory(22), new Random(20));

            // Act
            MatchResult first = firstRunner.Run(6, CancellationToken.None);
            MatchResult second = secondRunner.Run(6, CancellationToken.None);

            // Assert
            Assert.AreEqual(first.Wins, second.Wins);
            Assert.AreEqual(first.Draws, second.Draws);
            Assert.AreEqual(first.Losses, second.Losses);
            CollectionAssert.AreEqual(first.LastGame, second.LastGame);
            Assert.AreEqual(6, first.Wins + first.Draws + first.Losses);
            Assert.AreEqual(counts[0], first.Wins);
            Assert.AreEqual(counts[1], first.Draws);
            Assert.AreEqual(counts[2], first.Losses);
            CollectionAssert.AreEqual(expected[5], first.LastGame);
        }

        // M05: A game with passes (PassSeed): LastGame holds null at transitions 54 and 60, equals the reference,
        // and replays through Rules: every move is valid, null stands exactly where the side has no move, the game ends.
        [TestMethod]
        public void Run_RandomGameWithPass_RecordsNullAndReplaysByRules()
        {
            // Arrange
            List<Move?[]> expected = PlayReference(RandomFactory(PassSeed + 1), RandomFactory(PassSeed + 2), new Random(PassSeed), 1, new int[3]);
            var runner = new MatchRunner(RandomFactory(PassSeed + 1), RandomFactory(PassSeed + 2), new Random(PassSeed));

            // Act
            Move?[] game = runner.Run(1, CancellationToken.None).LastGame;

            // Assert
            CollectionAssert.AreEqual(expected[0], game);
            Assert.AreEqual(62, game.Length);
            Assert.IsNull(game[54]);
            Assert.IsNull(game[60]);
            Board board = Board.CreateInitial();
            PlayerColor side = PlayerColor.Black;
            foreach (Move? transition in game)
            {
                Assert.IsFalse(Rules.IsGameOver(board));
                if (transition.HasValue)
                {
                    Assert.IsTrue(Rules.IsValidMove(board, side, transition.Value));
                    board = Rules.Apply(board, side, transition.Value);
                }
                else
                {
                    Assert.IsFalse(Rules.HasValidMove(board, side));
                }

                side = Rules.Opponent(side);
            }

            Assert.IsTrue(Rules.IsGameOver(board));
        }

        // M06: GameCompleted is raised once per game; in the handler GamesPlayed is the number of the game,
        // the sender is the runner and the arguments are EventArgs.Empty.
        [TestMethod]
        public void Run_ThreeGames_RaisesEventPerGameWithNumber()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, Greedy, new Random(GreedySeed));
            var numbers = new List<int>();
            var senders = new List<object>();
            var arguments = new List<EventArgs>();
            runner.GameCompleted += (sender, args) =>
            {
                numbers.Add(runner.GamesPlayed);
                senders.Add(sender);
                arguments.Add(args);
            };

            // Act
            runner.Run(3, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, numbers);
            foreach (object sender in senders)
            {
                Assert.AreSame(runner, sender);
            }

            foreach (EventArgs args in arguments)
            {
                Assert.AreSame(EventArgs.Empty, args);
            }
        }

        // M06: A second Run starts counting from 0.
        [TestMethod]
        public void Run_SecondRun_StartsCountFromZero()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, Greedy, new Random(GreedySeed));
            var numbers = new List<int>();
            runner.GameCompleted += (sender, args) => numbers.Add(runner.GamesPlayed);
            runner.Run(2, CancellationToken.None);

            // Act
            runner.Run(3, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { 1, 2, 1, 2, 3 }, numbers);
            Assert.AreEqual(3, runner.GamesPlayed);
        }

        // M07: A player that returns a move outside the valid moves (d4 is always occupied) gives InvalidOperationException.
        [TestMethod]
        public void Run_PlayerReturnsInvalidMove_ThrowsInvalidOperationException()
        {
            // Arrange
            var runner = new MatchRunner(color => new InvalidMovePlayer(color), Greedy, new Random(1));

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => runner.Run(2, CancellationToken.None));
        }

        // M07: A factory that returns null gives InvalidOperationException.
        [TestMethod]
        public void Run_FactoryReturnsNull_ThrowsInvalidOperationException()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, color => null, new Random(1));

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => runner.Run(2, CancellationToken.None));
        }

        // M07: A factory that returns a player of the other colour gives InvalidOperationException.
        [TestMethod]
        public void Run_FactoryReturnsOtherColour_ThrowsInvalidOperationException()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, color => new GreedyPlayer(Rules.Opponent(color)), new Random(1));

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => runner.Run(2, CancellationToken.None));
        }

        // M07: An exception of a player passes through as it is; no game is counted.
        [TestMethod]
        public void Run_PlayerThrowsOverflow_PassesExceptionThrough()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, color => new OverflowPlayer(color), new Random(1));

            // Act
            Assert.ThrowsException<OverflowException>(() => runner.Run(2, CancellationToken.None));

            // Assert
            Assert.AreEqual(0, runner.GamesPlayed);
        }

        // M07: A cancelled token gives OperationCanceledException before the first transition.
        [TestMethod]
        public void Run_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            var openings = new CountingRandom(1);
            var runner = new MatchRunner(Greedy, Greedy, openings);
            var source = new CancellationTokenSource();
            source.Cancel();

            // Act
            Assert.ThrowsException<OperationCanceledException>(() => runner.Run(2, source.Token));

            // Assert
            Assert.AreEqual(0, runner.GamesPlayed);
            Assert.AreEqual(0, openings.Calls);
        }

        // M07: Cancelling in the GameCompleted handler after the 2nd game stops the match with
        // OperationCanceledException; GamesPlayed is 2.
        [TestMethod]
        public void Run_CancelAfterSecondGame_ThrowsWithTwoGamesPlayed()
        {
            // Arrange
            var runner = new MatchRunner(Greedy, Greedy, new Random(GreedySeed));
            var source = new CancellationTokenSource();
            int events = 0;
            runner.GameCompleted += (sender, args) =>
            {
                events++;
                if (runner.GamesPlayed == 2)
                {
                    source.Cancel();
                }
            };

            // Act
            Assert.ThrowsException<OperationCanceledException>(() => runner.Run(4, source.Token));

            // Assert
            Assert.AreEqual(2, runner.GamesPlayed);
            Assert.AreEqual(2, events);
        }

        // M02: OpeningLength is 4.
        [TestMethod]
        public void OpeningLength_Constant_IsFour()
        {
            // Arrange

            // Act
            int length = MatchRunner.OpeningLength;

            // Assert
            Assert.AreEqual(4, length);
        }

        private static Player Greedy(PlayerColor color)
        {
            return new GreedyPlayer(color);
        }

        // Factory of random players that share one generator with the given seed for the whole match.
        private static Func<PlayerColor, Player> RandomFactory(int seed)
        {
            var random = new Random(seed);
            return color => new RandomPlayer(color, random);
        }

        // The first 4 transitions of a game.
        private static Move?[] Opening(Move?[] game)
        {
            var opening = new Move?[4];
            Array.Copy(game, opening, 4);
            return opening;
        }

        // Independent reference of a match: games 1..n in pairs; the odd game of a pair draws an opening of 4 transitions
        // from the initial position (a pass is null without a generator call, otherwise moves[Next(count)]),
        // the even game repeats it; first plays black in odd games. Then the player of the side to move chooses
        // until the game is over. counts gets W, D, L of first; the result holds the transitions of every game.
        private static List<Move?[]> PlayReference(Func<PlayerColor, Player> first, Func<PlayerColor, Player> second,
            Random openings, int games, int[] counts)
        {
            var result = new List<Move?[]>();
            var opening = new Move?[4];
            for (int game = 1; game <= games; game++)
            {
                PlayerColor firstColor = game % 2 == 1 ? PlayerColor.Black : PlayerColor.White;
                Player firstPlayer = first(firstColor);
                Player secondPlayer = second(Rules.Opponent(firstColor));
                var transitions = new List<Move?>();
                Board board = Board.CreateInitial();
                PlayerColor side = PlayerColor.Black;
                for (int ply = 0; ply < 4; ply++)
                {
                    if (game % 2 == 1)
                    {
                        Move[] moves = Rules.GetValidMoves(board, side);
                        opening[ply] = moves.Length == 0 ? (Move?)null : moves[openings.Next(moves.Length)];
                    }

                    if (opening[ply].HasValue)
                    {
                        board = Rules.Apply(board, side, opening[ply].Value);
                    }

                    transitions.Add(opening[ply]);
                    side = Rules.Opponent(side);
                }

                while (!Rules.IsGameOver(board))
                {
                    if (!Rules.HasValidMove(board, side))
                    {
                        transitions.Add(null);
                    }
                    else
                    {
                        Player player = side == firstColor ? firstPlayer : secondPlayer;
                        Move move = player.ChooseMove(board, CancellationToken.None);
                        board = Rules.Apply(board, side, move);
                        transitions.Add(move);
                    }

                    side = Rules.Opponent(side);
                }

                PlayerColor? winner = Rules.GetWinner(board);
                counts[winner == null ? 1 : winner == firstColor ? 0 : 2]++;
                result.Add(transitions.ToArray());
            }

            return result;
        }

        // Test generator: a seeded generator that counts the calls of Next(maxValue).
        private sealed class CountingRandom : Random
        {
            public CountingRandom(int seed)
                : base(seed)
            {
            }

            public int Calls { get; private set; }

            public override int Next(int maxValue)
            {
                Calls++;
                return base.Next(maxValue);
            }
        }

        // Test player: always returns d4, which is never empty.
        private sealed class InvalidMovePlayer : Player
        {
            public InvalidMovePlayer(PlayerColor color)
                : base(color, "Invalid")
            {
            }

            public override Move ChooseMove(Board board, CancellationToken cancellationToken)
            {
                return Move.Parse("d4");
            }
        }

        // Test player: throws OverflowException on every choice.
        private sealed class OverflowPlayer : Player
        {
            public OverflowPlayer(PlayerColor color)
                : base(color, "Overflow")
            {
            }

            public override Move ChooseMove(Board board, CancellationToken cancellationToken)
            {
                throw new OverflowException("Test player overflow.");
            }
        }
    }
}
