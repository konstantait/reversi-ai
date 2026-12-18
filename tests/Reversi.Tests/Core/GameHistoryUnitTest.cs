using System;
using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class GameHistoryUnitTest
    {
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        private const string AfterD3Text =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...BB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // The disc on d3 is placed, but d4 is not flipped.
        private const string D3WithoutFlipText =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // InitialText after white e3, which flips e4: valid for white, not for black.
        private const string AfterWhiteE3Text =
            "........\n" +
            "........\n" +
            "....W...\n" +
            "...WW...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move: c1 flips b1, after which white has no move and black still has f8.
        private const string PassScenarioText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // White to move has no move; black has f8.
        private const string WhiteMustPassText =
            "BBB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // No moves for either side with empty cells.
        private const string BlockedText =
            "BB......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // Full board: 33 white, 31 black.
        private const string FullBoardText =
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB";

        // C22: A game restored from the history of several moves equals the played game.
        [TestMethod]
        public void Constructor_HistoryOfMoves_RestoresGame()
        {
            // Arrange
            var played = new Game();
            played.MakeMove(Move.Parse("d3"));
            played.MakeMove(Move.Parse("c3"));
            played.MakeMove(Move.Parse("c4"));

            // Act
            var restored = new Game(played.History);

            // Assert
            AssertSameGame(played, restored);
            Assert.AreEqual(4, restored.MoveNumber);
            Assert.AreEqual(PlayerColor.White, restored.SideToMove);
            Assert.AreEqual(4, restored.History.Count);
        }

        // C22: A game restored from a history with a forced pass equals the played game.
        [TestMethod]
        public void Constructor_HistoryWithPass_RestoresGame()
        {
            // Arrange
            Game played = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            played.MakeMove(Move.Parse("c1"));
            played.Pass();

            // Act
            var restored = new Game(played.History);

            // Assert
            AssertSameGame(played, restored);
            Assert.AreEqual(WhiteMustPassText, restored.Board.ToString());
            Assert.AreEqual(PlayerColor.Black, restored.SideToMove);
            Assert.AreEqual(3, restored.MoveNumber);
        }

        // C22: A game restored from a history that ends with the end of the game is over.
        [TestMethod]
        public void Constructor_HistoryOfFinishedGame_RestoresFinishedGame()
        {
            // Arrange
            Game played = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            played.MakeMove(Move.Parse("c1"));
            played.Pass();
            played.MakeMove(Move.Parse("f8"));

            // Act
            var restored = new Game(played.History);

            // Assert
            AssertSameGame(played, restored);
            Assert.IsTrue(restored.IsOver);
            Assert.AreEqual(4, restored.MoveNumber);
        }

        // C23: A move in the restored game gives the same result as in the played game; Changed is raised by the move only.
        [TestMethod]
        public void MakeMove_RestoredGame_EqualsPlayedGame()
        {
            // Arrange
            var played = new Game();
            played.MakeMove(Move.Parse("d3"));
            int playedChanged = 0;
            played.Changed += (sender, e) => playedChanged++;
            var restored = new Game(played.History);
            int changedByConstructor = playedChanged;
            int restoredChanged = 0;
            restored.Changed += (sender, e) => restoredChanged++;

            // Act
            restored.MakeMove(Move.Parse("c3"));
            int playedChangedByRestored = playedChanged;
            played.MakeMove(Move.Parse("c3"));

            // Assert
            AssertSameGame(played, restored);
            Assert.AreEqual(3, restored.History.Count);
            Assert.AreEqual(0, changedByConstructor);
            Assert.AreEqual(0, playedChangedByRestored);
            Assert.AreEqual(1, restoredChanged);
        }

        // C23: A forced pass in the restored game gives the same result as in the played game; Changed is raised by the pass only.
        [TestMethod]
        public void Pass_RestoredGame_EqualsPlayedGame()
        {
            // Arrange
            Game played = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            played.MakeMove(Move.Parse("c1"));
            int playedChanged = 0;
            played.Changed += (sender, e) => playedChanged++;
            var restored = new Game(played.History);
            int changedByConstructor = playedChanged;
            int restoredChanged = 0;
            restored.Changed += (sender, e) => restoredChanged++;

            // Act
            restored.Pass();
            int playedChangedByRestored = playedChanged;
            played.Pass();

            // Assert
            AssertSameGame(played, restored);
            Assert.AreEqual(3, restored.History.Count);
            Assert.AreEqual(0, changedByConstructor);
            Assert.AreEqual(0, playedChangedByRestored);
            Assert.AreEqual(1, restoredChanged);
        }

        // C24: The constructor does not change the given stack.
        [TestMethod]
        public void Constructor_History_SourceUnchanged()
        {
            // Arrange
            SnapshotStack history = CreateHistoryOfThree();
            var before = new SnapshotStack(history);

            // Act
            var game = new Game(history);

            // Assert
            Assert.AreEqual(3, game.History.Count);
            Assert.IsTrue(before == history);
        }

        // C24: A snapshot put into the given stack after the creation does not change the game.
        [TestMethod]
        public void Constructor_SnapshotAddedToSource_GameUnchanged()
        {
            // Arrange
            SnapshotStack history = CreateHistoryOfThree();
            var before = new SnapshotStack(history);
            var game = new Game(history);

            // Act
            _ = history < CreateSnapshot(BlockedText, PlayerColor.White, 4);

            // Assert
            Assert.AreEqual(4, history.Count);
            Assert.AreEqual(3, game.MoveNumber);
            Assert.AreEqual(before.Peek, game.Current);
            Assert.IsTrue(before == game.History);
        }

        // C24: A snapshot taken from the given stack after the creation does not change the game.
        [TestMethod]
        public void Constructor_SnapshotTakenFromSource_GameUnchanged()
        {
            // Arrange
            SnapshotStack history = CreateHistoryOfThree();
            var before = new SnapshotStack(history);
            var game = new Game(history);

            // Act
            _ = history > new SnapshotStack();

            // Assert
            Assert.AreEqual(2, history.Count);
            Assert.AreEqual(3, game.MoveNumber);
            Assert.AreEqual(before.Peek, game.Current);
            Assert.IsTrue(before == game.History);
        }

        // C24: A move in the restored game does not change the given stack.
        [TestMethod]
        public void MakeMove_RestoredGame_SourceUnchanged()
        {
            // Arrange
            SnapshotStack history = CreateHistoryOfThree();
            var before = new SnapshotStack(history);
            var game = new Game(history);

            // Act
            game.MakeMove(Move.Parse("c4"));

            // Assert
            Assert.AreEqual(4, game.History.Count);
            Assert.IsTrue(before == history);
        }

        // C25: Undo and redo of two moves from the initial position restore the numbers, the positions and the history.
        [TestMethod]
        public void Constructor_UndoAndRedoFromInitialPosition_RestoresEveryPosition()
        {
            // Arrange
            var start = new Game();
            var afterFirst = new Game();
            afterFirst.MakeMove(Move.Parse("d3"));
            var afterSecond = new Game();
            afterSecond.MakeMove(Move.Parse("d3"));
            afterSecond.MakeMove(Move.Parse("c3"));
            SnapshotStack history = afterSecond.History;
            var redo = new SnapshotStack();

            // Act
            _ = history > redo;
            var undoneOnce = new Game(history);
            _ = history > redo;
            var undoneTwice = new Game(history);
            _ = redo > history;
            var redoneOnce = new Game(history);
            _ = redo > history;
            var redoneTwice = new Game(history);

            // Assert
            Assert.AreEqual(2, undoneOnce.MoveNumber);
            Assert.AreEqual(1, undoneTwice.MoveNumber);
            Assert.AreEqual(2, redoneOnce.MoveNumber);
            Assert.AreEqual(3, redoneTwice.MoveNumber);
            AssertSameGame(afterFirst, undoneOnce);
            AssertSameGame(start, undoneTwice);
            AssertSameGame(afterFirst, redoneOnce);
            AssertSameGame(afterSecond, redoneTwice);
            Assert.AreEqual(0, redo.Count);
        }

        // C25: Undo and redo of a move and a forced pass restore the numbers, the positions and the history.
        [TestMethod]
        public void Constructor_UndoAndRedoMoveAndPass_RestoresEveryPosition()
        {
            // Arrange
            Game start = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            Game afterMove = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            afterMove.MakeMove(Move.Parse("c1"));
            Game afterPass = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            afterPass.MakeMove(Move.Parse("c1"));
            afterPass.Pass();
            SnapshotStack history = afterPass.History;
            var redo = new SnapshotStack();

            // Act
            _ = history > redo;
            var undoneOnce = new Game(history);
            _ = history > redo;
            var undoneTwice = new Game(history);
            _ = redo > history;
            var redoneOnce = new Game(history);
            _ = redo > history;
            var redoneTwice = new Game(history);

            // Assert
            Assert.AreEqual(2, undoneOnce.MoveNumber);
            Assert.IsTrue(undoneOnce.MustPass);
            Assert.AreEqual(1, undoneTwice.MoveNumber);
            Assert.AreEqual(2, redoneOnce.MoveNumber);
            Assert.AreEqual(3, redoneTwice.MoveNumber);
            AssertSameGame(afterMove, undoneOnce);
            AssertSameGame(start, undoneTwice);
            AssertSameGame(afterMove, redoneOnce);
            AssertSameGame(afterPass, redoneTwice);
            Assert.AreEqual(0, redo.Count);
        }

        // C26: A null history is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullHistory_ThrowsArgumentNullException()
        {
            // Arrange
            SnapshotStack history = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new Game(history));
        }

        // C26: An empty history is rejected with ArgumentException.
        [TestMethod]
        public void Constructor_EmptyHistory_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new Game(history));
            Assert.AreEqual(0, history.Count);
        }

        // C26: A valid move with MoveNumber increased by 2 is rejected.
        [TestMethod]
        public void Constructor_NumberSkipped_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(AfterD3Text, PlayerColor.White, 43),
            });

            // Act & Assert
            AssertRejected(history, 43);
        }

        // C26: A valid move with the same MoveNumber is rejected.
        [TestMethod]
        public void Constructor_NumberNotChanged_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(AfterD3Text, PlayerColor.White, 41),
            });

            // Act & Assert
            AssertRejected(history, 41);
        }

        // C26: A valid move after which the side to move is the same is rejected.
        [TestMethod]
        public void Constructor_SideNotChanged_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(AfterD3Text, PlayerColor.Black, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C26: A board with a placed disc and no flip is not reachable by one move and is rejected.
        [TestMethod]
        public void Constructor_UnreachableBoard_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(D3WithoutFlipText, PlayerColor.White, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C26: A board reachable only by a move of the other side is rejected.
        [TestMethod]
        public void Constructor_MoveOfOtherSide_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(AfterWhiteE3Text, PlayerColor.White, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C26: A pass of a side that has a move is rejected.
        [TestMethod]
        public void Constructor_PassWithValidMoves_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(InitialText, PlayerColor.Black, 41),
                CreateSnapshot(InitialText, PlayerColor.White, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C26: A pass after the end of the game is rejected.
        [TestMethod]
        public void Constructor_TransitionAfterGameOver_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(BlockedText, PlayerColor.White, 41),
                CreateSnapshot(BlockedText, PlayerColor.Black, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C26: An invalid transition at the bottom is rejected although all the transitions above it are valid.
        [TestMethod]
        public void Constructor_InvalidTransitionInDepth_ThrowsArgumentException()
        {
            // Arrange
            Game played = CreateGame(InitialText, PlayerColor.Black, 41);
            played.MakeMove(Move.Parse("d3"));
            played.MakeMove(Move.Parse("c3"));
            played.MakeMove(Move.Parse("c4"));
            var snapshots = (GameSnapshot[])played.History;
            snapshots[0] = CreateSnapshot(BlockedText, PlayerColor.Black, 41);
            var history = new SnapshotStack(snapshots);

            // Act & Assert
            AssertRejected(history, 42);
        }

        // C27: A stack with the initial position only gives the same game as the constructor from a snapshot.
        [TestMethod]
        public void Constructor_SingleInitialSnapshot_EqualsGameFromSnapshot()
        {
            // Arrange
            GameSnapshot snapshot = CreateSnapshot(InitialText, PlayerColor.Black, 1);
            var expected = new Game(snapshot);

            // Act
            var game = new Game(new SnapshotStack(new[] { snapshot }));

            // Assert
            AssertSameGame(expected, game);
            Assert.IsFalse(game.IsOver);
            Assert.AreEqual(1, game.MoveNumber);
        }

        // C27: A stack with any position and a number greater than 1 gives the same game as the constructor from a snapshot.
        [TestMethod]
        public void Constructor_SingleSnapshotNumber12_EqualsGameFromSnapshot()
        {
            // Arrange
            GameSnapshot snapshot = CreateSnapshot(WhiteMustPassText, PlayerColor.White, 12);
            var expected = new Game(snapshot);

            // Act
            var game = new Game(new SnapshotStack(new[] { snapshot }));

            // Assert
            AssertSameGame(expected, game);
            Assert.IsFalse(game.IsOver);
            Assert.IsTrue(game.MustPass);
            Assert.AreEqual(12, game.MoveNumber);
        }

        // C27: A stack with a finished position only gives a finished game.
        [TestMethod]
        public void Constructor_SingleFinishedSnapshot_IsOver()
        {
            // Arrange
            GameSnapshot snapshot = CreateSnapshot(FullBoardText, PlayerColor.Black, 61);
            var expected = new Game(snapshot);

            // Act
            var game = new Game(new SnapshotStack(new[] { snapshot }));

            // Assert
            AssertSameGame(expected, game);
            Assert.IsTrue(game.IsOver);
        }

        // C28: A game restored from a written and read history equals the played game.
        [TestMethod]
        public void Constructor_WrittenAndReadHistory_RestoresGame()
        {
            // Arrange
            Game played = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            played.MakeMove(Move.Parse("c1"));
            played.Pass();
            SnapshotStack read;
            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                played.History.Write(writer);
                using (var reader = new StringReader(writer.ToString()))
                {
                    read = SnapshotStack.Read(reader);
                }
            }

            // Act
            var restored = new Game(read);

            // Assert
            AssertSameGame(played, restored);
            Assert.AreEqual(3, restored.History.Count);
        }

        // C29: The side to move has no move and the opponent has one, but the board of the next snapshot is another one:
        // a forced pass must keep the board, so the history is rejected.
        [TestMethod]
        public void Constructor_ForcedPassWithChangedBoard_ThrowsArgumentException()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateSnapshot(WhiteMustPassText, PlayerColor.White, 41),
                CreateSnapshot(PassScenarioText, PlayerColor.Black, 42),
            });

            // Act & Assert
            AssertRejected(history, 42);
        }

        // Builds a board from text in the Board.ToString format.
        private static Board CreateBoard(string text)
        {
            string[] lines = text.Split('\n');
            var board = new Board();
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    char symbol = lines[row][column];
                    if (symbol == 'B')
                    {
                        board[row, column] = PlayerColor.Black;
                    }
                    else if (symbol == 'W')
                    {
                        board[row, column] = PlayerColor.White;
                    }
                }
            }

            return board;
        }

        private static GameSnapshot CreateSnapshot(string text, PlayerColor sideToMove, int moveNumber)
        {
            return CreateBoard(text).ToSnapshot(sideToMove, moveNumber);
        }

        // Creates a game from a board in the Board.ToString format, the side to move and MoveNumber.
        private static Game CreateGame(string text, PlayerColor sideToMove, int moveNumber)
        {
            return new Game(CreateSnapshot(text, sideToMove, moveNumber));
        }

        // History of a game after d3 and c3: three snapshots, black to move has c4.
        private static SnapshotStack CreateHistoryOfThree()
        {
            var game = new Game();
            game.MakeMove(Move.Parse("d3"));
            game.MakeMove(Move.Parse("c3"));
            return game.History;
        }

        // Checks that two games have the same position, side, number, state and history.
        private static void AssertSameGame(Game expected, Game actual)
        {
            Assert.AreEqual(expected.Board.ToString(), actual.Board.ToString());
            Assert.AreEqual(expected.SideToMove, actual.SideToMove);
            Assert.AreEqual(expected.MoveNumber, actual.MoveNumber);
            Assert.AreEqual(expected.Current, actual.Current);
            Assert.AreEqual(expected.IsOver, actual.IsOver);
            Assert.AreEqual(expected.MustPass, actual.MustPass);
            Assert.IsTrue(expected.History == actual.History);
        }

        // Checks that the history is rejected with the number of the snapshot in the message and is not changed.
        private static void AssertRejected(SnapshotStack history, int moveNumber)
        {
            var before = new SnapshotStack(history);
            ArgumentException exception = Assert.ThrowsException<ArgumentException>(() => new Game(history));
            StringAssert.Contains(exception.Message, moveNumber.ToString(CultureInfo.InvariantCulture));
            Assert.IsTrue(before == history);
        }
    }
}
