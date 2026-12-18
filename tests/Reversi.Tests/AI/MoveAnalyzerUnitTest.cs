using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class MoveAnalyzerUnitTest
    {
        // Black has d3, c4, f5 and e6, white has e3, f4, c5 and d6.
        private const string InitialText =
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........";

        // Middle of a game; both sides have moves.
        private const string MiddleText =
            "........\n" +
            "...W....\n" +
            "..WWWB..\n" +
            ".BBWBB..\n" +
            "..WBW...\n" +
            "..B.BW..\n" +
            "........\n" +
            "........";

        // Two empty cells; white to move has g8 and h8, black has no move.
        private const string NearEndText =
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBB..";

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

        // Black to move has c1 and f8; after either move white has no move and black still has one.
        private const string MoveThenPassText =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WB";

        // Black to move has c4, c6 and d6; d6 flips d5 and d4, takes every white disc and wins.
        private const string BlackWinsByD6Text =
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...WB...\n" +
            "...W....\n" +
            "........\n" +
            "........\n" +
            "........";

        // White to move has c4, c6 and d6; d6 flips d5 and d4, takes every black disc and wins.
        private const string WhiteWinsByD6Text =
            "........\n" +
            "........\n" +
            "...W....\n" +
            "...BW...\n" +
            "...B....\n" +
            "........\n" +
            "........\n" +
            "........";

        // Both sides have moves. After black a1 (flips b1 and b2) neither side has a move and white wins 6 to 5.
        private const string BlackLosesByA1Text =
            ".WB.....\n" +
            ".W......\n" +
            "..B.....\n" +
            "........\n" +
            "........\n" +
            ".......W\n" +
            "......WW\n" +
            ".....WWW";

        // Black to move: after a1 (flips b1 and b2) neither side has a move and the count is 5 to 5.
        private const string DrawByA1Text =
            ".WB.....\n" +
            ".W......\n" +
            "..B.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......WW\n" +
            ".....WWW";

        // P15: Initial position with black to move, depth 1: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialBlackDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.Black, evaluator, 1);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Initial position with black to move, depth 2: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialBlackDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.Black, evaluator, 2);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Initial position with black to move, depth 3: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialBlackDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.Black, evaluator, 3);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Initial position with white to move, depth 1: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialWhiteDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.White, evaluator, 1);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Initial position with white to move, depth 2: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialWhiteDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.White, evaluator, 2);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Initial position with white to move, depth 3: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_InitialWhiteDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, InitialText, PlayerColor.White, evaluator, 3);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P15: Middle of a game with white to move, depth 1: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_MiddleWhiteDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, MiddleText, PlayerColor.White, evaluator, 1);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P15: Middle of a game with white to move, depth 2: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_MiddleWhiteDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, MiddleText, PlayerColor.White, evaluator, 2);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P15: Middle of a game with white to move, depth 3: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_MiddleWhiteDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, MiddleText, PlayerColor.White, evaluator, 3);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P15: White must pass after each black move, depth 3: the valid moves in cell order with the values of the reference minimax.
        [TestMethod]
        public void Analyze_OpponentMustPassDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var evaluator = new HeuristicEvaluator();

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None);

            // Assert
            AssertEqualsMinimax(scores, MoveThenPassText, PlayerColor.Black, evaluator, 3);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P16: Initial position with black to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialBlackDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialBlackDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialBlackDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialBlackDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 4, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with white to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialWhiteDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with white to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialWhiteDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with white to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialWhiteDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with white to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_InitialWhiteDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 4, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with black to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleBlackDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with black to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleBlackDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with black to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleBlackDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with black to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleBlackDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 4, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 4, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Two moves before the end with white to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_NearEndWhiteDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Two moves before the end with white to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_NearEndWhiteDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Two moves before the end with white to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_NearEndWhiteDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Two moves before the end with white to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_NearEndWhiteDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 4, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: White must pass after each black move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_OpponentMustPassBlackDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: White must pass after each black move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_OpponentMustPassBlackDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: White must pass after each black move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_OpponentMustPassBlackDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: White must pass after each black move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_OpponentMustPassBlackDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 4, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The first black move loses at once, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveBlackDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The first black move loses at once, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveBlackDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The first black move loses at once, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveBlackDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The first black move loses at once, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveBlackDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 4, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The same position with white to move, depth 1: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveWhiteDepth1_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The same position with white to move, depth 2: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveWhiteDepth2_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The same position with white to move, depth 3: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveWhiteDepth3_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: The same position with white to move, depth 4: the best move is the choice of AlphaBetaPlayer.
        [TestMethod]
        public void GetBest_LosingMoveWhiteDepth4_EqualsAlphaBetaChoice()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var evaluator = new HeuristicEvaluator();
            Move expected = new AlphaBetaPlayer(PlayerColor.White, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 4, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, learned evaluation, depth 1: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_InitialBlackLinearDepth1_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.Black, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 1, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, learned evaluation, depth 2: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_InitialBlackLinearDepth2_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.Black, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, learned evaluation, depth 3: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_InitialBlackLinearDepth3_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.Black, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 3, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Initial position with black to move, learned evaluation, depth 4: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_InitialBlackLinearDepth4_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.Black, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 4, CancellationToken.None), PlayerColor.Black);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, learned evaluation, depth 1: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteLinearDepth1_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.White, evaluator, 1).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 1, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, learned evaluation, depth 2: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteLinearDepth2_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.White, evaluator, 2).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, learned evaluation, depth 3: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteLinearDepth3_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.White, evaluator, 3).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 3, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P16: Middle of a game with white to move, learned evaluation, depth 4: the best move is the choice of LearnedPlayer.
        [TestMethod]
        public void GetBest_MiddleWhiteLinearDepth4_EqualsLearnedPlayerChoice()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            LinearEvaluator evaluator = CreateLinearEvaluator();
            Move expected = new LearnedPlayer(PlayerColor.White, evaluator, 4).ChooseMove(board, CancellationToken.None);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(
                MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 4, CancellationToken.None), PlayerColor.White);

            // Assert
            Assert.AreEqual(expected, best.Move);
        }

        // P17: A move that ends the game with a win of black is valued +2.
        [TestMethod]
        public void Analyze_MoveWinsForBlack_ValuePlus2()
        {
            // Arrange
            Board board = CreateBoard(BlackWinsByD6Text);

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(
                board, PlayerColor.Black, new ConstantEvaluator(0.5), 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(2.0, FindValue(scores, "d6"));
            Assert.AreEqual(0.5, FindValue(scores, "c4"));
        }

        // P17: A move that ends the game with a win of white is valued -2.
        [TestMethod]
        public void Analyze_MoveWinsForWhite_ValueMinus2()
        {
            // Arrange
            Board board = CreateBoard(WhiteWinsByD6Text);

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(
                board, PlayerColor.White, new ConstantEvaluator(0.5), 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(-2.0, FindValue(scores, "d6"));
            Assert.AreEqual(0.5, FindValue(scores, "c4"));
        }

        // P17: A move that ends the game with a draw is valued 0.
        [TestMethod]
        public void Analyze_MoveEndsWithDraw_ValueZero()
        {
            // Arrange
            Board board = CreateBoard(DrawByA1Text);

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(
                board, PlayerColor.Black, new ConstantEvaluator(0.5), 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(0.0, FindValue(scores, "a1"));
            Assert.AreEqual(0.5, FindValue(scores, "a3"));
        }

        // P18: Black gets the first of the two greatest values.
        [TestMethod]
        public void GetBest_BlackEqualGreatest_ReturnsFirst()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, 0.5, 0.5, -0.2);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(scores, PlayerColor.Black);

            // Assert
            Assert.AreEqual(Move.Parse("c4"), best.Move);
            Assert.AreEqual(0.5, best.Value);
        }

        // P18: White gets the first of the two least values.
        [TestMethod]
        public void GetBest_WhiteEqualLeast_ReturnsFirst()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, -0.5, -0.5, 0.2);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(scores, PlayerColor.White);

            // Assert
            Assert.AreEqual(Move.Parse("c4"), best.Move);
            Assert.AreEqual(-0.5, best.Value);
        }

        // P18: Black gets the greatest of different values.
        [TestMethod]
        public void GetBest_BlackDifferentValues_ReturnsGreatest()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, -0.3, 0.4, 0.2);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(scores, PlayerColor.Black);

            // Assert
            Assert.AreEqual(Move.Parse("f5"), best.Move);
            Assert.AreEqual(0.4, best.Value);
        }

        // P18: White gets the least of the same values.
        [TestMethod]
        public void GetBest_WhiteDifferentValues_ReturnsLeast()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, -0.3, 0.4, 0.2);

            // Act
            MoveScore best = MoveAnalyzer.GetBest(scores, PlayerColor.White);

            // Assert
            Assert.AreEqual(Move.Parse("c4"), best.Move);
            Assert.AreEqual(-0.3, best.Value);
        }

        // P18: The choice for either side does not change the array.
        [TestMethod]
        public void GetBest_BothSides_ArrayUnchanged()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, -0.3, 0.4, 0.2);
            var before = (MoveScore[])scores.Clone();

            // Act
            MoveAnalyzer.GetBest(scores, PlayerColor.Black);
            MoveAnalyzer.GetBest(scores, PlayerColor.White);

            // Assert
            CollectionAssert.AreEqual(before, scores);
        }

        // P19: A null board is rejected with ArgumentNullException.
        [TestMethod]
        public void Analyze_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => MoveAnalyzer.Analyze(null, PlayerColor.Black, evaluator, 2, CancellationToken.None));
        }

        // P19: A null evaluator is rejected with ArgumentNullException.
        [TestMethod]
        public void Analyze_NullEvaluator_ThrowsArgumentNullException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.Black, null, 2, CancellationToken.None));
        }

        // P19: An unknown side to move is rejected with ArgumentException.
        [TestMethod]
        public void Analyze_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(
                () => MoveAnalyzer.Analyze(board, (PlayerColor)0, evaluator, 2, CancellationToken.None));
        }

        // P19: Depth 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Analyze_Depth0_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 0, CancellationToken.None));
        }

        // P19: Depth 9 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Analyze_Depth9_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 9, CancellationToken.None));
        }

        // P19: The greatest depth 8 is accepted.
        [TestMethod]
        public void Analyze_Depth8_ReturnsScores()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(
                board, PlayerColor.White, new HeuristicEvaluator(), 8, CancellationToken.None);

            // Assert
            Assert.AreEqual(2, scores.Length);
        }

        // P19: A side without a valid move gets an empty array; the board is not changed.
        [TestMethod]
        public void Analyze_NoValidMove_ReturnsEmptyArray()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);

            // Act
            MoveScore[] scores = MoveAnalyzer.Analyze(
                board, PlayerColor.White, new HeuristicEvaluator(), 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(0, scores.Length);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P19: A null array is rejected with ArgumentNullException.
        [TestMethod]
        public void GetBest_NullScores_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => MoveAnalyzer.GetBest(null, PlayerColor.Black));
        }

        // P19: An empty array is rejected with ArgumentException.
        [TestMethod]
        public void GetBest_EmptyScores_ThrowsArgumentException()
        {
            // Arrange
            var scores = new MoveScore[0];

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => MoveAnalyzer.GetBest(scores, PlayerColor.Black));
        }

        // P19: An unknown side is rejected with ArgumentException.
        [TestMethod]
        public void GetBest_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            MoveScore[] scores = CreateScores(0.1, -0.3, 0.4, 0.2);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => MoveAnalyzer.GetBest(scores, (PlayerColor)0));
        }

        // P20: A cancelled token throws OperationCanceledException; the board is not changed.
        [TestMethod]
        public void Analyze_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<OperationCanceledException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, new CancellationToken(true)));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P20: A cancelled token throws OperationCanceledException although the side has no valid move.
        [TestMethod]
        public void Analyze_CancelledTokenNoValidMove_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            var evaluator = new HeuristicEvaluator();

            // Act & Assert
            Assert.ThrowsException<OperationCanceledException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.White, evaluator, 2, new CancellationToken(true)));
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P20: A token cancelled by the first evaluation stops the analysis before the second one; the board is not changed.
        [TestMethod]
        public void Analyze_CancelledDuringAnalysis_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            using (var source = new CancellationTokenSource())
            {
                var evaluator = new CancellingEvaluator(source);

                // Act & Assert
                Assert.ThrowsException<OperationCanceledException>(
                    () => MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, source.Token));
                Assert.AreEqual(1, evaluator.Calls);
                Assert.AreEqual(InitialText, board.ToString());
            }
        }

        // P20: OverflowException of the evaluator passes through Analyze; the board is not changed.
        [TestMethod]
        public void Analyze_EvaluatorThrowsOverflow_ThrowsOverflowException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var evaluator = new ThrowingEvaluator();

            // Act & Assert
            Assert.ThrowsException<OverflowException>(
                () => MoveAnalyzer.Analyze(board, PlayerColor.Black, evaluator, 2, CancellationToken.None));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // Checks the moves against Rules.GetValidMoves and the values against the reference minimax of the child positions.
        private static void AssertEqualsMinimax(MoveScore[] scores, string text, PlayerColor sideToMove, IEvaluator evaluator, int depth)
        {
            Board board = CreateBoard(text);
            Move[] moves = Rules.GetValidMoves(board, sideToMove);
            Assert.AreNotEqual(0, moves.Length);
            Assert.AreEqual(moves.Length, scores.Length);
            for (int index = 0; index < moves.Length; index++)
            {
                double expected = Minimax(
                    Rules.Apply(board, sideToMove, moves[index]), Rules.Opponent(sideToMove), depth - 1, evaluator);
                Assert.AreEqual(moves[index], scores[index].Move);
                Assert.AreEqual(expected, scores[index].Value);
            }
        }

        // Reference minimax without pruning, by the same scale: a finished game is +2, -2 or 0;
        // depth 0 is the evaluator; a pass is a single child with the same board, which spends one unit of depth.
        private static double Minimax(Board board, PlayerColor sideToMove, int depth, IEvaluator evaluator)
        {
            if (Rules.IsGameOver(board))
            {
                PlayerColor? winner = Rules.GetWinner(board);
                if (winner == PlayerColor.Black)
                {
                    return 2.0;
                }

                return winner == PlayerColor.White ? -2.0 : 0.0;
            }

            if (depth == 0)
            {
                return evaluator.Evaluate(board, sideToMove);
            }

            PlayerColor opponent = Rules.Opponent(sideToMove);
            Move[] moves = Rules.GetValidMoves(board, sideToMove);
            if (moves.Length == 0)
            {
                return Minimax(board, opponent, depth - 1, evaluator);
            }

            double best = sideToMove == PlayerColor.Black ? double.NegativeInfinity : double.PositiveInfinity;
            foreach (Move move in moves)
            {
                double value = Minimax(Rules.Apply(board, sideToMove, move), opponent, depth - 1, evaluator);
                best = sideToMove == PlayerColor.Black ? Math.Max(best, value) : Math.Min(best, value);
            }

            return best;
        }

        // Returns the value of the move given as text; the test fails when the move is absent.
        private static double FindValue(MoveScore[] scores, string moveText)
        {
            Move move = Move.Parse(moveText);
            foreach (MoveScore score in scores)
            {
                if (score.Move.Equals(move))
                {
                    return score.Value;
                }
            }

            throw new AssertFailedException("The move " + moveText + " has no score.");
        }

        // Scores of the moves d3, c4, f5 and e6 with the given values.
        private static MoveScore[] CreateScores(double d3, double c4, double f5, double e6)
        {
            return new[]
            {
                new MoveScore(Move.Parse("d3"), d3),
                new MoveScore(Move.Parse("c4"), c4),
                new MoveScore(Move.Parse("f5"), f5),
                new MoveScore(Move.Parse("e6"), e6),
            };
        }

        // Evaluator with non-zero weights on stage 0 cells, mobility, corners and discs.
        private static LinearEvaluator CreateLinearEvaluator()
        {
            var weights = new SparseVector(389);
            weights.Set(19, 0.4);
            weights.Set(26, -0.3);
            weights.Set(64 + 21, 0.25);
            weights.Set(64 + 44, -0.15);
            weights.Set(386, 0.8);
            weights.Set(387, 1.5);
            weights.Set(388, 2.0);
            return new LinearEvaluator(weights);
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

        // Test evaluator: always returns the same value.
        private sealed class ConstantEvaluator : IEvaluator
        {
            private readonly double value;

            public ConstantEvaluator(double value)
            {
                this.value = value;
            }

            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                return value;
            }
        }

        // Test evaluator: always throws OverflowException.
        private sealed class ThrowingEvaluator : IEvaluator
        {
            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                throw new OverflowException("Test evaluator overflow.");
            }
        }

        // Test evaluator: cancels the source on every call and returns 0.
        private sealed class CancellingEvaluator : IEvaluator
        {
            private readonly CancellationTokenSource source;

            public CancellingEvaluator(CancellationTokenSource source)
            {
                this.source = source;
            }

            public int Calls { get; private set; }

            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                Calls++;
                source.Cancel();
                return 0.0;
            }
        }
    }
}
