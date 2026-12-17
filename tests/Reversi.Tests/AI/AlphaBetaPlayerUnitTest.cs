using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Core;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class AlphaBetaPlayerUnitTest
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

        // Middle of a game; used with white to move.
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

        // Black has no move; white has f8.
        private const string BlackMustPassText =
            "WWW.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "......BW";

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

        // MoveThenPassText after black f8.
        private const string MoveThenPassAfterF8Text =
            "BW......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".....BBB";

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

        // Black to move has a1 and a3. After a1 (flips b1 and b2) neither side has a move
        // and white wins 6 to 5; after a3 (flips b2) white has b3.
        private const string BlackLosesByA1Text =
            ".WB.....\n" +
            ".W......\n" +
            "..B.....\n" +
            "........\n" +
            "........\n" +
            ".......W\n" +
            "......WW\n" +
            ".....WWW";

        // White to move has a1 and a3. After a1 (flips b1 and b2) neither side has a move
        // and black wins 6 to 5; after a3 (flips b2) black has b3.
        private const string WhiteLosesByA1Text =
            ".BW.....\n" +
            ".B......\n" +
            "..W.....\n" +
            "........\n" +
            "........\n" +
            ".......B\n" +
            "......BB\n" +
            ".....BBB";

        // Black to move: a1 flips one disc (b1), d8 flips two discs (c8 and b8).
        private const string BlackBestNotFirstText =
            ".WB.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "BWW.....";

        // White to move: a1 flips one disc (b1), d8 flips two discs (c8 and b8).
        private const string WhiteBestNotFirstText =
            ".BW.....\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "WBB.....";

        // Full board: 33 black, 31 white.
        private const string FullBlackWinsText =
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW";

        // Full board: 33 white, 31 black.
        private const string FullWhiteWinsText =
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB";

        // Full board: 32 white, 32 black.
        private const string FullDrawText =
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "WWWWWWWW\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB\n" +
            "BBBBBBBB";

        // P04: The constructor keeps the colour, the evaluator and the depth and sets the name "AlphaBeta".
        [TestMethod]
        public void Constructor_Arguments_SetsProperties()
        {
            // Arrange
            var evaluator = new HeuristicEvaluator();

            // Act
            var player = new AlphaBetaPlayer(PlayerColor.White, evaluator, 3);

            // Assert
            Assert.AreEqual(PlayerColor.White, player.Color);
            Assert.AreEqual("AlphaBeta", player.Name);
            Assert.AreSame(evaluator, player.Evaluator);
            Assert.AreEqual(3, player.Depth);
        }

        // P04: The least depth 1 is accepted.
        [TestMethod]
        public void Constructor_Depth1_SetsDepth()
        {
            // Arrange

            // Act
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);

            // Assert
            Assert.AreEqual(1, player.Depth);
        }

        // P04: The greatest depth 8 is accepted.
        [TestMethod]
        public void Constructor_Depth8_SetsDepth()
        {
            // Arrange

            // Act
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 8);

            // Assert
            Assert.AreEqual(8, player.Depth);
        }

        // P04: A null evaluator is rejected with ArgumentNullException.
        [TestMethod]
        public void Constructor_NullEvaluator_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new AlphaBetaPlayer(PlayerColor.Black, null, 2));
        }

        // P04: Depth 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_Depth0_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 0));
        }

        // P04: Depth 9 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_Depth9_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 9));
        }

        // P04: An unknown colour is rejected with ArgumentException, as in Player.
        [TestMethod]
        public void Constructor_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new AlphaBetaPlayer((PlayerColor)0, new HeuristicEvaluator(), 2));
        }

        // P04: The protected constructor keeps the given name.
        [TestMethod]
        public void ProtectedConstructor_Name_SetsName()
        {
            // Arrange
            var evaluator = new HeuristicEvaluator();

            // Act
            var player = new NamedAlphaBetaPlayer(PlayerColor.Black, evaluator, 2, "Learned");

            // Assert
            Assert.AreEqual("Learned", player.Name);
            Assert.AreEqual(PlayerColor.Black, player.Color);
            Assert.AreSame(evaluator, player.Evaluator);
            Assert.AreEqual(2, player.Depth);
        }

        // P04: The protected constructor rejects a null name with ArgumentNullException, as in Player.
        [TestMethod]
        public void ProtectedConstructor_NullName_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new NamedAlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 2, null));
        }

        // P03: A null board is rejected with ArgumentNullException before the token is checked.
        [TestMethod]
        public void ChooseMove_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 2);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => player.ChooseMove(null, new CancellationToken(true)));
        }

        // P03: A cancelled token throws OperationCanceledException before the valid moves are checked; the board is not changed.
        [TestMethod]
        public void ChooseMove_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(BlackMustPassText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 2);

            // Act & Assert
            Assert.ThrowsException<OperationCanceledException>(() => player.ChooseMove(board, new CancellationToken(true)));
            Assert.AreEqual(BlackMustPassText, board.ToString());
        }

        // P03: Without a valid move of the colour the choice throws InvalidOperationException; the board is not changed.
        [TestMethod]
        public void ChooseMove_NoValidMove_ThrowsInvalidOperationException()
        {
            // Arrange
            Board board = CreateBoard(BlackMustPassText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 2);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => player.ChooseMove(board, CancellationToken.None));
            Assert.AreEqual(BlackMustPassText, board.ToString());
        }

        // P08: Initial position with black to move, depth 0: Search equals the reference minimax.
        [TestMethod]
        public void Search_InitialDepth0_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            double expected = Minimax(board, PlayerColor.Black, 0, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P08: Initial position with black to move, depth 1: Search equals the reference minimax.
        [TestMethod]
        public void Search_InitialDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            double expected = Minimax(board, PlayerColor.Black, 1, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P08: Initial position with black to move, depth 2: Search equals the reference minimax.
        [TestMethod]
        public void Search_InitialDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            double expected = Minimax(board, PlayerColor.Black, 2, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P08: Initial position with black to move, depth 3: Search equals the reference minimax.
        [TestMethod]
        public void Search_InitialDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            double expected = Minimax(board, PlayerColor.Black, 3, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P08: Initial position with black to move, depth 4: Search equals the reference minimax.
        [TestMethod]
        public void Search_InitialDepth4_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            double expected = Minimax(board, PlayerColor.Black, 4, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 4, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P08: Middle of a game with white to move, depth 0: Search equals the reference minimax.
        [TestMethod]
        public void Search_MiddleDepth0_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            double expected = Minimax(board, PlayerColor.White, 0, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P08: Middle of a game with white to move, depth 1: Search equals the reference minimax.
        [TestMethod]
        public void Search_MiddleDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            double expected = Minimax(board, PlayerColor.White, 1, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P08: Middle of a game with white to move, depth 2: Search equals the reference minimax.
        [TestMethod]
        public void Search_MiddleDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            double expected = Minimax(board, PlayerColor.White, 2, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P08: Middle of a game with white to move, depth 3: Search equals the reference minimax.
        [TestMethod]
        public void Search_MiddleDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            double expected = Minimax(board, PlayerColor.White, 3, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P08: Middle of a game with white to move, depth 4: Search equals the reference minimax.
        [TestMethod]
        public void Search_MiddleDepth4_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MiddleText);
            double expected = Minimax(board, PlayerColor.White, 4, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 4, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MiddleText, board.ToString());
        }

        // P08: White must pass at the root, depth 0: Search equals the reference minimax.
        [TestMethod]
        public void Search_SideMustPassDepth0_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            double expected = Minimax(board, PlayerColor.White, 0, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P08: White must pass at the root, depth 1: Search equals the reference minimax.
        [TestMethod]
        public void Search_SideMustPassDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            double expected = Minimax(board, PlayerColor.White, 1, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P08: White must pass at the root, depth 2: Search equals the reference minimax.
        [TestMethod]
        public void Search_SideMustPassDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            double expected = Minimax(board, PlayerColor.White, 2, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P08: White must pass at the root, depth 3: Search equals the reference minimax.
        [TestMethod]
        public void Search_SideMustPassDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            double expected = Minimax(board, PlayerColor.White, 3, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P08: White must pass at the root, depth 4: Search equals the reference minimax.
        [TestMethod]
        public void Search_SideMustPassDepth4_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            double expected = Minimax(board, PlayerColor.White, 4, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 4, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(WhiteMustPassText, board.ToString());
        }

        // P08: White must pass after each black move, depth 0: Search equals the reference minimax.
        [TestMethod]
        public void Search_OpponentMustPassDepth0_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            double expected = Minimax(board, PlayerColor.Black, 0, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P08: White must pass after each black move, depth 1: Search equals the reference minimax.
        [TestMethod]
        public void Search_OpponentMustPassDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            double expected = Minimax(board, PlayerColor.Black, 1, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P08: White must pass after each black move, depth 2: Search equals the reference minimax.
        [TestMethod]
        public void Search_OpponentMustPassDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            double expected = Minimax(board, PlayerColor.Black, 2, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P08: White must pass after each black move, depth 3: Search equals the reference minimax.
        [TestMethod]
        public void Search_OpponentMustPassDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            double expected = Minimax(board, PlayerColor.Black, 3, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P08: White must pass after each black move, depth 4: Search equals the reference minimax.
        [TestMethod]
        public void Search_OpponentMustPassDepth4_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            double expected = Minimax(board, PlayerColor.Black, 4, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.Black, 4, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(MoveThenPassText, board.ToString());
        }

        // P08: Two moves before the end with white to move, depth 0: Search equals the reference minimax.
        [TestMethod]
        public void Search_NearEndDepth0_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            double expected = Minimax(board, PlayerColor.White, 0, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(NearEndText, board.ToString());
        }

        // P08: Two moves before the end with white to move, depth 1: Search equals the reference minimax.
        [TestMethod]
        public void Search_NearEndDepth1_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            double expected = Minimax(board, PlayerColor.White, 1, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(NearEndText, board.ToString());
        }

        // P08: Two moves before the end with white to move, depth 2: Search equals the reference minimax.
        [TestMethod]
        public void Search_NearEndDepth2_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            double expected = Minimax(board, PlayerColor.White, 2, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(NearEndText, board.ToString());
        }

        // P08: Two moves before the end with white to move, depth 3: Search equals the reference minimax.
        [TestMethod]
        public void Search_NearEndDepth3_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            double expected = Minimax(board, PlayerColor.White, 3, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(NearEndText, board.ToString());
        }

        // P08: Two moves before the end with white to move, depth 4: Search equals the reference minimax.
        [TestMethod]
        public void Search_NearEndDepth4_EqualsMinimax()
        {
            // Arrange
            Board board = CreateBoard(NearEndText);
            double expected = Minimax(board, PlayerColor.White, 4, new HeuristicEvaluator());

            // Act
            double actual = CreateSearcher().Search(board, PlayerColor.White, 4, CancellationToken.None);

            // Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(NearEndText, board.ToString());
        }

        // P09: Black chooses the proven win d6 (+2) over moves whose positions are evaluated 0.99.
        [TestMethod]
        public void ChooseMove_BlackHasWinningMove_ChoosesWin()
        {
            // Arrange
            Board board = CreateBoard(BlackWinsByD6Text);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.99), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d6"), move);
            Assert.AreEqual(BlackWinsByD6Text, board.ToString());
        }

        // P09: White chooses the proven win d6 (-2) over moves whose positions are evaluated -0.99.
        [TestMethod]
        public void ChooseMove_WhiteHasWinningMove_ChoosesWin()
        {
            // Arrange
            Board board = CreateBoard(WhiteWinsByD6Text);
            var player = new AlphaBetaPlayer(PlayerColor.White, new ConstantEvaluator(-0.99), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d6"), move);
        }

        // P09: Black does not choose the first move a1, a proven loss (-2), when a3 is evaluated 0.99.
        [TestMethod]
        public void ChooseMove_BlackFirstMoveLoses_AvoidsLoss()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.99), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("a3"), move);
        }

        // P09: White does not choose the first move a1, a proven loss (+2), when a3 is evaluated -0.99.
        [TestMethod]
        public void ChooseMove_WhiteFirstMoveLoses_AvoidsLoss()
        {
            // Arrange
            Board board = CreateBoard(WhiteLosesByA1Text);
            var player = new AlphaBetaPlayer(PlayerColor.White, new ConstantEvaluator(-0.99), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("a3"), move);
        }

        // P09: A proven loss (-2) is worse for black than the worst non-terminal value -0.99.
        [TestMethod]
        public void ChooseMove_BlackFirstMoveLosesOtherEvaluatedWorst_AvoidsLoss()
        {
            // Arrange
            Board board = CreateBoard(BlackLosesByA1Text);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(-0.99), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("a3"), move);
        }

        // P10: White must pass; at depth 1 the pass leads to depth 0, and the evaluator gets the same board with black to move.
        [TestMethod]
        public void Search_SideMustPassDepth1_EvaluatesSameBoardForOpponent()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);
            var heuristic = new HeuristicEvaluator();
            var recorder = new RecordingEvaluator(heuristic);
            var player = new AlphaBetaPlayer(PlayerColor.Black, recorder, 1);
            double expected = Minimax(board, PlayerColor.White, 1, heuristic);

            // Act
            double value = player.Search(board, PlayerColor.White, 1, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { WhiteMustPassText }, recorder.Boards);
            CollectionAssert.AreEqual(new[] { PlayerColor.Black }, recorder.Sides);
            Assert.AreEqual(heuristic.Evaluate(board, PlayerColor.Black), value);
            Assert.AreEqual(expected, value);
        }

        // P10: After each black move white must pass; at depth 2 the evaluator gets both boards after the pass with black to move.
        [TestMethod]
        public void Search_OpponentMustPassDepth2_EvaluatesBoardsAfterPass()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var heuristic = new HeuristicEvaluator();
            var recorder = new RecordingEvaluator(heuristic);
            var player = new AlphaBetaPlayer(PlayerColor.Black, recorder, 1);
            double expected = Minimax(board, PlayerColor.Black, 2, heuristic);

            // Act
            double value = player.Search(board, PlayerColor.Black, 2, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { WhiteMustPassText, MoveThenPassAfterF8Text }, recorder.Boards);
            CollectionAssert.AreEqual(new[] { PlayerColor.Black, PlayerColor.Black }, recorder.Sides);
            Assert.AreEqual(expected, value);
        }

        // P10: The choice at depth 2 spends the second unit of depth on the pass of white.
        [TestMethod]
        public void ChooseMove_OpponentMustPassDepth2_EvaluatesBoardsAfterPass()
        {
            // Arrange
            Board board = CreateBoard(MoveThenPassText);
            var recorder = new RecordingEvaluator(new HeuristicEvaluator());
            var player = new AlphaBetaPlayer(PlayerColor.Black, recorder, 2);

            // Act
            player.ChooseMove(board, CancellationToken.None);

            // Assert
            CollectionAssert.AreEqual(new[] { WhiteMustPassText, MoveThenPassAfterF8Text }, recorder.Boards);
            CollectionAssert.AreEqual(new[] { PlayerColor.Black, PlayerColor.Black }, recorder.Sides);
        }

        // P11: With equal values black chooses the first valid move in cell order (d3).
        [TestMethod]
        public void ChooseMove_BlackEqualValues_ReturnsFirstMove()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.0), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d3"), move);
        }

        // P11: With equal values white chooses the first valid move in cell order (e3).
        [TestMethod]
        public void ChooseMove_WhiteEqualValues_ReturnsFirstMove()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.White, new ConstantEvaluator(0.0), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("e3"), move);
        }

        // P11: With equal values at depth 3 black chooses the first valid move in cell order (d3).
        [TestMethod]
        public void ChooseMove_BlackEqualValuesDepth3_ReturnsFirstMove()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.0), 3);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d3"), move);
        }

        // P12: White minimizes: a1 gives (2 - 4) / 100, d8 gives (1 - 5) / 100; white chooses d8.
        [TestMethod]
        public void ChooseMove_WhiteDifferentValues_ReturnsMinimum()
        {
            // Arrange
            Board board = CreateBoard(WhiteBestNotFirstText);
            var player = new AlphaBetaPlayer(PlayerColor.White, new DiscCountEvaluator(), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d8"), move);
        }

        // P12: Black maximizes in the mirrored position: a1 gives (4 - 2) / 100, d8 gives (5 - 1) / 100; black chooses d8.
        [TestMethod]
        public void ChooseMove_BlackDifferentValues_ReturnsMaximum()
        {
            // Arrange
            Board board = CreateBoard(BlackBestNotFirstText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new DiscCountEvaluator(), 1);

            // Act
            Move move = player.ChooseMove(board, CancellationToken.None);

            // Assert
            Assert.AreEqual(Move.Parse("d8"), move);
        }

        // P12: With white to move the search value is the minimum over the moves, (1 - 5) / 100.
        [TestMethod]
        public void Search_WhiteToMoveDepth1_ReturnsMinimum()
        {
            // Arrange
            Board board = CreateBoard(WhiteBestNotFirstText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new DiscCountEvaluator(), 1);

            // Act
            double value = player.Search(board, PlayerColor.White, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual((1 - 5) / 100.0, value);
        }

        // P12: With black to move the search value is the maximum over the moves, (5 - 1) / 100.
        [TestMethod]
        public void Search_BlackToMoveDepth1_ReturnsMaximum()
        {
            // Arrange
            Board board = CreateBoard(BlackBestNotFirstText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new DiscCountEvaluator(), 1);

            // Act
            double value = player.Search(board, PlayerColor.Black, 1, CancellationToken.None);

            // Assert
            Assert.AreEqual((5 - 1) / 100.0, value);
        }

        // P13: A finished game won by black is valued +2 at depth 0.
        [TestMethod]
        public void Search_BlackWonDepth0_ReturnsPlus2()
        {
            // Arrange
            Board board = CreateBoard(FullBlackWinsText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.Black, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(2.0, value);
        }

        // P13: A finished game won by black is valued +2 at depth 3.
        [TestMethod]
        public void Search_BlackWonDepth3_ReturnsPlus2()
        {
            // Arrange
            Board board = CreateBoard(FullBlackWinsText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.White, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(2.0, value);
        }

        // P13: A finished game won by white is valued -2 at depth 0.
        [TestMethod]
        public void Search_WhiteWonDepth0_ReturnsMinus2()
        {
            // Arrange
            Board board = CreateBoard(FullWhiteWinsText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.White, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(-2.0, value);
        }

        // P13: A finished game won by white is valued -2 at depth 3.
        [TestMethod]
        public void Search_WhiteWonDepth3_ReturnsMinus2()
        {
            // Arrange
            Board board = CreateBoard(FullWhiteWinsText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.Black, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(-2.0, value);
        }

        // P13: A finished draw is valued 0 at depth 0.
        [TestMethod]
        public void Search_DrawDepth0_ReturnsZero()
        {
            // Arrange
            Board board = CreateBoard(FullDrawText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.Black, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(0.0, value);
        }

        // P13: A finished draw is valued 0 at depth 3.
        [TestMethod]
        public void Search_DrawDepth3_ReturnsZero()
        {
            // Arrange
            Board board = CreateBoard(FullDrawText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ConstantEvaluator(0.5), 1);

            // Act
            double value = player.Search(board, PlayerColor.White, 3, CancellationToken.None);

            // Assert
            Assert.AreEqual(0.0, value);
        }

        // P13: A finished game is valued without calling the evaluator.
        [TestMethod]
        public void Search_GameOver_DoesNotCallEvaluator()
        {
            // Arrange
            Board board = CreateBoard(FullWhiteWinsText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ThrowingEvaluator(), 1);

            // Act
            double value = player.Search(board, PlayerColor.Black, 2, CancellationToken.None);

            // Assert
            Assert.AreEqual(-2.0, value);
        }

        // P13: At depth 0 an unfinished position gets the value of the evaluator for the given side to move.
        [TestMethod]
        public void Search_Depth0_ReturnsEvaluatorValue()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var recorder = new RecordingEvaluator(new ConstantEvaluator(0.37));
            var player = new AlphaBetaPlayer(PlayerColor.Black, recorder, 1);

            // Act
            double value = player.Search(board, PlayerColor.White, 0, CancellationToken.None);

            // Assert
            Assert.AreEqual(0.37, value);
            CollectionAssert.AreEqual(new[] { InitialText }, recorder.Boards);
            CollectionAssert.AreEqual(new[] { PlayerColor.White }, recorder.Sides);
        }

        // P13: Depth -1 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Search_NegativeDepth_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => player.Search(board, PlayerColor.Black, -1, CancellationToken.None));
        }

        // P13: A null board is rejected with ArgumentNullException.
        [TestMethod]
        public void Search_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => player.Search(null, PlayerColor.Black, 1, CancellationToken.None));
        }

        // P13: An unknown side to move is rejected with ArgumentException.
        [TestMethod]
        public void Search_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => player.Search(board, (PlayerColor)0, 1, CancellationToken.None));
        }

        // P13: A cancelled token throws OperationCanceledException at the root of the search.
        [TestMethod]
        public void Search_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);

            // Act & Assert
            Assert.ThrowsException<OperationCanceledException>(() => player.Search(board, PlayerColor.Black, 2, new CancellationToken(true)));
        }

        // P13: The token is checked in every node: cancelled after the first leaf, the search stops at the next node.
        [TestMethod]
        public void Search_CancelledAfterFirstLeaf_ThrowsOperationCanceledException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            using (var source = new CancellationTokenSource())
            {
                var evaluator = new CancellingEvaluator(source);
                var player = new AlphaBetaPlayer(PlayerColor.Black, evaluator, 1);

                // Act & Assert
                Assert.ThrowsException<OperationCanceledException>(() => player.Search(board, PlayerColor.Black, 2, source.Token));
                Assert.AreEqual(1, evaluator.Calls);
            }
        }

        // P14: OverflowException of the evaluator passes through ChooseMove; the board is not changed.
        [TestMethod]
        public void ChooseMove_EvaluatorThrowsOverflow_ThrowsOverflowException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ThrowingEvaluator(), 2);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(() => player.ChooseMove(board, CancellationToken.None));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // P14: OverflowException of the evaluator passes through Search; the board is not changed.
        [TestMethod]
        public void Search_EvaluatorThrowsOverflow_ThrowsOverflowException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);
            var player = new AlphaBetaPlayer(PlayerColor.Black, new ThrowingEvaluator(), 1);

            // Act & Assert
            Assert.ThrowsException<OverflowException>(() => player.Search(board, PlayerColor.Black, 2, CancellationToken.None));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // Creates a searcher with the heuristic evaluator; Search does not depend on the colour and the depth of the player.
        private static AlphaBetaPlayer CreateSearcher()
        {
            return new AlphaBetaPlayer(PlayerColor.Black, new HeuristicEvaluator(), 1);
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

        // Test player that calls the protected constructor with a name.
        private sealed class NamedAlphaBetaPlayer : AlphaBetaPlayer
        {
            public NamedAlphaBetaPlayer(PlayerColor color, IEvaluator evaluator, int depth, string name)
                : base(color, evaluator, depth, name)
            {
            }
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

        // Test evaluator: (black discs - white discs) / 100.
        private sealed class DiscCountEvaluator : IEvaluator
        {
            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                return (board.Count(PlayerColor.Black) - board.Count(PlayerColor.White)) / 100.0;
            }
        }

        // Test evaluator: records every board and side to move and returns the value of the inner evaluator.
        private sealed class RecordingEvaluator : IEvaluator
        {
            private readonly IEvaluator inner;

            public RecordingEvaluator(IEvaluator inner)
            {
                this.inner = inner;
            }

            public List<string> Boards { get; } = new List<string>();

            public List<PlayerColor> Sides { get; } = new List<PlayerColor>();

            public double Evaluate(Board board, PlayerColor sideToMove)
            {
                Boards.Add(board.ToString());
                Sides.Add(sideToMove);
                return inner.Evaluate(board, sideToMove);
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
