using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class GameUnitTest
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

        // C10: A new game starts from the initial position with black to move and MoveNumber 1.
        [TestMethod]
        public void Constructor_Default_InitialPositionBlackToMoveNumberOne()
        {
            // Arrange

            // Act
            var game = new Game();

            // Assert
            Assert.AreEqual(InitialText, game.Board.ToString());
            Assert.AreEqual(PlayerColor.Black, game.SideToMove);
            Assert.AreEqual(1, game.MoveNumber);
            Assert.IsFalse(game.IsOver);
            Assert.IsFalse(game.MustPass);
            Assert.AreEqual(1, game.History.Count);
            Assert.AreEqual(Board.CreateInitial().ToSnapshot(PlayerColor.Black, 1), game.Current);
        }

        // C10: The valid moves of a new game are the 4 moves of black in the initial position.
        [TestMethod]
        public void GetValidMoves_NewGame_ReturnsD3C4F5E6()
        {
            // Arrange
            var game = new Game();

            // Act
            Move[] moves = game.GetValidMoves();

            // Assert
            CollectionAssert.AreEqual(
                new[] { Move.Parse("d3"), Move.Parse("c4"), Move.Parse("f5"), Move.Parse("e6") },
                moves);
        }

        // C10: A move from the initial position applies the rules, passes the turn and gives MoveNumber 2.
        [TestMethod]
        public void MakeMove_InitialD3_UpdatesBoardTurnAndNumber()
        {
            // Arrange
            var game = new Game();

            // Act
            game.MakeMove(Move.Parse("d3"));

            // Assert
            Assert.AreEqual(AfterD3Text, game.Board.ToString());
            Assert.AreEqual(PlayerColor.White, game.SideToMove);
            Assert.AreEqual(2, game.MoveNumber);
            Assert.AreEqual(2, game.History.Count);
            Assert.AreEqual(CreateBoard(AfterD3Text).ToSnapshot(PlayerColor.White, 2), game.Current);
        }

        // C10: Start (MoveNumber 1), a move (2) and a forced pass (3); history snapshots have the same numbers.
        [TestMethod]
        public void MakeMoveThenPass_StartPosition_MoveNumbersOneTwoThree()
        {
            // Arrange
            Game game = CreateGame(PassScenarioText, PlayerColor.Black, 1);
            int start = game.MoveNumber;

            // Act
            game.MakeMove(Move.Parse("c1"));
            int afterMove = game.MoveNumber;
            bool mustPass = game.MustPass;
            game.Pass();
            int afterPass = game.MoveNumber;

            // Assert
            Assert.AreEqual(1, start);
            Assert.AreEqual(2, afterMove);
            Assert.IsTrue(mustPass);
            Assert.AreEqual(3, afterPass);
            Assert.AreEqual(PlayerColor.Black, game.SideToMove);
            SnapshotStack history = game.History;
            Assert.AreEqual(3, history.Count);
            Assert.AreEqual(3, history[0].MoveNumber);
            Assert.AreEqual(2, history[1].MoveNumber);
            Assert.AreEqual(1, history[2].MoveNumber);
            Assert.AreEqual((sbyte)1, history[0].SideToMove);
            Assert.AreEqual((sbyte)-1, history[1].SideToMove);
            Assert.AreEqual((sbyte)1, history[2].SideToMove);
        }

        // C05: A move to an occupied cell throws ArgumentException without changes and without Changed.
        [TestMethod]
        public void MakeMove_OccupiedCell_ThrowsArgumentExceptionWithoutChanges()
        {
            // Arrange
            var game = new Game();
            int changed = 0;
            game.Changed += (sender, e) => changed++;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => game.MakeMove(Move.Parse("d4")));
            AssertGame(game, InitialText, PlayerColor.Black, 1, 1);
            Assert.AreEqual(0, changed);
        }

        // C05: A move to an empty cell without flips throws ArgumentException without changes and without Changed.
        [TestMethod]
        public void MakeMove_EmptyCellWithoutFlips_ThrowsArgumentExceptionWithoutChanges()
        {
            // Arrange
            var game = new Game();
            int changed = 0;
            game.Changed += (sender, e) => changed++;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => game.MakeMove(Move.Parse("a1")));
            AssertGame(game, InitialText, PlayerColor.Black, 1, 1);
            Assert.AreEqual(0, changed);
        }

        // C06: The side to move has no move and the opponent has one: MustPass is true and the game is not over.
        [TestMethod]
        public void MustPass_WhiteHasNoMove_ReturnsTrue()
        {
            // Arrange
            Game game = CreateGame(WhiteMustPassText, PlayerColor.White, 4);

            // Act
            bool mustPass = game.MustPass;

            // Assert
            Assert.IsTrue(mustPass);
            Assert.IsFalse(game.IsOver);
            Assert.AreEqual(0, game.GetValidMoves().Length);
        }

        // C06: MakeMove when the side must pass throws InvalidOperationException without changes and without Changed.
        [TestMethod]
        public void MakeMove_MustPass_ThrowsInvalidOperationException()
        {
            // Arrange
            Game game = CreateGame(WhiteMustPassText, PlayerColor.White, 4);
            int changed = 0;
            game.Changed += (sender, e) => changed++;

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.MakeMove(Move.Parse("d1")));
            AssertGame(game, WhiteMustPassText, PlayerColor.White, 4, 1);
            Assert.AreEqual(0, changed);
        }

        // C06: A forced pass passes the turn, adds 1 to MoveNumber and to the history and raises Changed once.
        [TestMethod]
        public void Pass_MustPass_PassesTurnAndRaisesChangedOnce()
        {
            // Arrange
            Game game = CreateGame(WhiteMustPassText, PlayerColor.White, 4);
            int changed = 0;
            game.Changed += (sender, e) => changed++;

            // Act
            game.Pass();

            // Assert
            AssertGame(game, WhiteMustPassText, PlayerColor.Black, 5, 2);
            Assert.AreEqual(1, changed);
            Assert.IsFalse(game.MustPass);
            Assert.AreEqual(CreateBoard(WhiteMustPassText).ToSnapshot(PlayerColor.Black, 5), game.Current);
        }

        // C07: Pass when the side to move has a move throws InvalidOperationException; the game is unchanged.
        [TestMethod]
        public void Pass_SideHasMove_ThrowsInvalidOperationException()
        {
            // Arrange
            var game = new Game();
            int changed = 0;
            game.Changed += (sender, e) => changed++;

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.Pass());
            AssertGame(game, InitialText, PlayerColor.Black, 1, 1);
            Assert.AreEqual(0, changed);
        }

        // C08: A game on a full board is over and does not require a pass.
        [TestMethod]
        public void IsOver_FullBoard_TrueAndMustPassFalse()
        {
            // Arrange
            Game game = CreateGame(FullBoardText, PlayerColor.Black, 61);

            // Act
            bool over = game.IsOver;

            // Assert
            Assert.IsTrue(over);
            Assert.IsFalse(game.MustPass);
        }

        // C08: MakeMove in a game over on a full board throws InvalidOperationException.
        [TestMethod]
        public void MakeMove_FullBoard_ThrowsInvalidOperationException()
        {
            // Arrange
            Game game = CreateGame(FullBoardText, PlayerColor.Black, 61);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.MakeMove(Move.Parse("a1")));
            AssertGame(game, FullBoardText, PlayerColor.Black, 61, 1);
        }

        // C08: Pass in a game over on a full board throws InvalidOperationException.
        [TestMethod]
        public void Pass_FullBoard_ThrowsInvalidOperationException()
        {
            // Arrange
            Game game = CreateGame(FullBoardText, PlayerColor.Black, 61);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.Pass());
            AssertGame(game, FullBoardText, PlayerColor.Black, 61, 1);
        }

        // C08: A game with empty cells and no moves for either side is over and does not require a pass.
        [TestMethod]
        public void IsOver_NoMovesWithEmptyCells_TrueAndMustPassFalse()
        {
            // Arrange
            Game game = CreateGame(BlockedText, PlayerColor.White, 10);

            // Act
            bool over = game.IsOver;

            // Assert
            Assert.IsTrue(over);
            Assert.IsFalse(game.MustPass);
        }

        // C08: MakeMove in a game over with empty cells throws InvalidOperationException.
        [TestMethod]
        public void MakeMove_NoMovesWithEmptyCells_ThrowsInvalidOperationException()
        {
            // Arrange
            Game game = CreateGame(BlockedText, PlayerColor.White, 10);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.MakeMove(Move.Parse("c1")));
            AssertGame(game, BlockedText, PlayerColor.White, 10, 1);
        }

        // C08: Pass in a game over with empty cells throws InvalidOperationException.
        [TestMethod]
        public void Pass_NoMovesWithEmptyCells_ThrowsInvalidOperationException()
        {
            // Arrange
            Game game = CreateGame(BlockedText, PlayerColor.White, 10);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => game.Pass());
            AssertGame(game, BlockedText, PlayerColor.White, 10, 1);
        }

        // C11: Changed is raised once after a successful move; the handler sees the new MoveNumber and SideToMove.
        [TestMethod]
        public void Changed_SuccessfulMove_RaisedOnceAfterUpdate()
        {
            // Arrange
            var game = new Game();
            int changed = 0;
            object observedSender = null;
            int observedNumber = 0;
            PlayerColor observedSide = PlayerColor.Black;
            game.Changed += (sender, e) =>
            {
                changed++;
                observedSender = sender;
                observedNumber = game.MoveNumber;
                observedSide = game.SideToMove;
            };

            // Act
            game.MakeMove(Move.Parse("f5"));

            // Assert
            Assert.AreEqual(1, changed);
            Assert.AreSame(game, observedSender);
            Assert.AreEqual(2, observedNumber);
            Assert.AreEqual(PlayerColor.White, observedSide);
        }

        // C11: Changed is raised once after a successful pass; the handler sees the new MoveNumber and SideToMove.
        [TestMethod]
        public void Changed_SuccessfulPass_RaisedOnceAfterUpdate()
        {
            // Arrange
            Game game = CreateGame(WhiteMustPassText, PlayerColor.White, 4);
            int changed = 0;
            int observedNumber = 0;
            PlayerColor observedSide = PlayerColor.White;
            game.Changed += (sender, e) =>
            {
                changed++;
                observedNumber = game.MoveNumber;
                observedSide = game.SideToMove;
            };

            // Act
            game.Pass();

            // Assert
            Assert.AreEqual(1, changed);
            Assert.AreEqual(5, observedNumber);
            Assert.AreEqual(PlayerColor.Black, observedSide);
        }

        // C11: Two successful moves raise Changed twice; a rejected move does not raise it.
        [TestMethod]
        public void Changed_TwoMovesAndRejectedMove_RaisedTwice()
        {
            // Arrange
            var game = new Game();
            int changed = 0;
            game.Changed += (sender, e) => changed++;
            game.MakeMove(Move.Parse("d3"));
            game.MakeMove(Move.Parse("c3"));

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => game.MakeMove(Move.Parse("h8")));
            Assert.AreEqual(2, changed);
            Assert.AreEqual(3, game.MoveNumber);
        }

        // C15: The constructor from a snapshot rejects null with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullSnapshot_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new Game(null));
        }

        // C16: A game from a snapshot takes the board, the side to move and MoveNumber from it; the history has 1 snapshot.
        [TestMethod]
        public void Constructor_Snapshot_TakesBoardSideAndNumber()
        {
            // Arrange
            GameSnapshot snapshot = CreateBoard(AfterD3Text).ToSnapshot(PlayerColor.White, 12);

            // Act
            var game = new Game(snapshot);

            // Assert
            Assert.AreEqual(AfterD3Text, game.Board.ToString());
            Assert.AreEqual(PlayerColor.White, game.SideToMove);
            Assert.AreEqual(12, game.MoveNumber);
            Assert.AreEqual(1, game.History.Count);
            Assert.AreEqual(snapshot, game.Current);
            Assert.AreEqual(snapshot, game.History[0]);
        }

        // C17: Changing the board returned by Game.Board does not change the game.
        [TestMethod]
        public void Board_ChangeReturnedBoard_GameUnchanged()
        {
            // Arrange
            var game = new Game();
            Board board = game.Board;

            // Act
            board[0, 0] = PlayerColor.White;
            board[3, 3] = null;

            // Assert
            Assert.AreEqual(InitialText, game.Board.ToString());
            Assert.AreEqual(4, game.GetValidMoves().Length);
        }

        // C17: Changing the array returned by GetValidMoves does not change the game.
        [TestMethod]
        public void GetValidMoves_ChangeReturnedArray_GameUnchanged()
        {
            // Arrange
            var game = new Game();
            Move[] moves = game.GetValidMoves();

            // Act
            moves[0] = Move.Parse("a1");

            // Assert
            Assert.AreEqual(Move.Parse("d3"), game.GetValidMoves()[0]);
        }

        // C17: Changing the copy returned by History does not change the game history.
        [TestMethod]
        public void History_ChangeReturnedCopy_GameUnchanged()
        {
            // Arrange
            var game = new Game();
            game.MakeMove(Move.Parse("d3"));
            SnapshotStack history = game.History;
            var other = new SnapshotStack();

            // Act
            GameSnapshot moved = history > other;

            // Assert
            Assert.AreEqual(1, history.Count);
            Assert.AreEqual(2, game.History.Count);
            Assert.AreSame(moved, game.Current);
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

        // Creates a game from a board in the Board.ToString format, the side to move and MoveNumber.
        private static Game CreateGame(string text, PlayerColor sideToMove, int moveNumber)
        {
            return new Game(CreateBoard(text).ToSnapshot(sideToMove, moveNumber));
        }

        // Checks the board, the side to move, MoveNumber and the history size of a game.
        private static void AssertGame(Game game, string boardText, PlayerColor sideToMove, int moveNumber, int historyCount)
        {
            Assert.AreEqual(boardText, game.Board.ToString());
            Assert.AreEqual(sideToMove, game.SideToMove);
            Assert.AreEqual(moveNumber, game.MoveNumber);
            Assert.AreEqual(historyCount, game.History.Count);
            Assert.AreEqual(moveNumber, game.Current.MoveNumber);
        }
    }
}
