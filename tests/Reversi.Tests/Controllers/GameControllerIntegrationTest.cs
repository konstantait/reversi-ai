using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Controllers;
using Reversi.Core;
using Reversi.History;

namespace Reversi.Tests.Controllers
{
    [TestClass]
    public class GameControllerIntegrationTest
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

        // AfterD3Text after white c3, which flips d4.
        private const string AfterD3C3Text =
            "........\n" +
            "........\n" +
            "..WB....\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move: c1 flips b1, then white must pass, then black f8 flips g8 and ends the game 6:0.
        private const string PassText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // White to move must pass; black has f8.
        private const string WhiteMustPassText =
            "BBB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // White to move has c4 only; then black c1, a forced pass of white, black f6, and white has moves again.
        private const string BlockText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "WB......\n" +
            ".....W..\n" +
            "......WB\n" +
            "........\n" +
            "........";

        // Black to move: c1 ends the game 3:0.
        private const string BlackWinsText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........";

        // Black to move: c1 ends the game 3:4.
        private const string WhiteWinsText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W\n" +
            ".......W\n" +
            ".......W\n" +
            ".......W";

        // Black to move: c1 ends the game 3:3.
        private const string DrawText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W\n" +
            ".......W\n" +
            ".......W";

        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        private string folder;

        [TestInitialize]
        public void Initialize()
        {
            ModelRegistry.Instance.Reset();
            folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
        }

        [TestCleanup]
        public void Cleanup()
        {
            ModelRegistry.Instance.Reset();
            Directory.Delete(folder, true);
        }

        // J02: The constructor with one parameter rejects a null view.
        [TestMethod]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new GameController(null));
        }

        // J02: The constructor with factories rejects a null view.
        [TestMethod]
        public void Constructor_NullViewWithFactories_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => new GameController(null, (level, color) => new GreedyPlayer(color), () => new HeuristicEvaluator()));
        }

        // J02: The constructor rejects a null factory of the opponent.
        [TestMethod]
        public void Constructor_NullOpponentFactory_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => new GameController(new FakeGameView(), null, () => new HeuristicEvaluator()));
        }

        // J02: The constructor rejects a null factory of the analysis evaluator.
        [TestMethod]
        public void Constructor_NullEvaluatorFactory_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => new GameController(new FakeGameView(), (level, color) => new GreedyPlayer(color), null));
        }

        // J02: After the creation there is no game: State and History are null, the operation is completed, the view is not called.
        [TestMethod]
        public void Constructor_NoGame_StateAndHistoryAreNull()
        {
            // Arrange
            var view = new FakeGameView();

            // Act
            var controller = new GameController(view);

            // Assert
            Assert.IsNull(controller.State);
            Assert.IsTrue(controller.History == null);
            Assert.IsTrue(controller.CurrentOperation.IsCompleted);
            Assert.AreEqual(0, view.Calls.Count);
        }

        // J02: Before the first game the actions do nothing, the view is not called and no file is written.
        [TestMethod]
        public void Actions_BeforeFirstGame_DoNothing()
        {
            // Arrange
            var harness = new Harness();
            string path = NewPath();

            // Act
            harness.Controller.MakeMove(Move.Parse("d3"));
            harness.Controller.Undo();
            harness.Controller.Redo();
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();
            harness.Controller.SaveGame(path);

            // Assert
            Assert.IsNull(harness.Controller.State);
            Assert.IsTrue(harness.Controller.History == null);
            Assert.IsTrue(harness.Controller.CurrentOperation.IsCompleted);
            Assert.AreEqual(0, harness.View.Calls.Count);
            Assert.IsFalse(File.Exists(path));
        }

        // J03: A new game of a black human: one ShowState with the initial position, 4 moves, no calculation.
        [TestMethod]
        public void NewGame_HumanBlack_ShowsInitialPositionOnce()
        {
            // Arrange
            var harness = new Harness();

            // Act
            harness.Controller.NewGame(PlayerColor.Black, Level(1));

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Assert.AreEqual(PlayerColor.Black, state.HumanColor);
            CollectionAssert.AreEqual(Moves("d3", "c4", "f5", "e6"), state.ValidMoves);
            Assert.IsNull(state.LastMove);
            Assert.AreEqual(0, state.Flips.Length);
            Assert.IsFalse(state.IsOver);
            Assert.IsFalse(state.CanUndo);
            Assert.IsFalse(state.CanRedo);
            Assert.IsTrue(state.CanAnalyze);
            Assert.AreEqual(1, harness.Controller.History.Count);
            Assert.IsTrue(harness.Controller.CurrentOperation.IsCompleted);
            Assert.AreEqual(0, harness.ChooseCalls);
        }

        // J03: A new game of a white human: one ShowState with the running calculation of the computer.
        [TestMethod]
        public void NewGame_HumanWhite_ShowsThinkingComputer()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("d3");

            // Act
            harness.Controller.NewGame(PlayerColor.White, Level(1));

            // Assert
            turn.AwaitStarted();
            CollectionAssert.AreEqual(new[] { "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, InitialText, PlayerColor.Black, 1, "Computer (Black) is thinking...", true);
            Assert.AreEqual(PlayerColor.White, state.HumanColor);
            Assert.AreEqual(0, state.ValidMoves.Length);
            Assert.IsFalse(state.CanUndo);
            Assert.IsFalse(state.CanAnalyze);
            Assert.IsFalse(harness.Controller.CurrentOperation.IsCompleted);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
        }

        // J03: After the calculation the first move of the computer is made; there is still nothing to undo.
        [TestMethod]
        public void NewGame_HumanWhite_ComputerMovesFirst()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("d3");

            // Act
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            Finish(harness.Controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3Text, PlayerColor.White, 2, "Your move (White)", false);
            Assert.AreEqual(Move.Parse("d3"), state.LastMove);
            CollectionAssert.AreEqual(Moves("d4"), state.Flips);
            CollectionAssert.AreEqual(Moves("c3", "e3", "c5"), state.ValidMoves);
            Assert.IsFalse(state.CanUndo);
        }

        // J03: The opponent is created once per game, with the chosen level and the colour opposite to the human.
        [TestMethod]
        public void NewGame_Level_CreatesOpponentOfOppositeColorOnce()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("c3");
            harness.Add("e3");

            // Act
            harness.Controller.NewGame(PlayerColor.Black, Level(2));
            Play(harness.Controller, "d3", "c4");

            // Assert
            CollectionAssert.AreEqual(new[] { "2. Alpha-beta, depth 4 White" }, harness.Created);
            Assert.AreEqual(2, harness.ChooseCalls);
        }

        // J04: A null level during a game is rejected; the game is not changed and the view is not called.
        [TestMethod]
        public void NewGame_NullLevelDuringGame_ThrowsAndKeepsGame()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            Seen before = harness.Remember();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => harness.Controller.NewGame(PlayerColor.White, null));
            harness.AssertUnchanged(before);
        }

        // J04: An unknown colour during a game is rejected; the game is not changed and the view is not called.
        [TestMethod]
        public void NewGame_UnknownColorDuringGame_ThrowsAndKeepsGame()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            Seen before = harness.Remember();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => harness.Controller.NewGame((PlayerColor)0, Level(1)));
            harness.AssertUnchanged(before);
        }

        // J04: LoadGame rejects a null level the same way: it is an error of the caller, the view does not show it.
        [TestMethod]
        public void LoadGame_NullLevelDuringGame_ThrowsAndKeepsGame()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            string path = WritePosition(PassText, PlayerColor.Black, 1);
            Seen before = harness.Remember();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => harness.Controller.LoadGame(path, PlayerColor.Black, null));
            harness.AssertUnchanged(before);
        }

        // J04: LoadGame rejects an unknown colour the same way.
        [TestMethod]
        public void LoadGame_UnknownColorDuringGame_ThrowsAndKeepsGame()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            string path = WritePosition(PassText, PlayerColor.Black, 1);
            Seen before = harness.Remember();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => harness.Controller.LoadGame(path, (PlayerColor)0, Level(1)));
            harness.AssertUnchanged(before);
        }

        // J05: A move of the human is shown by one ShowState with the position, LastMove, Flips and the running calculation.
        [TestMethod]
        public void MakeMove_ValidMove_ShowsMoveAndCalculationTogether()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));

            // Act
            harness.Controller.MakeMove(Move.Parse("d3"));

            // Assert
            turn.AwaitStarted();
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3Text, PlayerColor.White, 2, "Computer (White) is thinking...", true);
            Assert.AreEqual(Move.Parse("d3"), state.LastMove);
            CollectionAssert.AreEqual(Moves("d4"), state.Flips);
            Assert.AreEqual(0, state.ValidMoves.Length);
            Assert.IsTrue(state.CanUndo);
            Assert.AreEqual(AfterD3Text, turn.Board);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
        }

        // J05: The move of the computer is shown by one more ShowState with its own LastMove and Flips.
        [TestMethod]
        public void ComputerMove_AfterHumanMove_ShowsItsFlips()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));

            // Act
            harness.Controller.MakeMove(Move.Parse("d3"));
            Finish(harness.Controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState", "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.AreEqual(Move.Parse("c3"), state.LastMove);
            CollectionAssert.AreEqual(Moves("d4"), state.Flips);
        }

        // J05: State keeps LastMove of the shown move, but its Flips are empty.
        [TestMethod]
        public void State_AfterMove_HasLastMoveAndNoFlips()
        {
            // Arrange
            Harness harness = AfterFirstExchange();

            // Act
            GameViewState state = harness.Controller.State;

            // Assert
            AssertState(state, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.AreEqual(Move.Parse("c3"), state.LastMove);
            Assert.AreEqual(0, state.Flips.Length);
        }

        // J05: The next calls of the view for the same position keep LastMove and have no Flips.
        [TestMethod]
        public void ShowState_AnalysisAfterMove_HasNoFlips()
        {
            // Arrange
            Harness harness = AfterFirstExchange();

            // Act
            harness.Controller.RequestAnalysis();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            List<GameViewState> states = harness.View.States;
            Assert.AreEqual(5, states.Count);
            foreach (GameViewState state in states.Skip(3))
            {
                Assert.AreEqual(Move.Parse("c3"), state.LastMove);
                Assert.AreEqual(0, state.Flips.Length);
            }
        }

        // J05: The board, the arrays and the history given out are copies: their changes do not reach the game.
        [TestMethod]
        public void State_ReturnedObjectsChanged_GameUnchanged()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            GameViewState state = harness.View.LastState;

            // Act
            state.Board[0, 0] = PlayerColor.White;
            state.ValidMoves[0] = Move.Parse("h8");
            state.Flips[0] = Move.Parse("h8");
            _ = harness.Controller.History > new SnapshotStack();

            // Assert
            Assert.AreEqual(AfterD3C3Text, state.Board.ToString());
            Assert.AreNotEqual(Move.Parse("h8"), state.ValidMoves[0]);
            Assert.AreEqual(Move.Parse("d4"), state.Flips[0]);
            Assert.AreEqual(3, harness.Controller.History.Count);
        }

        // J06: A cell without a valid move is ignored.
        [TestMethod]
        public void MakeMove_InvalidCell_Ignored()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            Seen before = harness.Remember();

            // Act
            harness.Controller.MakeMove(Move.Parse("a1"));

            // Assert
            harness.AssertUnchanged(before);
        }

        // J06: A move during the calculation of the computer is ignored, also when it is valid for the computer;
        // the calculation is not cancelled.
        [TestMethod]
        public void MakeMove_ComputerThinking_Ignored()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Seen before = harness.Remember();

            // Act
            harness.Controller.MakeMove(Move.Parse("e3"));

            // Assert
            harness.AssertUnchanged(before);
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(Move.Parse("c3"), harness.Controller.State.LastMove);
        }

        // J06: A move after the end of the game is ignored.
        [TestMethod]
        public void MakeMove_GameOver_Ignored()
        {
            // Arrange
            Harness harness = Loaded(BlackWinsText, PlayerColor.Black, PlayerColor.Black);
            harness.Controller.MakeMove(Move.Parse("c1"));
            Seen before = harness.Remember();

            // Act
            harness.Controller.MakeMove(Move.Parse("d1"));

            // Assert
            Assert.IsTrue(before.State.IsOver);
            harness.AssertUnchanged(before);
        }

        // J07: The forced pass of the computer is made at once: one ShowState, numbers + 1 for the move and the pass.
        [TestMethod]
        public void MakeMove_ComputerMustPass_PassesAndReturnsTurn()
        {
            // Arrange
            Harness harness = Loaded(PassText, PlayerColor.Black, PlayerColor.Black);
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.MakeMove(Move.Parse("c1"));

            // Assert
            Assert.AreEqual(calls + 1, harness.View.Calls.Count);
            GameViewState state = harness.View.LastState;
            AssertState(state, WhiteMustPassText, PlayerColor.Black, 3, "White passes. Your move (Black)", false);
            Assert.AreEqual(Move.Parse("c1"), state.LastMove);
            CollectionAssert.AreEqual(Moves("b1"), state.Flips);
            CollectionAssert.AreEqual(Moves("f8"), state.ValidMoves);
            Assert.AreEqual(3, harness.Controller.History.Count);
            Assert.AreEqual(0, harness.ChooseCalls);
        }

        // J07: The forced pass of the human is made at once, and the next calculation of the computer starts:
        // one ShowState for the move of the computer, the pass and the start.
        [TestMethod]
        public void ComputerMove_HumanMustPass_PassesAndComputerThinksAgain()
        {
            // Arrange
            var harness = new Harness();
            Turn first = harness.AddHeld("c1");
            Turn second = harness.AddHeld("f8");
            harness.Controller.LoadGame(WritePosition(PassText, PlayerColor.Black, 1), PlayerColor.White, Level(1));
            Task operation = harness.Controller.CurrentOperation;
            int calls = harness.View.Calls.Count;

            // Act
            first.Release();
            Finish(operation);

            // Assert
            second.AwaitStarted();
            Assert.AreEqual(calls + 1, harness.View.Calls.Count);
            GameViewState state = harness.View.LastState;
            AssertState(state, WhiteMustPassText, PlayerColor.Black, 3, "White passes. Computer (Black) is thinking...", true);
            Assert.AreEqual(Move.Parse("c1"), state.LastMove);
            CollectionAssert.AreEqual(Moves("b1"), state.Flips);
            Assert.AreNotSame(operation, harness.Controller.CurrentOperation);
            second.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual("Game over: Black wins 6:0", harness.View.LastState.Status);
        }

        // J07: A loaded position with a forced pass of the human: the pass is made during the loading, without a last move.
        [TestMethod]
        public void LoadGame_HumanMustPass_PassesAtOnce()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("f8");
            string path = WritePosition(WhiteMustPassText, PlayerColor.White, 1);

            // Act
            harness.Controller.LoadGame(path, PlayerColor.White, Level(1));

            // Assert
            turn.AwaitStarted();
            CollectionAssert.AreEqual(new[] { "ShowState" }, harness.View.Calls);
            GameViewState state = harness.View.LastState;
            AssertState(state, WhiteMustPassText, PlayerColor.Black, 2, "White passes. Computer (Black) is thinking...", true);
            Assert.IsNull(state.LastMove);
            Assert.AreEqual(0, state.Flips.Length);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
        }

        // J07: The note about the pass stays during the analysis of the same position.
        [TestMethod]
        public void PassNote_DuringAnalysis_Stays()
        {
            // Arrange
            Harness harness = Loaded(PassText, PlayerColor.Black, PlayerColor.Black);
            harness.Controller.MakeMove(Move.Parse("c1"));
            int states = harness.View.States.Count;

            // Act
            harness.Controller.RequestAnalysis();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(
                new[] { "White passes. Analyzing...", "White passes. Your move (Black)" },
                harness.View.States.Skip(states).Select(state => state.Status).ToArray());
        }

        // J07: The next move removes the note about the pass.
        [TestMethod]
        public void PassNote_AfterNextMove_Removed()
        {
            // Arrange
            Harness harness = Loaded(PassText, PlayerColor.Black, PlayerColor.Black);
            harness.Controller.MakeMove(Move.Parse("c1"));

            // Act
            harness.Controller.MakeMove(Move.Parse("f8"));

            // Assert
            Assert.AreEqual("Game over: Black wins 6:0", harness.View.LastState.Status);
        }

        // J07: Undo and redo remove the note about the pass.
        [TestMethod]
        public void PassNote_AfterUndoAndRedo_Removed()
        {
            // Arrange
            Harness harness = Loaded(PassText, PlayerColor.Black, PlayerColor.Black);
            harness.Controller.MakeMove(Move.Parse("c1"));

            // Act
            harness.Controller.Undo();
            string undone = harness.View.LastState.Status;
            harness.Controller.Redo();
            string redone = harness.View.LastState.Status;

            // Assert
            Assert.AreEqual("Your move (Black)", undone);
            Assert.AreEqual("Your move (Black)", redone);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
        }

        // J08: A full game of a black human against the real level 1.
        [TestMethod]
        public void FullGame_Level1HumanBlack_ReachesValidEnd()
        {
            // Arrange, Act & Assert
            AssertFullGame(PlayerColor.Black, 1);
        }

        // J08: A full game of a white human against the real level 1.
        [TestMethod]
        public void FullGame_Level1HumanWhite_ReachesValidEnd()
        {
            // Arrange, Act & Assert
            AssertFullGame(PlayerColor.White, 1);
        }

        // J08: A full game of a black human against the real level 3.
        [TestMethod]
        public void FullGame_Level3HumanBlack_ReachesValidEnd()
        {
            // Arrange, Act & Assert
            AssertFullGame(PlayerColor.Black, 3);
        }

        // J08: A full game of a white human against the real level 3.
        [TestMethod]
        public void FullGame_Level3HumanWhite_ReachesValidEnd()
        {
            // Arrange, Act & Assert
            AssertFullGame(PlayerColor.White, 3);
        }

        // J09: The status line of a game won by black.
        [TestMethod]
        public void Status_BlackWins_ShowsScore()
        {
            // Arrange, Act & Assert
            AssertResult(BlackWinsText, "Game over: Black wins 3:0");
        }

        // J09: The status line of a game won by white: the discs of black are first.
        [TestMethod]
        public void Status_WhiteWins_ShowsScore()
        {
            // Arrange, Act & Assert
            AssertResult(WhiteWinsText, "Game over: White wins 3:4");
        }

        // J09: The status line of a draw.
        [TestMethod]
        public void Status_Draw_ShowsScore()
        {
            // Arrange, Act & Assert
            AssertResult(DrawText, "Game over: draw 3:3");
        }

        // J10: Undo of one exchange returns the initial position without a last move, flips or a calculation.
        [TestMethod]
        public void Undo_OneExchange_RestoresInitialPosition()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.Undo();

            // Assert
            Assert.AreEqual(calls + 1, harness.View.Calls.Count);
            GameViewState state = harness.View.LastState;
            AssertState(state, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Assert.IsNull(state.LastMove);
            Assert.AreEqual(0, state.Flips.Length);
            Assert.IsFalse(state.CanUndo);
            Assert.IsTrue(state.CanRedo);
            Assert.IsTrue(new Game().History == harness.Controller.History);
            Assert.AreEqual(1, harness.ChooseCalls);
        }

        // J10: Redo of one exchange returns the position, the turn, the number and the history without a last move.
        [TestMethod]
        public void Redo_OneExchange_RestoresPosition()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            SnapshotStack history = harness.Controller.History;
            harness.Controller.Undo();
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.Redo();

            // Assert
            Assert.AreEqual(calls + 1, harness.View.Calls.Count);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.IsNull(state.LastMove);
            Assert.AreEqual(0, state.Flips.Length);
            Assert.IsTrue(state.CanUndo);
            Assert.IsFalse(state.CanRedo);
            Assert.IsTrue(history == harness.Controller.History);
            Assert.AreEqual(1, harness.ChooseCalls);
        }

        // J10: Four exchanges against GreedyPlayer are undone to the start and redone step by step: every history on the way
        // back equals the one on the way forward, and the view gets no moves.
        [TestMethod]
        public void UndoAndRedo_SeveralExchanges_RestoreEveryPosition()
        {
            // Arrange
            var harness = new Harness { Opponent = color => new GreedyPlayer(color) };
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            var histories = new List<SnapshotStack> { harness.Controller.History };
            for (int exchange = 0; exchange < 4; exchange++)
            {
                harness.Controller.MakeMove(harness.Controller.State.ValidMoves[0]);
                WaitForHuman(harness.Controller);
                histories.Add(harness.Controller.History);
            }

            int states = harness.View.States.Count;
            var undone = new List<SnapshotStack> { harness.Controller.History };
            var redone = new List<SnapshotStack>();

            // Act
            while (harness.Controller.State.CanUndo)
            {
                harness.Controller.Undo();
                undone.Insert(0, harness.Controller.History);
            }

            redone.Add(harness.Controller.History);
            while (harness.Controller.State.CanRedo)
            {
                harness.Controller.Redo();
                redone.Add(harness.Controller.History);
            }

            // Assert
            CollectionAssert.AreEqual(histories, undone);
            CollectionAssert.AreEqual(histories, redone);
            Assert.AreEqual(states + 8, harness.View.States.Count);
            foreach (GameViewState state in harness.View.States.Skip(states))
            {
                Assert.IsNull(state.LastMove);
                Assert.AreEqual(0, state.Flips.Length);
                Assert.IsFalse(state.IsBusy);
            }
        }

        // J11: After a pass of the human the computer made two moves in a row: undo takes the whole block of 4 transitions.
        [TestMethod]
        public void Undo_BlockWithPass_TakesWholeBlock()
        {
            // Arrange
            Harness harness = AfterBlock();
            Assert.AreEqual(5, harness.Controller.State.MoveNumber);

            // Act
            harness.Controller.Undo();

            // Assert
            GameViewState state = harness.Controller.State;
            AssertState(state, BlockText, PlayerColor.White, 1, "Your move (White)", false);
            Assert.AreEqual(1, harness.Controller.History.Count);
            Assert.IsFalse(state.CanUndo);
            Assert.IsTrue(state.CanRedo);
        }

        // J11: Redo returns exactly the block taken by undo.
        [TestMethod]
        public void Redo_BlockWithPass_ReturnsWholeBlock()
        {
            // Arrange
            Harness harness = AfterBlock();
            SnapshotStack history = harness.Controller.History;
            harness.Controller.Undo();

            // Act
            harness.Controller.Redo();

            // Assert
            Assert.IsTrue(history == harness.Controller.History);
            Assert.AreEqual(5, harness.Controller.State.MoveNumber);
            Assert.AreEqual("Your move (White)", harness.Controller.State.Status);
            Assert.IsFalse(harness.Controller.State.CanRedo);
            Assert.AreEqual(2, harness.ChooseCalls);
        }

        // J12: Undo during the calculation of the computer cancels it, and its result is dropped.
        [TestMethod]
        public void Undo_ComputerThinking_CancelsAndDropsResult()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Task operation = harness.Controller.CurrentOperation;
            turn.AwaitStarted();

            // Act
            harness.Controller.Undo();
            Seen undone = harness.Remember();
            turn.Release();
            Finish(operation);

            // Assert
            Assert.IsTrue(turn.Token.IsCancellationRequested);
            AssertState(undone.State, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            harness.AssertUnchanged(undone);
        }

        // J12: Redo after that undo returns the turn of the computer and starts the calculation again.
        [TestMethod]
        public void Redo_TurnOfComputer_StartsCalculationAgain()
        {
            // Arrange
            var harness = new Harness();
            Turn first = harness.AddHeld("c3");
            Turn second = harness.AddHeld("e3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Task operation = harness.Controller.CurrentOperation;
            first.AwaitStarted();
            harness.Controller.Undo();
            first.Release();
            Finish(operation);

            // Act
            harness.Controller.Redo();

            // Assert
            second.AwaitStarted();
            AssertState(harness.View.LastState, AfterD3Text, PlayerColor.White, 2, "Computer (White) is thinking...", true);
            Assert.IsNull(harness.View.LastState.LastMove);
            second.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            Assert.AreEqual(Move.Parse("e3"), harness.Controller.State.LastMove);
        }

        // J13: Undo after the end of the game returns the last choice of the human, and the game goes on.
        [TestMethod]
        public void Undo_GameOver_GameGoesOn()
        {
            // Arrange
            Harness harness = AfterFinishedGame();

            // Act
            harness.Controller.Undo();

            // Assert
            GameViewState state = harness.Controller.State;
            AssertState(state, WhiteMustPassText, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.IsFalse(state.IsOver);
            CollectionAssert.AreEqual(Moves("f8"), state.ValidMoves);
            harness.Controller.MakeMove(Move.Parse("f8"));
            Assert.IsTrue(harness.Controller.State.IsOver);
        }

        // J13: Redo after that undo returns the end of the game.
        [TestMethod]
        public void Redo_ToGameOver_RestoresEnd()
        {
            // Arrange
            Harness harness = AfterFinishedGame();
            SnapshotStack history = harness.Controller.History;
            harness.Controller.Undo();

            // Act
            harness.Controller.Redo();

            // Assert
            Assert.IsTrue(harness.Controller.State.IsOver);
            Assert.AreEqual("Game over: Black wins 6:0", harness.Controller.State.Status);
            Assert.IsTrue(history == harness.Controller.History);
            Assert.IsFalse(harness.Controller.State.CanRedo);
        }

        // J14: A new move after undo clears the redo stack, and Redo does nothing.
        [TestMethod]
        public void MakeMove_AfterUndo_ClearsRedo()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            harness.Add("e3");
            harness.Controller.Undo();
            Play(harness.Controller, "c4");
            Seen before = harness.Remember();

            // Act
            harness.Controller.Redo();

            // Assert
            Assert.IsFalse(before.State.CanRedo);
            Assert.AreEqual(3, before.State.MoveNumber);
            harness.AssertUnchanged(before);
        }

        // J15: At the start of the game undo is not available and does nothing.
        [TestMethod]
        public void Undo_StartOfGame_DoesNothing()
        {
            // Arrange
            var harness = new Harness();
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Seen before = harness.Remember();

            // Act
            harness.Controller.Undo();

            // Assert
            Assert.IsFalse(before.State.CanUndo);
            harness.AssertUnchanged(before);
        }

        // J15: A white human has not moved and the computer is thinking: undo does nothing and does not cancel the calculation.
        [TestMethod]
        public void Undo_HumanWhiteFirstCalculation_NotInterrupted()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("d3");
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            turn.AwaitStarted();
            Seen before = harness.Remember();

            // Act
            harness.Controller.Undo();

            // Assert
            Assert.IsFalse(before.State.CanUndo);
            harness.AssertUnchanged(before);
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(2, harness.Controller.State.MoveNumber);
        }

        // J15: A white human has not moved after the first move of the computer: undo does nothing.
        [TestMethod]
        public void Undo_HumanWhiteBeforeFirstMove_DoesNothing()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("d3");
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            Finish(harness.Controller.CurrentOperation);
            Seen before = harness.Remember();

            // Act
            harness.Controller.Undo();

            // Assert
            Assert.IsFalse(before.State.CanUndo);
            harness.AssertUnchanged(before);
        }

        // J16: A game saved after undo is restored by loading; the redo stack is empty.
        [TestMethod]
        public void LoadGame_SavedAfterUndo_RestoresPositionWithoutRedo()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            harness.Add("e3");
            Play(harness.Controller, "c4");
            harness.Controller.Undo();
            Seen saved = harness.Remember();
            string path = NewPath();
            harness.Controller.SaveGame(path);
            harness.Controller.NewGame(PlayerColor.Black, Level(1));

            // Act
            harness.Controller.LoadGame(path, PlayerColor.Black, Level(1));

            // Assert
            Assert.IsTrue(saved.State.CanRedo);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.IsTrue(saved.History == harness.Controller.History);
            Assert.IsFalse(state.CanRedo);
            Assert.IsTrue(state.CanUndo);
            Assert.IsNull(state.LastMove);
            Assert.AreEqual(0, harness.View.Errors.Count);
        }

        // J16: A game loaded with another colour and level uses them: the computer has the turn, and its calculation starts.
        [TestMethod]
        public void LoadGame_OtherColorAndLevel_UsesNewSettings()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            Turn turn = harness.AddHeld("c4");
            string path = NewPath();
            harness.Controller.SaveGame(path);
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.LoadGame(path, PlayerColor.White, Level(5));

            // Assert
            turn.AwaitStarted();
            Assert.AreEqual(calls + 1, harness.View.Calls.Count);
            AssertState(harness.View.LastState, AfterD3C3Text, PlayerColor.Black, 3, "Computer (Black) is thinking...", true);
            Assert.AreEqual(PlayerColor.White, harness.View.LastState.HumanColor);
            CollectionAssert.AreEqual(new[] { "1. Greedy White", "5. Learned, depth 5 Black" }, harness.Created);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual("Your move (White)", harness.Controller.State.Status);
            Assert.AreEqual(4, harness.Controller.State.MoveNumber);
        }

        // J16: Saving during the calculation writes the current history and does not interrupt the calculation.
        [TestMethod]
        public void SaveGame_ComputerThinking_NotInterrupted()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Seen before = harness.Remember();
            string path = NewPath();

            // Act
            harness.Controller.SaveGame(path);

            // Assert
            harness.AssertUnchanged(before);
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            using (StreamReader reader = File.OpenText(path))
            {
                Assert.IsTrue(before.History == SnapshotStack.Read(reader));
            }

            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
        }

        // J16: The file is the text of SnapshotStack.Write in UTF-8 without a byte order mark and with LF only.
        [TestMethod]
        public void SaveGame_File_HasNoBomAndLfOnly()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            string path = NewPath();

            // Act
            harness.Controller.SaveGame(path);

            // Assert
            byte[] bytes = File.ReadAllBytes(path);
            CollectionAssert.AreEqual(new UTF8Encoding(false).GetBytes(TextOf(harness.Controller.History)), bytes);
            CollectionAssert.DoesNotContain(bytes, (byte)'\r');
            Assert.AreEqual((byte)'S', bytes[0]);
            Assert.AreEqual(0, harness.View.Errors.Count);
        }

        // J17: A missing file: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_MissingFile_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertLoadRejected(NewPath(), "FileNotFoundException: ");
        }

        // J17: A file of another format: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_WrongFormat_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertLoadRejected(WriteText("not a game\n"), "FormatException: ");
        }

        // J17: An empty stack: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_EmptyStack_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertLoadRejected(WriteText(TextOf(new SnapshotStack())), "ArgumentException: ");
        }

        // J17: A transition that is neither a valid move nor a forced pass: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_InvalidTransition_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertLoadRejected(WriteText(InvalidTransitionText()), "ArgumentException: ");
        }

        // J17: A valid move from the initial position, but the numbers are 57 and 58: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_StartsWithNumber57_ShowsErrorAndKeepsGame()
        {
            // Arrange
            var history = new SnapshotStack(new[]
            {
                CreateBoard(InitialText).ToSnapshot(PlayerColor.Black, 57),
                CreateBoard(AfterD3Text).ToSnapshot(PlayerColor.White, 58),
            });

            // Act & Assert
            AssertLoadRejected(WriteText(TextOf(history)), "FormatException: ");
        }

        // J17: The initial position with the greatest number: an error, the game and the redo stack stay.
        [TestMethod]
        public void LoadGame_StartsWithGreatestNumber_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertLoadRejected(WritePosition(InitialText, PlayerColor.Black, int.MaxValue), "FormatException: ");
        }

        // J17: A failed loading during the calculation of the computer does not interrupt it.
        [TestMethod]
        public void LoadGame_InvalidFileComputerThinking_NotInterrupted()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Seen before = harness.Remember();

            // Act
            harness.Controller.LoadGame(WriteText(InvalidTransitionText()), PlayerColor.White, Level(2));

            // Assert
            harness.AssertGameUnchanged(before);
            Assert.AreEqual(1, harness.View.Errors.Count);
            StringAssert.StartsWith(harness.View.Errors[0], "ArgumentException: ");
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            AssertState(harness.Controller.State, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
        }

        // J17: An error of saving is shown; the game and the redo stack stay.
        [TestMethod]
        public void SaveGame_MissingFolder_ShowsErrorAndKeepsGame()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            harness.Controller.Undo();
            Seen before = harness.Remember();

            // Act
            harness.Controller.SaveGame(Path.Combine(folder, "missing", "game.txt"));

            // Assert
            harness.AssertGameUnchanged(before);
            Assert.AreEqual(before.Calls + 1, harness.View.Calls.Count);
            StringAssert.StartsWith(harness.View.Errors.Single(), "DirectoryNotFoundException: ");
        }

        // J18: The analysis shows the scores of MoveAnalyzer of depth 4: ShowState with the running analysis,
        // ShowState without it, ShowAnalysis.
        [TestMethod]
        public void RequestAnalysis_HumanTurn_ShowsAnalyzerScores()
        {
            // Arrange
            var harness = new Harness();
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            MoveScore[] expected = Analyze(InitialText, PlayerColor.Black);

            // Act
            harness.Controller.RequestAnalysis();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState", "ShowState", "ShowAnalysis" }, harness.View.Calls);
            GameViewState running = harness.View.States[1];
            AssertState(running, InitialText, PlayerColor.Black, 1, "Analyzing...", true);
            Assert.IsFalse(running.CanAnalyze);
            Assert.AreEqual(4, running.ValidMoves.Length);
            AssertState(harness.View.States[2], InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Assert.IsTrue(harness.View.States[2].CanAnalyze);
            AssertScores(expected, harness.View.Analyses.Single());
        }

        // J18: The hint for black is the best of the same scores: ShowState, ShowState, ShowHint.
        [TestMethod]
        public void RequestHint_HumanBlack_ShowsBestScore()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            int calls = harness.View.Calls.Count;
            Move expected = MoveAnalyzer.GetBest(Analyze(AfterD3C3Text, PlayerColor.Black), PlayerColor.Black).Move;

            // Act
            harness.Controller.RequestHint();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(
                new[] { "ShowState", "ShowState", "ShowHint(" + expected + ")" }, harness.View.Calls.Skip(calls).ToArray());
        }

        // J18: The hint for white is the move with the least value.
        [TestMethod]
        public void RequestHint_HumanWhite_ShowsBestScore()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("d3");
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            Finish(harness.Controller.CurrentOperation);
            Move expected = MoveAnalyzer.GetBest(Analyze(AfterD3Text, PlayerColor.White), PlayerColor.White).Move;

            // Act
            harness.Controller.RequestHint();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.AreEqual("ShowHint(" + expected + ")", harness.View.Calls.Last());
        }

        // J18: The evaluator of the analysis is created once per game.
        [TestMethod]
        public void RequestAnalysis_Twice_UsesOneEvaluator()
        {
            // Arrange
            var harness = new Harness();
            harness.Controller.NewGame(PlayerColor.Black, Level(1));

            // Act
            harness.Controller.RequestAnalysis();
            Finish(harness.Controller.CurrentOperation);
            harness.Controller.RequestHint();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.AreEqual(1, harness.EvaluatorsCreated);
        }

        // J18: A second request during the analysis is ignored, and the running one is shown.
        [TestMethod]
        public void RequestHint_AnalysisRunning_Ignored()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.RequestAnalysis();
            evaluator.AwaitStarted();
            Task operation = harness.Controller.CurrentOperation;
            Seen before = harness.Remember();

            // Act
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();

            // Assert
            harness.AssertUnchanged(before);
            Assert.AreSame(operation, harness.Controller.CurrentOperation);
            evaluator.Release();
            Finish(operation);
            Assert.AreEqual("ShowAnalysis", harness.View.Calls.Last());
            Assert.AreEqual(0, harness.View.Hints.Count);
        }

        // J18: The hint and the analysis are not available during the calculation of the computer.
        [TestMethod]
        public void RequestAnalysis_ComputerThinking_Ignored()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Task operation = harness.Controller.CurrentOperation;
            Seen before = harness.Remember();

            // Act
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();

            // Assert
            Assert.IsFalse(before.State.CanAnalyze);
            harness.AssertUnchanged(before);
            Assert.AreSame(operation, harness.Controller.CurrentOperation);
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            turn.Release();
            Finish(operation);
        }

        // J18: The hint and the analysis are not available in the turn of the computer after its error.
        [TestMethod]
        public void RequestAnalysis_TurnOfComputerAfterError_Ignored()
        {
            // Arrange
            Harness harness = AfterComputerError();
            Seen before = harness.Remember();

            // Act
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();

            // Assert
            Assert.IsFalse(before.State.CanAnalyze);
            harness.AssertUnchanged(before);
        }

        // J18: The hint and the analysis are not available after the end of the game.
        [TestMethod]
        public void RequestAnalysis_GameOver_Ignored()
        {
            // Arrange
            Harness harness = AfterFinishedGame();
            Seen before = harness.Remember();

            // Act
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();

            // Assert
            Assert.IsFalse(before.State.CanAnalyze);
            harness.AssertUnchanged(before);
        }

        // J19: A move of the human during the analysis is made; the analysis is dropped and does not touch
        // the running calculation of the computer.
        [TestMethod]
        public void MakeMove_AnalysisRunning_DropsAnalysis()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.RequestAnalysis();
            evaluator.AwaitStarted();
            Task analysis = harness.Controller.CurrentOperation;

            // Act
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Seen moved = harness.Remember();
            evaluator.Release();
            Finish(analysis);

            // Assert
            AssertState(moved.State, AfterD3Text, PlayerColor.White, 2, "Computer (White) is thinking...", true);
            harness.AssertUnchanged(moved);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            Assert.AreEqual(0, harness.View.Analyses.Count);
            Assert.AreEqual(0, harness.View.Errors.Count);
        }

        // J19: Undo during the analysis is made; the analysis is dropped.
        [TestMethod]
        public void Undo_AnalysisRunning_DropsAnalysis()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            harness.Controller.RequestAnalysis();
            evaluator.AwaitStarted();
            Task analysis = harness.Controller.CurrentOperation;

            // Act
            harness.Controller.Undo();
            Seen undone = harness.Remember();
            evaluator.Release();
            Finish(analysis);

            // Assert
            AssertState(undone.State, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            harness.AssertUnchanged(undone);
        }

        // J19: Redo during the analysis is made; the analysis is dropped without scores and errors.
        [TestMethod]
        public void Redo_AnalysisRunning_DropsAnalysis()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            harness.Controller.Undo();
            harness.Controller.RequestAnalysis();
            evaluator.AwaitStarted();
            Task analysis = harness.Controller.CurrentOperation;

            // Act
            harness.Controller.Redo();
            Seen redone = harness.Remember();
            evaluator.Release();
            Finish(analysis);

            // Assert
            AssertState(redone.State, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            harness.AssertUnchanged(redone);
            Assert.AreEqual(0, harness.View.Analyses.Count);
            Assert.AreEqual(0, harness.View.Errors.Count);
        }

        // J19: A new game during the analysis starts; the analysis is dropped.
        [TestMethod]
        public void NewGame_AnalysisRunning_DropsAnalysis()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            harness.Controller.RequestAnalysis();
            evaluator.AwaitStarted();
            Task analysis = harness.Controller.CurrentOperation;

            // Act
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Seen started = harness.Remember();
            evaluator.Release();
            Finish(analysis);

            // Assert
            AssertState(started.State, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Assert.IsFalse(started.State.CanRedo);
            harness.AssertUnchanged(started);
        }

        // J19: The view makes a move from the ShowState that ends the analysis: the scores of the old position are not shown.
        [TestMethod]
        public void MakeMove_FromShowStateOfFinishedAnalysis_DropsScores()
        {
            // Arrange
            var evaluator = new HeldEvaluator();
            var harness = new Harness { Evaluator = evaluator };
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.View.OnState = state =>
            {
                if (!state.IsBusy && state.MoveNumber == 1)
                {
                    harness.Controller.MakeMove(Move.Parse("d3"));
                }
            };
            harness.Controller.RequestAnalysis();
            Task analysis = harness.Controller.CurrentOperation;

            // Act
            evaluator.Release();
            Finish(analysis);
            turn.AwaitStarted();
            turn.Release();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.AreEqual(0, harness.View.Analyses.Count);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
        }

        // J20: A real overflow of LinearEvaluator with finite weights in the move of the computer (level 3, depth 2):
        // on the leaves white is to move, so the weights 1e308 (bias) and -1e308 (side) add up to infinity.
        [TestMethod]
        public void ComputerMove_ModelOverflows_ShowsErrorAndKeepsGame()
        {
            // Arrange
            ModelRegistry.Instance.SetModel(CreateWeights(384, 1e308, 385, -1e308), "games=5");
            var view = new FakeGameView();
            var controller = new GameController(view);
            controller.NewGame(PlayerColor.Black, Level(3));
            controller.MakeMove(Move.Parse("d3"));
            Task operation = controller.CurrentOperation;

            // Act
            Finish(operation);

            // Assert
            CollectionAssert.AreEqual(
                new[] { "ShowState", "ShowState", "ShowState", "ShowError" }, view.Calls);
            StringAssert.StartsWith(view.Errors.Single(), "OverflowException: ");
            AssertState(view.LastState, AfterD3Text, PlayerColor.White, 2, "Computer (White) to move", false);
            Assert.AreEqual(2, controller.History.Count);
            Assert.AreSame(operation, controller.CurrentOperation);
        }

        // J20: The opponent throws InvalidOperationException.
        [TestMethod]
        public void ComputerMove_OpponentThrows_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertComputerError(
                token => { throw new InvalidOperationException("Test failure."); }, "InvalidOperationException: Test failure.");
        }

        // J20: The opponent returns a move that is not valid.
        [TestMethod]
        public void ComputerMove_InvalidMove_ShowsErrorAndKeepsGame()
        {
            // Arrange, Act & Assert
            AssertComputerError(token => Move.Parse("a1"), "ArgumentException: ");
        }

        // J20: OperationCanceledException without a cancellation of the request is an ordinary error.
        [TestMethod]
        public void ComputerMove_CancellationWithoutRequest_ShowsError()
        {
            // Arrange, Act & Assert
            AssertComputerError(
                token => { throw new OperationCanceledException("Test cancellation."); },
                "OperationCanceledException: Test cancellation.");
        }

        // J20: An exception of the view while the result is shown does not leave the task.
        [TestMethod]
        public void ComputerMove_ViewThrows_TaskCompletes()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.View.OnState = state =>
            {
                if (state.MoveNumber == 3)
                {
                    throw new InvalidOperationException("Test view failure.");
                }
            };

            // Act
            harness.Controller.MakeMove(Move.Parse("d3"));
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            Assert.IsFalse(harness.Controller.State.IsBusy);
        }

        // J21: Undo after an error of the computer returns the choice of the human, and the game goes on.
        [TestMethod]
        public void Undo_AfterComputerError_Works()
        {
            // Arrange
            Harness harness = AfterComputerError();
            harness.Add("e3");

            // Act
            harness.Controller.Undo();

            // Assert
            AssertState(harness.Controller.State, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Play(harness.Controller, "c4");
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            Assert.AreEqual(1, harness.View.Errors.Count);
        }

        // J21: A new game after an error of the computer works.
        [TestMethod]
        public void NewGame_AfterComputerError_Works()
        {
            // Arrange
            Harness harness = AfterComputerError();
            harness.Add("f5");

            // Act
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.AreEqual("Your move (White)", harness.Controller.State.Status);
            Assert.AreEqual(2, harness.Controller.State.MoveNumber);
            Assert.AreEqual(1, harness.View.Errors.Count);
        }

        // J21: Loading after an error of the computer works: the saved turn of the computer is calculated.
        [TestMethod]
        public void LoadGame_AfterComputerError_Works()
        {
            // Arrange
            Harness harness = AfterComputerError();
            harness.Add("c3");
            string path = NewPath();
            harness.Controller.SaveGame(path);

            // Act
            harness.Controller.LoadGame(path, PlayerColor.Black, Level(1));
            Finish(harness.Controller.CurrentOperation);

            // Assert
            AssertState(harness.Controller.State, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
            Assert.AreEqual(1, harness.View.Errors.Count);
        }

        // J22: A real overflow of the model in the analysis: an error, no scores, the human can move.
        [TestMethod]
        public void RequestAnalysis_ModelOverflows_ShowsErrorAndGameGoesOn()
        {
            // Arrange, Act & Assert
            AssertAnalysisError(controller => controller.RequestAnalysis());
        }

        // J22: A real overflow of the model in the hint: an error, no hint, the human can move.
        [TestMethod]
        public void RequestHint_ModelOverflows_ShowsErrorAndGameGoesOn()
        {
            // Arrange, Act & Assert
            AssertAnalysisError(controller => controller.RequestHint());
        }

        // J23: After undo and another move with the same MoveNumber the old calculation succeeds without an exception
        // although its token is cancelled; its move would be valid in the new position.
        [TestMethod]
        public void OldRequest_SuccessAfterUndo_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(UndoAndMove, OldSuccess);
        }

        // J23: The same with an error of the old calculation.
        [TestMethod]
        public void OldRequest_ErrorAfterUndo_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(UndoAndMove, OldError);
        }

        // J23: The same with a cancellation of the old calculation.
        [TestMethod]
        public void OldRequest_CancellationAfterUndo_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(UndoAndMove, OldCancellation);
        }

        // J23: After a new game with the same first move the old calculation succeeds.
        [TestMethod]
        public void OldRequest_SuccessAfterNewGame_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(StartNewGameAndMove, OldSuccess);
        }

        // J23: The same with an error of the old calculation.
        [TestMethod]
        public void OldRequest_ErrorAfterNewGame_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(StartNewGameAndMove, OldError);
        }

        // J23: The same with a cancellation of the old calculation.
        [TestMethod]
        public void OldRequest_CancellationAfterNewGame_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(StartNewGameAndMove, OldCancellation);
        }

        // J23: After loading the same position the old calculation succeeds.
        [TestMethod]
        public void OldRequest_SuccessAfterLoad_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(SaveAndLoad, OldSuccess);
        }

        // J23: The same with an error of the old calculation.
        [TestMethod]
        public void OldRequest_ErrorAfterLoad_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(SaveAndLoad, OldError);
        }

        // J23: The same with a cancellation of the old calculation.
        [TestMethod]
        public void OldRequest_CancellationAfterLoad_Dropped()
        {
            // Arrange, Act & Assert
            AssertOldRequestDropped(SaveAndLoad, OldCancellation);
        }

        // J24: With a context the finished calculation changes nothing until its Post is run; then the move is made.
        [TestMethod]
        public void ComputerMove_WithContext_AppliedInsidePost()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Seen before = harness.Remember();

            // Act
            Finish(harness.Controller.CurrentOperation);
            int posted = context.Count;
            harness.AssertUnchanged(before);
            context.RunAll();

            // Assert
            Assert.AreEqual(1, posted);
            Assert.AreEqual(before.Calls + 1, harness.View.Calls.Count);
            AssertState(harness.View.LastState, AfterD3C3Text, PlayerColor.Black, 3, "Your move (Black)", false);
        }

        // J24: With a context an error is shown only inside the Post.
        [TestMethod]
        public void ComputerError_WithContext_ShownInsidePost()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Add(token => { throw new InvalidOperationException("Test failure."); });
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Seen before = harness.Remember();

            // Act
            Finish(harness.Controller.CurrentOperation);
            harness.AssertUnchanged(before);
            context.RunAll();

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowError" }, harness.View.Calls.Skip(before.Calls).ToArray());
            Assert.AreEqual("Computer (White) to move", harness.Controller.State.Status);
        }

        // J24: With a context the analysis is shown only inside the Post.
        [TestMethod]
        public void RequestAnalysis_WithContext_ShownInsidePost()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.RequestAnalysis();
            Seen before = harness.Remember();

            // Act
            Finish(harness.Controller.CurrentOperation);
            harness.AssertUnchanged(before);
            context.RunAll();

            // Assert
            Assert.IsTrue(before.State.IsBusy);
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowAnalysis" }, harness.View.Calls.Skip(before.Calls).ToArray());
        }

        // J24: Undo between the end of the calculation and its Post: the result is dropped.
        [TestMethod]
        public void Undo_BetweenCalculationAndPost_DropsResult()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Finish(harness.Controller.CurrentOperation);

            // Act
            harness.Controller.Undo();
            Seen undone = harness.Remember();
            context.RunAll();

            // Assert
            AssertState(undone.State, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            harness.AssertUnchanged(undone);
        }

        // J24: The calculation started by the applied result is the current operation as soon as the Post has run.
        [TestMethod]
        public void CurrentOperation_NextCalculationFromPost_IsRecorded()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Add("c1");
            Turn second = harness.AddHeld("f8");
            harness.Controller.LoadGame(WritePosition(PassText, PlayerColor.Black, 1), PlayerColor.White, Level(1));
            Task first = harness.Controller.CurrentOperation;
            Finish(first);

            // Act
            context.RunAll();

            // Assert
            Assert.AreNotSame(first, harness.Controller.CurrentOperation);
            second.AwaitStarted();
            second.Release();
            Finish(harness.Controller.CurrentOperation);
            context.RunAll();
            Assert.IsTrue(harness.Controller.State.IsOver);
        }

        // J24: The view is called outside the lock: another thread can read the state during ShowState.
        [TestMethod]
        public void ShowState_FromCalculation_CalledOutsideLock()
        {
            // Arrange
            var harness = new Harness();
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            var read = new List<bool>();
            harness.View.OnState = state => read.Add(Task.Run(() => harness.Controller.State).Wait(Timeout));

            // Act
            Play(harness.Controller, "d3");

            // Assert
            CollectionAssert.AreEqual(new[] { true, true }, read);
        }

        // J25: Close during the calculation cancels it; the task completes and the view is not called.
        [TestMethod]
        public void Close_ComputerThinking_CancelsAndCallsNothing()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.Close();
            turn.Release();
            Finish(harness.Controller.CurrentOperation);

            // Assert
            Assert.IsTrue(turn.Token.IsCancellationRequested);
            Assert.AreEqual(calls, harness.View.Calls.Count);
            Assert.AreEqual(2, harness.Controller.History.Count);
        }

        // J25: Close with a Post already queued: the Post does not call the view or change the game.
        [TestMethod]
        public void Close_PostQueued_CallsNothing()
        {
            // Arrange
            var context = new QueuedContext();
            var harness = new Harness(context);
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Finish(harness.Controller.CurrentOperation);
            int calls = harness.View.Calls.Count;

            // Act
            harness.Controller.Close();
            context.RunAll();

            // Assert
            Assert.AreEqual(calls, harness.View.Calls.Count);
            Assert.AreEqual(2, harness.Controller.History.Count);
        }

        // J25: After Close every method does nothing: no view calls, no files, the game and the model stay.
        [TestMethod]
        public void Actions_AfterClose_DoNothing()
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            harness.Controller.Undo();
            harness.Controller.Redo();
            string gamePath = WritePosition(PassText, PlayerColor.Black, 1);
            string modelPath = WriteModel(CreateWeights(384, 0.5, 385, 0.25));
            string savePath = NewPath();
            harness.Controller.Close();
            Seen before = harness.Remember();

            // Act
            harness.Controller.NewGame(PlayerColor.White, Level(1));
            harness.Controller.MakeMove(before.State.ValidMoves[0]);
            harness.Controller.Undo();
            harness.Controller.Redo();
            harness.Controller.RequestHint();
            harness.Controller.RequestAnalysis();
            harness.Controller.SaveGame(savePath);
            harness.Controller.LoadGame(gamePath, PlayerColor.White, Level(1));
            bool loaded = harness.Controller.LoadModel(modelPath);
            harness.Controller.Close();

            // Assert
            harness.AssertUnchanged(before);
            Assert.IsTrue(harness.Controller.CurrentOperation.IsCompleted);
            Assert.IsFalse(File.Exists(savePath));
            Assert.IsFalse(loaded);
            Assert.AreEqual(ModelRegistry.UntrainedConfig, ModelRegistry.Instance.ModelConfig);
        }

        // J26: A model is loaded before the first game: true, the model is active, the view is not called.
        [TestMethod]
        public void LoadModel_BeforeFirstGame_ActivatesModel()
        {
            // Arrange
            var harness = new Harness();
            ISparseVector weights = CreateWeights(384, 0.5, 385, 0.25);

            // Act
            bool loaded = harness.Controller.LoadModel(WriteModel(weights));

            // Assert
            Assert.IsTrue(loaded);
            Assert.AreEqual(weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual("games=5", ModelRegistry.Instance.ModelConfig);
            Assert.AreEqual(0, harness.View.Calls.Count);
        }

        // J26: A model loaded during a game does not change the opponent of this game; the next game uses the new model.
        [TestMethod]
        public void LoadModel_DuringGame_OpponentUsesItFromNextGame()
        {
            // Arrange
            ISparseVector oldWeights = CreateWeights(386, 1.0, 384, 0.0);
            ISparseVector newWeights = CreateWeights(386, -1.0, 384, 0.0);
            Move oldMove = ChooseLearned(oldWeights);
            Move newMove = ChooseLearned(newWeights);
            Assert.AreNotEqual(oldMove, newMove);
            ModelRegistry.Instance.SetModel(oldWeights, "games=1");
            var view = new FakeGameView();
            var controller = new GameController(view);
            controller.NewGame(PlayerColor.Black, Level(3));

            // Act
            bool loaded = controller.LoadModel(WriteModel(newWeights));
            Play(controller, "d3");
            Move? current = controller.State.LastMove;
            controller.NewGame(PlayerColor.Black, Level(3));
            Play(controller, "d3");
            Move? next = controller.State.LastMove;

            // Assert
            Assert.IsTrue(loaded);
            Assert.AreEqual(oldMove, current);
            Assert.AreEqual(newMove, next);
        }

        // J26: A model loaded during a game does not change the analysis of this game; the next game uses the new model.
        [TestMethod]
        public void LoadModel_DuringGame_AnalysisUsesItFromNextGame()
        {
            // Arrange
            ISparseVector oldWeights = CreateWeights(386, 1.0, 384, 0.25);
            ISparseVector newWeights = CreateWeights(386, -1.0, 384, 0.5);
            ModelRegistry.Instance.SetModel(oldWeights, "games=1");
            var view = new FakeGameView();
            var controller = new GameController(view);
            controller.NewGame(PlayerColor.Black, Level(3));

            // Act
            controller.LoadModel(WriteModel(newWeights));
            controller.RequestAnalysis();
            Finish(controller.CurrentOperation);
            controller.NewGame(PlayerColor.Black, Level(3));
            controller.RequestAnalysis();
            Finish(controller.CurrentOperation);

            // Assert
            Assert.AreEqual(2, view.Analyses.Count);
            AssertScores(Analyze(InitialText, PlayerColor.Black, new LinearEvaluator(oldWeights)), view.Analyses[0]);
            AssertScores(Analyze(InitialText, PlayerColor.Black, new LinearEvaluator(newWeights)), view.Analyses[1]);
        }

        // J26: A model loaded during the calculation of the computer does not interrupt it or call the view.
        [TestMethod]
        public void LoadModel_ComputerThinking_NotInterrupted()
        {
            // Arrange
            var harness = new Harness();
            Turn turn = harness.AddHeld("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            turn.AwaitStarted();
            Seen before = harness.Remember();

            // Act
            bool loaded = harness.Controller.LoadModel(WriteModel(CreateWeights(384, 0.5, 385, 0.25)));

            // Assert
            Assert.IsTrue(loaded);
            harness.AssertUnchanged(before);
            Assert.IsFalse(turn.Token.IsCancellationRequested);
            turn.Release();
            Finish(harness.Controller.CurrentOperation);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
        }

        // J26: A wrong weights file: false, an error, the previous model stays.
        [TestMethod]
        public void LoadModel_WrongFile_ShowsErrorAndKeepsModel()
        {
            // Arrange
            ISparseVector weights = CreateWeights(384, 0.5, 385, 0.25);
            ModelRegistry.Instance.SetModel(weights, "games=1");
            var harness = new Harness();

            // Act
            bool loaded = harness.Controller.LoadModel(WriteText("not weights\n"));

            // Assert
            Assert.IsFalse(loaded);
            CollectionAssert.AreEqual(new[] { "ShowError" }, harness.View.Calls);
            StringAssert.StartsWith(harness.View.Errors[0], "InvalidDataException: ");
            Assert.AreEqual(weights, ModelRegistry.Instance.GetWeights());
            Assert.AreEqual("games=1", ModelRegistry.Instance.ModelConfig);
        }

        // J26: After an error of the computer neither a failed nor a successful loading of a model starts its move.
        [TestMethod]
        public void LoadModel_AfterComputerError_DoesNotStartMove()
        {
            // Arrange
            Harness harness = AfterComputerError();
            Task operation = harness.Controller.CurrentOperation;
            Seen before = harness.Remember();

            // Act
            bool missing = harness.Controller.LoadModel(NewPath());
            bool loaded = harness.Controller.LoadModel(WriteModel(CreateWeights(384, 0.5, 385, 0.25)));

            // Assert
            Assert.IsFalse(missing);
            Assert.IsTrue(loaded);
            harness.AssertGameUnchanged(before);
            Assert.AreSame(operation, harness.Controller.CurrentOperation);
            Assert.AreEqual(1, harness.ChooseCalls);
            StringAssert.StartsWith(harness.View.Errors.Last(), "FileNotFoundException: ");
        }

        private static GameLevel Level(int number)
        {
            return GameLevel.GetAll()[number - 1];
        }

        private static Move[] Moves(params string[] cells)
        {
            return cells.Select(Move.Parse).ToArray();
        }

        // Waits for the operation; it must complete in time and without an exception.
        private static void Finish(Task operation)
        {
            Assert.IsTrue(operation.Wait(Timeout));
        }

        // Waits until no calculation follows the finished one.
        private static void WaitForHuman(GameController controller)
        {
            while (true)
            {
                Task operation = controller.CurrentOperation;
                Finish(operation);
                if (ReferenceEquals(operation, controller.CurrentOperation))
                {
                    return;
                }
            }
        }

        // Makes the moves of the human and waits for the answers of the computer.
        private static void Play(GameController controller, params string[] cells)
        {
            foreach (string cell in cells)
            {
                controller.MakeMove(Move.Parse(cell));
                WaitForHuman(controller);
            }
        }

        // Game of a black human after d3 and the answer c3.
        private static Harness AfterFirstExchange()
        {
            var harness = new Harness();
            harness.Add("c3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            return harness;
        }

        // Game of a black human after d3 and an error of the computer.
        private static Harness AfterComputerError()
        {
            var harness = new Harness();
            harness.Add(token => { throw new InvalidOperationException("Test failure."); });
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            Play(harness.Controller, "d3");
            Assert.AreEqual(1, harness.View.Errors.Count);
            return harness;
        }

        // Game of a black human from PassText after c1, the pass of the computer and f8: the end of the game.
        private Harness AfterFinishedGame()
        {
            Harness harness = Loaded(PassText, PlayerColor.Black, PlayerColor.Black);
            Play(harness.Controller, "c1", "f8");
            Assert.IsTrue(harness.Controller.State.IsOver);
            return harness;
        }

        // Game of a white human from BlockText after c4, black c1, the pass of white and black f6.
        private Harness AfterBlock()
        {
            Harness harness = Loaded(BlockText, PlayerColor.White, PlayerColor.White);
            harness.Add("c1");
            harness.Add("f6");
            Play(harness.Controller, "c4");
            Assert.AreEqual("Your move (White)", harness.Controller.State.Status);
            return harness;
        }

        // Harness with a game loaded from one position.
        private Harness Loaded(string text, PlayerColor sideToMove, PlayerColor human)
        {
            var harness = new Harness();
            harness.Controller.LoadGame(WritePosition(text, sideToMove, 1), human, Level(1));
            Assert.AreEqual(0, harness.View.Errors.Count);
            return harness;
        }

        private static void AssertState(GameViewState state, string board, PlayerColor sideToMove, int moveNumber, string status, bool isBusy)
        {
            Assert.AreEqual(board, state.Board.ToString());
            Assert.AreEqual(sideToMove, state.SideToMove);
            Assert.AreEqual(moveNumber, state.MoveNumber);
            Assert.AreEqual(status, state.Status);
            Assert.AreEqual(isBusy, state.IsBusy);
        }

        private static void AssertScores(MoveScore[] expected, MoveScore[] actual)
        {
            CollectionAssert.AreEqual(expected.Select(score => score.Move).ToArray(), actual.Select(score => score.Move).ToArray());
            CollectionAssert.AreEqual(expected.Select(score => score.Value).ToArray(), actual.Select(score => score.Value).ToArray());
        }

        // Plays a full game against a real level through the public constructor; the human takes the first valid move.
        private static void AssertFullGame(PlayerColor human, int level)
        {
            // Arrange
            ModelRegistry.Instance.SetModel(CreateWeights(386, 0.5, 387, 1.0), "games=5");
            var view = new FakeGameView();
            var controller = new GameController(view);

            // Act
            controller.NewGame(human, Level(level));
            WaitForHuman(controller);
            for (int move = 0; move < 64 && !controller.State.IsOver; move++)
            {
                controller.MakeMove(controller.State.ValidMoves[0]);
                WaitForHuman(controller);
            }

            // Assert
            GameViewState state = controller.State;
            Assert.AreEqual(0, view.Errors.Count);
            Assert.IsTrue(state.IsOver);
            int black = state.Board.Count(PlayerColor.Black);
            int white = state.Board.Count(PlayerColor.White);
            string result = black > white ? "Black wins" : white > black ? "White wins" : "draw";
            Assert.AreEqual(
                string.Format(CultureInfo.InvariantCulture, "Game over: {0} {1}:{2}", result, black, white), state.Status);
            var restored = new Game(controller.History);
            Assert.IsTrue(restored.IsOver);
            Assert.AreEqual(state.MoveNumber, restored.MoveNumber);
        }

        // Black human makes c1 in the position; the game ends with the given status line.
        private void AssertResult(string text, string status)
        {
            // Arrange
            Harness harness = Loaded(text, PlayerColor.Black, PlayerColor.Black);

            // Act
            harness.Controller.MakeMove(Move.Parse("c1"));

            // Assert
            GameViewState state = harness.View.LastState;
            Assert.IsTrue(state.IsOver);
            Assert.AreEqual(status, state.Status);
            Assert.AreEqual(0, state.ValidMoves.Length);
            Assert.IsFalse(state.CanAnalyze);
            Assert.AreEqual(0, harness.ChooseCalls);
        }

        // A game with a redo stack rejects the file: one ShowError, the game stays, and redo still works.
        private static void AssertLoadRejected(string path, string error)
        {
            // Arrange
            Harness harness = AfterFirstExchange();
            SnapshotStack history = harness.Controller.History;
            harness.Controller.Undo();
            Seen before = harness.Remember();

            // Act
            harness.Controller.LoadGame(path, PlayerColor.White, Level(2));

            // Assert
            harness.AssertGameUnchanged(before);
            Assert.AreEqual(before.Calls + 1, harness.View.Calls.Count);
            StringAssert.StartsWith(harness.View.Errors.Single(), error);
            harness.Controller.Redo();
            Assert.IsTrue(history == harness.Controller.History);
        }

        // The computer fails after d3: ShowState and ShowError, the position, the history and the number stay, no second try.
        private static void AssertComputerError(Func<CancellationToken, Move> result, string error)
        {
            // Arrange
            var harness = new Harness();
            harness.Add(result);
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Task operation = harness.Controller.CurrentOperation;

            // Act
            Finish(operation);

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState", "ShowState", "ShowError" }, harness.View.Calls);
            StringAssert.StartsWith(harness.View.Errors.Single(), error);
            GameViewState state = harness.View.LastState;
            AssertState(state, AfterD3Text, PlayerColor.White, 2, "Computer (White) to move", false);
            Assert.AreEqual(0, state.Flips.Length);
            Assert.AreEqual(Move.Parse("d3"), state.LastMove);
            Assert.IsTrue(state.CanUndo);
            Assert.AreEqual(2, harness.Controller.History.Count);
            Assert.AreEqual(1, harness.ChooseCalls);
            Assert.AreSame(operation, harness.Controller.CurrentOperation);
        }

        // The model overflows on leaves with black to move (analysis of depth 4 for black): an error and no result;
        // the human can move afterwards.
        private static void AssertAnalysisError(Action<GameController> request)
        {
            // Arrange
            ModelRegistry.Instance.SetModel(CreateWeights(384, 1e308, 385, 1e308), "games=5");
            var view = new FakeGameView();
            var controller = new GameController(view);
            controller.NewGame(PlayerColor.Black, Level(1));

            // Act
            request(controller);
            Finish(controller.CurrentOperation);

            // Assert
            CollectionAssert.AreEqual(new[] { "ShowState", "ShowState", "ShowState", "ShowError" }, view.Calls);
            StringAssert.StartsWith(view.Errors.Single(), "OverflowException: ");
            AssertState(view.LastState, InitialText, PlayerColor.Black, 1, "Your move (Black)", false);
            Play(controller, "d3");
            Assert.AreEqual(3, controller.State.MoveNumber);
        }

        private static Move OldSuccess(CancellationToken token)
        {
            return Move.Parse("c3");
        }

        private static Move OldError(CancellationToken token)
        {
            throw new InvalidOperationException("Old failure.");
        }

        private static Move OldCancellation(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            return Move.Parse("c3");
        }

        private static void UndoAndMove(GameController controller, string path)
        {
            controller.Undo();
            controller.MakeMove(Move.Parse("c4"));
        }

        private static void StartNewGameAndMove(GameController controller, string path)
        {
            controller.NewGame(PlayerColor.Black, Level(1));
            controller.MakeMove(Move.Parse("d3"));
        }

        private static void SaveAndLoad(GameController controller, string path)
        {
            controller.SaveGame(path);
            controller.LoadGame(path, PlayerColor.Black, Level(1));
        }

        // The old calculation ends when the new one is already running in a position with the same MoveNumber:
        // nothing changes, the new one stays busy and then is applied.
        private void AssertOldRequestDropped(Action<GameController, string> replace, Func<CancellationToken, Move> oldResult)
        {
            // Arrange
            var harness = new Harness();
            Turn oldTurn = harness.AddHeld(oldResult);
            Turn newTurn = harness.AddHeld("e3");
            harness.Controller.NewGame(PlayerColor.Black, Level(1));
            harness.Controller.MakeMove(Move.Parse("d3"));
            Task oldOperation = harness.Controller.CurrentOperation;
            oldTurn.AwaitStarted();
            replace(harness.Controller, NewPath());
            Task newOperation = harness.Controller.CurrentOperation;
            newTurn.AwaitStarted();
            Seen before = harness.Remember();

            // Act
            oldTurn.Release();
            Finish(oldOperation);

            // Assert
            Assert.IsTrue(oldTurn.Token.IsCancellationRequested);
            Assert.AreEqual(2, before.State.MoveNumber);
            Assert.IsTrue(before.State.IsBusy);
            harness.AssertUnchanged(before);
            Assert.IsFalse(newTurn.Token.IsCancellationRequested);
            newTurn.Release();
            Finish(newOperation);
            Assert.AreEqual(3, harness.Controller.State.MoveNumber);
            Assert.AreEqual(Move.Parse("e3"), harness.Controller.State.LastMove);
            Assert.IsFalse(harness.Controller.State.IsBusy);
            Assert.AreEqual(0, harness.View.Errors.Count);
        }

        private static MoveScore[] Analyze(string text, PlayerColor sideToMove)
        {
            return Analyze(text, sideToMove, new HeuristicEvaluator());
        }

        private static MoveScore[] Analyze(string text, PlayerColor sideToMove, IEvaluator evaluator)
        {
            return MoveAnalyzer.Analyze(CreateBoard(text), sideToMove, evaluator, 4, CancellationToken.None);
        }

        // Move of the white LearnedPlayer of depth 2 after d3.
        private static Move ChooseLearned(ISparseVector weights)
        {
            return new LearnedPlayer(PlayerColor.White, new LinearEvaluator(weights), 2)
                .ChooseMove(CreateBoard(AfterD3Text), CancellationToken.None);
        }

        private static ISparseVector CreateWeights(int firstIndex, double first, int secondIndex, double second)
        {
            var weights = new SparseVector(FeatureExtractor.Dimension);
            weights.Set(firstIndex, first);
            weights.Set(secondIndex, second);
            return weights;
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
                    if (symbol != '.')
                    {
                        board[row, column] = symbol == 'B' ? PlayerColor.Black : PlayerColor.White;
                    }
                }
            }

            return board;
        }

        private static string TextOf(SnapshotStack stack)
        {
            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                stack.Write(writer);
                return writer.ToString();
            }
        }

        // Two snapshots with the same board: a pass of black, which has moves.
        private static string InvalidTransitionText()
        {
            return TextOf(new SnapshotStack(new[]
            {
                CreateBoard(InitialText).ToSnapshot(PlayerColor.Black, 1),
                CreateBoard(InitialText).ToSnapshot(PlayerColor.White, 2),
            }));
        }

        private string NewPath()
        {
            return Path.Combine(folder, Guid.NewGuid().ToString("N") + ".txt");
        }

        private string WriteText(string text)
        {
            string path = NewPath();
            File.WriteAllText(path, text, new UTF8Encoding(false));
            return path;
        }

        private string WritePosition(string text, PlayerColor sideToMove, int moveNumber)
        {
            return WriteText(TextOf(CreateBoard(text).ToSnapshot(sideToMove, moveNumber)));
        }

        private string WriteModel(ISparseVector weights)
        {
            string path = NewPath();
            WeightsStorage.Save(path, weights, "games=5");
            return path;
        }

        // State, history and number of view calls at one moment.
        private sealed class Seen
        {
            public GameViewState State { get; set; }

            public SnapshotStack History { get; set; }

            public int Calls { get; set; }
        }

        // Controller with a fake view, an opponent that follows the added turns, and a chosen analysis evaluator.
        private sealed class Harness
        {
            private readonly Queue<Turn> turns = new Queue<Turn>();
            private int chooseCalls;

            public Harness()
                : this(null)
            {
            }

            // The controller is created under the given synchronization context.
            public Harness(SynchronizationContext context)
            {
                Evaluator = new HeuristicEvaluator();
                SynchronizationContext previous = SynchronizationContext.Current;
                SynchronizationContext.SetSynchronizationContext(context);
                try
                {
                    Controller = new GameController(View, CreateOpponent, CreateEvaluator);
                }
                finally
                {
                    SynchronizationContext.SetSynchronizationContext(previous);
                }
            }

            public FakeGameView View { get; } = new FakeGameView();

            public GameController Controller { get; }

            // Levels and colours of the created opponents.
            public List<string> Created { get; } = new List<string>();

            public int EvaluatorsCreated { get; private set; }

            public IEvaluator Evaluator { get; set; }

            // Opponent used instead of the added turns.
            public Func<PlayerColor, Player> Opponent { get; set; }

            public int ChooseCalls
            {
                get { return Volatile.Read(ref chooseCalls); }
            }

            public Turn Add(string cell)
            {
                return Add(token => Move.Parse(cell));
            }

            public Turn Add(Func<CancellationToken, Move> result)
            {
                Turn turn = AddHeld(result);
                turn.Release();
                return turn;
            }

            public Turn AddHeld(string cell)
            {
                return AddHeld(token => Move.Parse(cell));
            }

            public Turn AddHeld(Func<CancellationToken, Move> result)
            {
                var turn = new Turn(result);
                lock (turns)
                {
                    turns.Enqueue(turn);
                }

                return turn;
            }

            // Takes the next added turn; a call without one is an error of the opponent.
            public Turn TakeTurn()
            {
                Interlocked.Increment(ref chooseCalls);
                lock (turns)
                {
                    if (turns.Count == 0)
                    {
                        throw new InvalidOperationException("The opponent was called more often than expected.");
                    }

                    return turns.Dequeue();
                }
            }

            public Seen Remember()
            {
                return new Seen { State = Controller.State, History = Controller.History, Calls = View.Calls.Count };
            }

            // The game is the same and the view was not called.
            public void AssertUnchanged(Seen before)
            {
                AssertGameUnchanged(before);
                Assert.AreEqual(before.Calls, View.Calls.Count);
            }

            public void AssertGameUnchanged(Seen before)
            {
                GameViewState state = Controller.State;
                AssertState(state, before.State.Board.ToString(), before.State.SideToMove, before.State.MoveNumber,
                    before.State.Status, before.State.IsBusy);
                Assert.AreEqual(before.State.HumanColor, state.HumanColor);
                Assert.AreEqual(before.State.LastMove, state.LastMove);
                Assert.AreEqual(before.State.CanUndo, state.CanUndo);
                Assert.AreEqual(before.State.CanRedo, state.CanRedo);
                Assert.AreEqual(before.State.CanAnalyze, state.CanAnalyze);
                Assert.IsTrue(before.History == Controller.History);
            }

            private Player CreateOpponent(GameLevel level, PlayerColor color)
            {
                Created.Add(level.Name + " " + color);
                return Opponent == null ? new ScriptedPlayer(this, color) : Opponent(color);
            }

            private IEvaluator CreateEvaluator()
            {
                EvaluatorsCreated++;
                return Evaluator;
            }
        }

        // One choice of the scripted opponent; a held one waits until the test releases it.
        private sealed class Turn
        {
            private readonly ManualResetEventSlim started = new ManualResetEventSlim();
            private readonly ManualResetEventSlim released = new ManualResetEventSlim();
            private readonly Func<CancellationToken, Move> result;

            public Turn(Func<CancellationToken, Move> result)
            {
                this.result = result;
            }

            public string Board { get; private set; }

            public CancellationToken Token { get; private set; }

            public void AwaitStarted()
            {
                Assert.IsTrue(started.Wait(GameControllerIntegrationTest.Timeout));
            }

            public void Release()
            {
                released.Set();
            }

            // Called in the thread of the calculation; the waiting does not react to the cancellation.
            public Move Run(Board board, CancellationToken token)
            {
                Board = board.ToString();
                Token = token;
                started.Set();
                if (!released.Wait(GameControllerIntegrationTest.Timeout))
                {
                    throw new TimeoutException("The turn was not released.");
                }

                return result(token);
            }
        }

        // Test opponent: every choice is the next turn of the harness.
        private sealed class ScriptedPlayer : Player
        {
            private readonly Harness harness;

            public ScriptedPlayer(Harness harness, PlayerColor color)
                : base(color, "Scripted")
            {
                this.harness = harness;
            }

            public override Move ChooseMove(Board board, CancellationToken cancellationToken)
            {
                return harness.TakeTurn().Run(board, cancellationToken);
            }
        }

        // Test evaluator: waits until the test releases it, then returns 0 for every position.
        private sealed class HeldEvaluator : IEvaluator
        {
            private readonly ManualResetEventSlim started = new ManualResetEventSlim();
            private readonly ManualResetEventSlim released = new ManualResetEventSlim();

            public void AwaitStarted()
            {
                Assert.IsTrue(started.Wait(GameControllerIntegrationTest.Timeout));
            }

            public void Release()
            {
                released.Set();
            }

            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                started.Set();
                if (!released.Wait(GameControllerIntegrationTest.Timeout))
                {
                    throw new TimeoutException("The evaluator was not released.");
                }

                return 0.0;
            }
        }

        // Fake view: records the calls in order.
        private sealed class FakeGameView : IGameView
        {
            public List<string> Calls { get; } = new List<string>();

            public List<GameViewState> States { get; } = new List<GameViewState>();

            public List<Move> Hints { get; } = new List<Move>();

            public List<MoveScore[]> Analyses { get; } = new List<MoveScore[]>();

            public List<string> Errors { get; } = new List<string>();

            // Called after every recorded ShowState.
            public Action<GameViewState> OnState { get; set; }

            public GameViewState LastState
            {
                get { return States[States.Count - 1]; }
            }

            public void ShowState(GameViewState state)
            {
                Calls.Add("ShowState");
                States.Add(state);
                OnState?.Invoke(state);
            }

            public void ShowHint(Move move)
            {
                Calls.Add("ShowHint(" + move + ")");
                Hints.Add(move);
            }

            public void ShowAnalysis(MoveScore[] scores)
            {
                Calls.Add("ShowAnalysis");
                Analyses.Add(scores);
            }

            public void ShowError(string message)
            {
                Calls.Add("ShowError");
                Errors.Add(message);
            }
        }

        // Synchronization context that keeps every Post in a queue until RunAll runs the queue in order.
        private sealed class QueuedContext : SynchronizationContext
        {
            private readonly Queue<KeyValuePair<SendOrPostCallback, object>> queue = new Queue<KeyValuePair<SendOrPostCallback, object>>();

            public int Count
            {
                get
                {
                    lock (queue)
                    {
                        return queue.Count;
                    }
                }
            }

            public override void Post(SendOrPostCallback d, object state)
            {
                lock (queue)
                {
                    queue.Enqueue(new KeyValuePair<SendOrPostCallback, object>(d, state));
                }
            }

            public void RunAll()
            {
                while (true)
                {
                    KeyValuePair<SendOrPostCallback, object> item;
                    lock (queue)
                    {
                        if (queue.Count == 0)
                        {
                            return;
                        }

                        item = queue.Dequeue();
                    }

                    item.Key(item.Value);
                }
            }
        }
    }
}
