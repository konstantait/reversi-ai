using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class RulesUnitTest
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

        // Black plays d4: closed runs north (d3, d2), east (e4) and south-west (c5);
        // the runs south (d5, open end) and west (c4, b4, a4, board edge) are not closed.
        private const string SeveralDirectionsText =
            "...B....\n" +
            "...W....\n" +
            "...W....\n" +
            "WWW.WB..\n" +
            "..WW....\n" +
            ".B......\n" +
            "........\n" +
            ".......W";

        private const string SeveralDirectionsAfterD4Text =
            "...B....\n" +
            "...B....\n" +
            "...B....\n" +
            "WWWBBB..\n" +
            "..BW....\n" +
            ".B......\n" +
            "........\n" +
            ".......W";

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

        // No moves for either side with empty cells: 2 black, 1 white.
        private const string BlockedBlackWinsText =
            "BB......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // No moves for either side with empty cells: 1 black, 1 white.
        private const string BlockedDrawText =
            "B.......\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            ".......W";

        // Black plays d4 and closes a run of white discs in each of the 8 directions ("star"):
        // north-west c3, b2 (closed by a1); north d3 (d2); north-east e3, f2 (g1); west c4 (b4);
        // east e4, f4, g4 (h4); south-west c5 (b6); south d5, d6 (d7); south-east e5, f6, g7 (h8).
        private const string StarText =
            "B.....B.\n" +
            ".W.B.W..\n" +
            "..WWW...\n" +
            ".BW.WWWB\n" +
            "..WWW...\n" +
            ".B.W.W..\n" +
            "...B..W.\n" +
            ".......B";

        private const string StarAfterD4Text =
            "B.....B.\n" +
            ".B.B.B..\n" +
            "..BBB...\n" +
            ".BBBBBBB\n" +
            "..BBB...\n" +
            ".B.B.B..\n" +
            "...B..B.\n" +
            ".......B";

        // Black plays a1: east b1-g1 (closed by h1), south a2-a7 (a8), south-east b2-g7 (h8); 6 white discs each.
        private const string CornerA1Text =
            ".WWWWWWB\n" +
            "WW......\n" +
            "W.W.....\n" +
            "W..W....\n" +
            "W...W...\n" +
            "W....W..\n" +
            "W.....W.\n" +
            "B......B";

        private const string CornerA1AfterText =
            "BBBBBBBB\n" +
            "BB......\n" +
            "B.B.....\n" +
            "B..B....\n" +
            "B...B...\n" +
            "B....B..\n" +
            "B.....B.\n" +
            "B......B";

        // Black plays h1: west g1-b1 (closed by a1), south h2-h7 (h8), south-west g2-b7 (a8); 6 white discs each.
        private const string CornerH1Text =
            "BWWWWWW.\n" +
            "......WW\n" +
            ".....W.W\n" +
            "....W..W\n" +
            "...W...W\n" +
            "..W....W\n" +
            ".W.....W\n" +
            "B......B";

        private const string CornerH1AfterText =
            "BBBBBBBB\n" +
            "......BB\n" +
            ".....B.B\n" +
            "....B..B\n" +
            "...B...B\n" +
            "..B....B\n" +
            ".B.....B\n" +
            "B......B";

        // Black plays a8: north a7-a2 (closed by a1), east b8-g8 (h8), north-east b7-g2 (h1); 6 white discs each.
        private const string CornerA8Text =
            "B......B\n" +
            "W.....W.\n" +
            "W....W..\n" +
            "W...W...\n" +
            "W..W....\n" +
            "W.W.....\n" +
            "WW......\n" +
            ".WWWWWWB";

        private const string CornerA8AfterText =
            "B......B\n" +
            "B.....B.\n" +
            "B....B..\n" +
            "B...B...\n" +
            "B..B....\n" +
            "B.B.....\n" +
            "BB......\n" +
            "BBBBBBBB";

        // Black plays h8: north h7-h2 (closed by h1), west g8-b8 (a8), north-west g7-b2 (a1); 6 white discs each.
        private const string CornerH8Text =
            "B......B\n" +
            ".W.....W\n" +
            "..W....W\n" +
            "...W...W\n" +
            "....W..W\n" +
            ".....W.W\n" +
            "......WW\n" +
            "BWWWWWW.";

        private const string CornerH8AfterText =
            "B......B\n" +
            ".B.....B\n" +
            "..B....B\n" +
            "...B...B\n" +
            "....B..B\n" +
            ".....B.B\n" +
            "......BB\n" +
            "BBBBBBBB";

        // C02: Black has exactly 4 moves in the initial position: d3, c4, f5, e6 in this order.
        [TestMethod]
        public void GetValidMoves_InitialBlack_ReturnsD3C4F5E6()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Move[] moves = Rules.GetValidMoves(board, PlayerColor.Black);

            // Assert
            CollectionAssert.AreEqual(
                new[] { Move.Parse("d3"), Move.Parse("c4"), Move.Parse("f5"), Move.Parse("e6") },
                moves);
        }

        // C02: White has exactly 4 moves in the initial position: e3, f4, c5, d6 in this order.
        [TestMethod]
        public void GetValidMoves_InitialWhite_ReturnsE3F4C5D6()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Move[] moves = Rules.GetValidMoves(board, PlayerColor.White);

            // Assert
            CollectionAssert.AreEqual(
                new[] { Move.Parse("e3"), Move.Parse("f4"), Move.Parse("c5"), Move.Parse("d6") },
                moves);
        }

        // C02: d3 is a valid move for black in the initial position.
        [TestMethod]
        public void IsValidMove_InitialBlackD3_ReturnsTrue()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            bool valid = Rules.IsValidMove(board, PlayerColor.Black, Move.Parse("d3"));

            // Assert
            Assert.IsTrue(valid);
        }

        // C03: Black d3 in the initial position flips only d4.
        [TestMethod]
        public void GetFlips_InitialBlackD3_ReturnsD4()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("d3"));

            // Assert
            CollectionAssert.AreEqual(new[] { Move.Parse("d4") }, flips);
        }

        // C03: After black d3 the new board has 4 black and 1 white discs.
        [TestMethod]
        public void Apply_InitialBlackD3_ReturnsFourBlackOneWhite()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("d3"));

            // Assert
            Assert.AreEqual(4, result.Count(PlayerColor.Black));
            Assert.AreEqual(1, result.Count(PlayerColor.White));
            Assert.AreEqual(AfterD3Text, result.ToString());
        }

        // C03: Apply does not change the source board.
        [TestMethod]
        public void Apply_InitialBlackD3_SourceUnchanged()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("d3"));

            // Assert
            Assert.AreNotSame(board, result);
            Assert.AreEqual(InitialText, board.ToString());
        }

        // C04: GetFlips returns all discs of all closed runs in ascending cell order.
        [TestMethod]
        public void GetFlips_SeveralDirections_ReturnsAllRunsInCellOrder()
        {
            // Arrange
            Board board = CreateBoard(SeveralDirectionsText);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            CollectionAssert.AreEqual(
                new[] { Move.Parse("d2"), Move.Parse("d3"), Move.Parse("e4"), Move.Parse("c5") },
                flips);
        }

        // C04: Apply flips only the discs of closed runs and places the new disc.
        [TestMethod]
        public void Apply_SeveralDirections_FlipsOnlyClosedRuns()
        {
            // Arrange
            Board board = CreateBoard(SeveralDirectionsText);

            // Act
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            Assert.AreEqual(SeveralDirectionsAfterD4Text, result.ToString());
            Assert.AreEqual(SeveralDirectionsText, board.ToString());
        }

        // C05: A move to an occupied cell is not valid.
        [TestMethod]
        public void IsValidMove_OccupiedCell_ReturnsFalse()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            bool valid = Rules.IsValidMove(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            Assert.IsFalse(valid);
        }

        // C05: GetFlips of a move to an occupied cell is empty.
        [TestMethod]
        public void GetFlips_OccupiedCell_ReturnsEmpty()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            Assert.AreEqual(0, flips.Length);
        }

        // C05: Apply of a move to an occupied cell throws ArgumentException; the board is unchanged.
        [TestMethod]
        public void Apply_OccupiedCell_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.Apply(board, PlayerColor.Black, Move.Parse("d4")));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // C05: A move to an empty cell without flips is not valid.
        [TestMethod]
        public void IsValidMove_EmptyCellWithoutFlips_ReturnsFalse()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            bool valid = Rules.IsValidMove(board, PlayerColor.Black, Move.Parse("a1"));

            // Assert
            Assert.IsFalse(valid);
        }

        // C05: GetFlips of a move to an empty cell without flips is empty.
        [TestMethod]
        public void GetFlips_EmptyCellWithoutFlips_ReturnsEmpty()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("c3"));

            // Assert
            Assert.AreEqual(0, flips.Length);
        }

        // C05: Apply of a move to an empty cell without flips throws ArgumentException; the board is unchanged.
        [TestMethod]
        public void Apply_EmptyCellWithoutFlips_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.Apply(board, PlayerColor.Black, Move.Parse("a1")));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // C06: The side that must pass has no valid move; the opponent has one.
        [TestMethod]
        public void HasValidMove_WhiteMustPass_FalseForWhiteTrueForBlack()
        {
            // Arrange
            Board board = CreateBoard(WhiteMustPassText);

            // Act
            bool white = Rules.HasValidMove(board, PlayerColor.White);
            bool black = Rules.HasValidMove(board, PlayerColor.Black);

            // Assert
            Assert.IsFalse(white);
            Assert.IsTrue(black);
            Assert.AreEqual(0, Rules.GetValidMoves(board, PlayerColor.White).Length);
            Assert.IsFalse(Rules.IsGameOver(board));
        }

        // C08: A full board is a finished game.
        [TestMethod]
        public void IsGameOver_FullBoard_ReturnsTrue()
        {
            // Arrange
            Board board = CreateBoard(FullWhiteWinsText);

            // Act
            bool over = Rules.IsGameOver(board);

            // Assert
            Assert.IsTrue(over);
        }

        // C08: A board with empty cells and no moves for either side is a finished game.
        [TestMethod]
        public void IsGameOver_NoMovesWithEmptyCells_ReturnsTrue()
        {
            // Arrange
            Board board = CreateBoard(BlockedBlackWinsText);

            // Act
            bool over = Rules.IsGameOver(board);

            // Assert
            Assert.IsTrue(over);
            Assert.IsFalse(Rules.HasValidMove(board, PlayerColor.Black));
            Assert.IsFalse(Rules.HasValidMove(board, PlayerColor.White));
        }

        // C08: The initial position is not a finished game.
        [TestMethod]
        public void IsGameOver_InitialBoard_ReturnsFalse()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act
            bool over = Rules.IsGameOver(board);

            // Assert
            Assert.IsFalse(over);
        }

        // C08: On a full board with more white discs the winner is white.
        [TestMethod]
        public void GetWinner_FullBoardMoreWhite_ReturnsWhite()
        {
            // Arrange
            Board board = CreateBoard(FullWhiteWinsText);

            // Act
            PlayerColor? winner = Rules.GetWinner(board);

            // Assert
            Assert.AreEqual(PlayerColor.White, winner);
        }

        // C08: On a finished board with empty cells and more black discs the winner is black.
        [TestMethod]
        public void GetWinner_NoMovesMoreBlack_ReturnsBlack()
        {
            // Arrange
            Board board = CreateBoard(BlockedBlackWinsText);

            // Act
            PlayerColor? winner = Rules.GetWinner(board);

            // Assert
            Assert.AreEqual(PlayerColor.Black, winner);
        }

        // C09: A full board with 32 discs of each colour is a draw.
        [TestMethod]
        public void GetWinner_FullBoardEqualCounts_ReturnsNull()
        {
            // Arrange
            Board board = CreateBoard(FullDrawText);

            // Act
            PlayerColor? winner = Rules.GetWinner(board);

            // Assert
            Assert.IsTrue(Rules.IsGameOver(board));
            Assert.IsNull(winner);
        }

        // C09: A finished board with empty cells and equal counts is a draw.
        [TestMethod]
        public void GetWinner_NoMovesEqualCounts_ReturnsNull()
        {
            // Arrange
            Board board = CreateBoard(BlockedDrawText);

            // Act
            PlayerColor? winner = Rules.GetWinner(board);

            // Assert
            Assert.IsTrue(Rules.IsGameOver(board));
            Assert.IsNull(winner);
        }

        // C19: The opponent of black is white.
        [TestMethod]
        public void Opponent_Black_ReturnsWhite()
        {
            // Arrange

            // Act
            PlayerColor opponent = Rules.Opponent(PlayerColor.Black);

            // Assert
            Assert.AreEqual(PlayerColor.White, opponent);
        }

        // C19: The opponent of white is black.
        [TestMethod]
        public void Opponent_White_ReturnsBlack()
        {
            // Arrange

            // Act
            PlayerColor opponent = Rules.Opponent(PlayerColor.White);

            // Assert
            Assert.AreEqual(PlayerColor.Black, opponent);
        }

        // C19: Opponent rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void Opponent_UnknownColour_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.Opponent((PlayerColor)0));
        }

        // C15: GetValidMoves rejects a null board with ArgumentNullException.
        [TestMethod]
        public void GetValidMoves_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.GetValidMoves(null, PlayerColor.Black));
        }

        // C15: IsValidMove rejects a null board with ArgumentNullException.
        [TestMethod]
        public void IsValidMove_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.IsValidMove(null, PlayerColor.Black, Move.Parse("d3")));
        }

        // C15: GetFlips rejects a null board with ArgumentNullException.
        [TestMethod]
        public void GetFlips_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.GetFlips(null, PlayerColor.Black, Move.Parse("d3")));
        }

        // C15: Apply rejects a null board with ArgumentNullException.
        [TestMethod]
        public void Apply_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.Apply(null, PlayerColor.Black, Move.Parse("d3")));
        }

        // C15: HasValidMove rejects a null board with ArgumentNullException.
        [TestMethod]
        public void HasValidMove_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.HasValidMove(null, PlayerColor.Black));
        }

        // C15: IsGameOver rejects a null board with ArgumentNullException.
        [TestMethod]
        public void IsGameOver_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.IsGameOver(null));
        }

        // C15: GetWinner rejects a null board with ArgumentNullException.
        [TestMethod]
        public void GetWinner_NullBoard_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Rules.GetWinner(null));
        }

        // C15: GetValidMoves rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void GetValidMoves_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.GetValidMoves(board, (PlayerColor)0));
        }

        // C15: IsValidMove rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void IsValidMove_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.IsValidMove(board, (PlayerColor)0, Move.Parse("d3")));
        }

        // C15: GetFlips rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void GetFlips_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.GetFlips(board, (PlayerColor)0, Move.Parse("d3")));
        }

        // C15: Apply rejects an unknown colour with ArgumentException; the board is unchanged.
        [TestMethod]
        public void Apply_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.Apply(board, (PlayerColor)0, Move.Parse("d3")));
            Assert.AreEqual(InitialText, board.ToString());
        }

        // C15: HasValidMove rejects an unknown colour with ArgumentException.
        [TestMethod]
        public void HasValidMove_UnknownColour_ThrowsArgumentException()
        {
            // Arrange
            Board board = CreateBoard(InitialText);

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => Rules.HasValidMove(board, (PlayerColor)0));
        }

        // C20: Black d4 closes runs in all 8 directions at once (see StarText); GetFlips returns
        // the 15 discs of the 8 runs in ascending cell order.
        [TestMethod]
        public void GetFlips_StarAllEightDirections_ReturnsAllRunsInCellOrder()
        {
            // Arrange
            Board board = CreateBoard(StarText);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            CollectionAssert.AreEqual(
                ParseMoves("b2", "f2", "c3", "d3", "e3", "c4", "e4", "f4", "g4", "c5", "d5", "e5", "d6", "f6", "g7"),
                flips);
        }

        // C20: Black d4 on StarText flips all 8 runs and places the new disc; the source board is unchanged.
        [TestMethod]
        public void Apply_StarAllEightDirections_FlipsAllRuns()
        {
            // Arrange
            Board board = CreateBoard(StarText);

            // Act
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("d4"));

            // Assert
            Assert.AreEqual(StarAfterD4Text, result.ToString());
            Assert.AreEqual(StarText, board.ToString());
        }

        // C21: Black a1 closes three runs of 6 discs on the opposite edges (east, south, south-east):
        // GetFlips returns 18 discs in cell order, and Apply gives the exact board.
        [TestMethod]
        public void GetFlipsAndApply_CornerA1ThreeEdgeRuns_FlipsEighteen()
        {
            // Arrange
            Board board = CreateBoard(CornerA1Text);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("a1"));
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("a1"));

            // Assert
            CollectionAssert.AreEqual(
                ParseMoves("b1", "c1", "d1", "e1", "f1", "g1", "a2", "b2", "a3", "c3", "a4", "d4", "a5", "e5", "a6", "f6", "a7", "g7"),
                flips);
            Assert.AreEqual(CornerA1AfterText, result.ToString());
        }

        // C21: Black h1 closes three runs of 6 discs on the opposite edges (west, south, south-west):
        // GetFlips returns 18 discs in cell order, and Apply gives the exact board.
        [TestMethod]
        public void GetFlipsAndApply_CornerH1ThreeEdgeRuns_FlipsEighteen()
        {
            // Arrange
            Board board = CreateBoard(CornerH1Text);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("h1"));
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("h1"));

            // Assert
            CollectionAssert.AreEqual(
                ParseMoves("b1", "c1", "d1", "e1", "f1", "g1", "g2", "h2", "f3", "h3", "e4", "h4", "d5", "h5", "c6", "h6", "b7", "h7"),
                flips);
            Assert.AreEqual(CornerH1AfterText, result.ToString());
        }

        // C21: Black a8 closes three runs of 6 discs on the opposite edges (north, east, north-east):
        // GetFlips returns 18 discs in cell order, and Apply gives the exact board.
        [TestMethod]
        public void GetFlipsAndApply_CornerA8ThreeEdgeRuns_FlipsEighteen()
        {
            // Arrange
            Board board = CreateBoard(CornerA8Text);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("a8"));
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("a8"));

            // Assert
            CollectionAssert.AreEqual(
                ParseMoves("a2", "g2", "a3", "f3", "a4", "e4", "a5", "d5", "a6", "c6", "a7", "b7", "b8", "c8", "d8", "e8", "f8", "g8"),
                flips);
            Assert.AreEqual(CornerA8AfterText, result.ToString());
        }

        // C21: Black h8 closes three runs of 6 discs on the opposite edges (north, west, north-west):
        // GetFlips returns 18 discs in cell order, and Apply gives the exact board.
        [TestMethod]
        public void GetFlipsAndApply_CornerH8ThreeEdgeRuns_FlipsEighteen()
        {
            // Arrange
            Board board = CreateBoard(CornerH8Text);

            // Act
            Move[] flips = Rules.GetFlips(board, PlayerColor.Black, Move.Parse("h8"));
            Board result = Rules.Apply(board, PlayerColor.Black, Move.Parse("h8"));

            // Assert
            CollectionAssert.AreEqual(
                ParseMoves("b2", "h2", "c3", "h3", "d4", "h4", "e5", "h5", "f6", "h6", "g7", "h7", "b8", "c8", "d8", "e8", "f8", "g8"),
                flips);
            Assert.AreEqual(CornerH8AfterText, result.ToString());
        }

        // Parses moves from "a1" to "h8" in the given order.
        private static Move[] ParseMoves(params string[] texts)
        {
            var moves = new Move[texts.Length];
            for (int index = 0; index < texts.Length; index++)
            {
                moves[index] = Move.Parse(texts[index]);
            }

            return moves;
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
    }
}
