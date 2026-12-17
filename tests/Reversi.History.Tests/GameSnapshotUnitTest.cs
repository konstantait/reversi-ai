using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reversi.History.Tests
{
    [TestClass]
    public class GameSnapshotUnitTest
    {
        // H01: Changing every cell of the source array after construction leaves the snapshot cells unchanged.
        [TestMethod]
        public void Constructor_SourceArrayModified_KeepsOriginalCells()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();
            var snapshot = new GameSnapshot(cells, 1, 1);

            // Act
            for (int index = 0; index < cells.Length; index++)
            {
                cells[index] = 1;
            }

            // Assert
            AssertCells(snapshot, CreateInitialCells());
        }

        // H02: Constructing a snapshot from null cells throws ArgumentNullException.
        [TestMethod]
        public void Constructor_NullCells_ThrowsArgumentNullException()
        {
            // Arrange
            sbyte[] cells = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new GameSnapshot(cells, 1, 1));
        }

        // H02: Constructing a snapshot from 63 cells throws ArgumentException.
        [TestMethod]
        public void Constructor_SixtyThreeCells_ThrowsArgumentException()
        {
            // Arrange
            var cells = new sbyte[63];

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new GameSnapshot(cells, 1, 1));
        }

        // H02: Constructing a snapshot from 65 cells throws ArgumentException.
        [TestMethod]
        public void Constructor_SixtyFiveCells_ThrowsArgumentException()
        {
            // Arrange
            var cells = new sbyte[65];

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new GameSnapshot(cells, 1, 1));
        }

        // H02: Constructing a snapshot with a cell value of 2 throws ArgumentException.
        [TestMethod]
        public void Constructor_CellValueTwo_ThrowsArgumentException()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();
            cells[10] = 2;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new GameSnapshot(cells, 1, 1));
        }

        // H02: Constructing a snapshot with SideToMove = 0 throws ArgumentException.
        [TestMethod]
        public void Constructor_SideToMoveZero_ThrowsArgumentException()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new GameSnapshot(cells, 0, 1));
        }

        // H03: Constructing a snapshot with MoveNumber = 0 throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_MoveNumberZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new GameSnapshot(cells, 1, 0));
        }

        // H03: Constructing a snapshot with MoveNumber = -1 throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_MoveNumberMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new GameSnapshot(cells, 1, -1));
        }

        // H03: Constructing a snapshot with MoveNumber = 1 succeeds and keeps the cells, side and number.
        [TestMethod]
        public void Constructor_MoveNumberOne_CreatesSnapshot()
        {
            // Arrange
            sbyte[] cells = CreateInitialCells();

            // Act
            var snapshot = new GameSnapshot(cells, 1, 1);

            // Assert
            Assert.AreEqual(1, snapshot.MoveNumber);
            Assert.AreEqual((sbyte)1, snapshot.SideToMove);
            AssertCells(snapshot, CreateInitialCells());
        }

        // H04: The snapshot indexer at 0 returns the first cell.
        [TestMethod]
        public void Indexer_IndexZero_ReturnsFirstCell()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateCornerCells(), 1, 1);

            // Act
            sbyte cell = snapshot[0];

            // Assert
            Assert.AreEqual((sbyte)1, cell);
        }

        // H04: The snapshot indexer at 63 returns the last cell.
        [TestMethod]
        public void Indexer_IndexSixtyThree_ReturnsLastCell()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateCornerCells(), 1, 1);

            // Act
            sbyte cell = snapshot[63];

            // Assert
            Assert.AreEqual((sbyte)(-1), cell);
        }

        // H04: The snapshot indexer at -1 throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Indexer_IndexMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateCornerCells(), 1, 1);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => snapshot[-1]);
        }

        // H04: The snapshot indexer at 64 throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Indexer_IndexSixtyFour_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateCornerCells(), 1, 1);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => snapshot[64]);
        }

        // H05: Two snapshots with equal cells, side and number are equal and have equal hash codes.
        [TestMethod]
        public void Equals_SameFields_ReturnsTrueWithEqualHashCodes()
        {
            // Arrange
            var first = new GameSnapshot(CreateInitialCells(), 1, 1);
            var second = new GameSnapshot(CreateInitialCells(), 1, 1);

            // Act
            bool firstEqualsSecond = first.Equals(second);
            bool secondEqualsFirst = second.Equals(first);

            // Assert
            Assert.AreNotSame(first, second);
            Assert.IsTrue(firstEqualsSecond);
            Assert.IsTrue(secondEqualsFirst);
            Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
        }

        // H05: Snapshots that differ only in cell 63 are not equal.
        [TestMethod]
        public void Equals_DifferentCell_ReturnsFalse()
        {
            // Arrange
            sbyte[] otherCells = CreateInitialCells();
            otherCells[63] = 1;
            var first = new GameSnapshot(CreateInitialCells(), 1, 1);
            var second = new GameSnapshot(otherCells, 1, 1);

            // Act
            bool firstEqualsSecond = first.Equals(second);
            bool secondEqualsFirst = second.Equals(first);

            // Assert
            Assert.IsFalse(firstEqualsSecond);
            Assert.IsFalse(secondEqualsFirst);
        }

        // H05: Snapshots that differ only in SideToMove are not equal.
        [TestMethod]
        public void Equals_DifferentSideToMove_ReturnsFalse()
        {
            // Arrange
            var first = new GameSnapshot(CreateInitialCells(), 1, 1);
            var second = new GameSnapshot(CreateInitialCells(), -1, 1);

            // Act
            bool firstEqualsSecond = first.Equals(second);
            bool secondEqualsFirst = second.Equals(first);

            // Assert
            Assert.IsFalse(firstEqualsSecond);
            Assert.IsFalse(secondEqualsFirst);
        }

        // H05: Snapshots that differ only in MoveNumber are not equal.
        [TestMethod]
        public void Equals_DifferentMoveNumber_ReturnsFalse()
        {
            // Arrange
            var first = new GameSnapshot(CreateInitialCells(), 1, 1);
            var second = new GameSnapshot(CreateInitialCells(), 1, 2);

            // Act
            bool firstEqualsSecond = first.Equals(second);
            bool secondEqualsFirst = second.Equals(first);

            // Assert
            Assert.IsFalse(firstEqualsSecond);
            Assert.IsFalse(secondEqualsFirst);
        }

        // H06: Snapshot Equals(null) returns false.
        [TestMethod]
        public void Equals_Null_ReturnsFalse()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateInitialCells(), 1, 1);

            // Act
            bool result = snapshot.Equals(null);

            // Assert
            Assert.IsFalse(result);
        }

        // H06: Snapshot Equals(an object of another type) returns false.
        [TestMethod]
        public void Equals_OtherType_ReturnsFalse()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateInitialCells(), 1, 1);
            object other = "SNAPSHOT B 1 (black 2, white 2)";

            // Act
            bool result = snapshot.Equals(other);

            // Assert
            Assert.IsFalse(result);
        }

        // H06: ToString of the initial position with black to move returns "SNAPSHOT B 1 (black 2, white 2)".
        [TestMethod]
        public void ToString_BlackToMove_ReturnsDiagnosticText()
        {
            // Arrange
            var snapshot = new GameSnapshot(CreateInitialCells(), 1, 1);

            // Act
            string text = snapshot.ToString();

            // Assert
            Assert.AreEqual("SNAPSHOT B 1 (black 2, white 2)", text);
        }

        // H06: ToString of a position with white to move returns "SNAPSHOT W 2 (black 4, white 1)".
        [TestMethod]
        public void ToString_WhiteToMove_ReturnsDiagnosticText()
        {
            // Arrange
            sbyte[] cells = CreateCells(
                "........",
                "........",
                "...B....",
                "...BB...",
                "...BW...",
                "........",
                "........",
                "........");
            var snapshot = new GameSnapshot(cells, -1, 2);

            // Act
            string text = snapshot.ToString();

            // Assert
            Assert.AreEqual("SNAPSHOT W 2 (black 4, white 1)", text);
        }

        private static sbyte[] CreateInitialCells()
        {
            return CreateCells(
                "........",
                "........",
                "........",
                "...WB...",
                "...BW...",
                "........",
                "........",
                "........");
        }

        private static sbyte[] CreateCornerCells()
        {
            return CreateCells(
                "BW......",
                "........",
                "........",
                "........",
                "........",
                "........",
                "........",
                "......BW");
        }

        private static sbyte[] CreateCells(params string[] rows)
        {
            var cells = new sbyte[64];
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    char symbol = rows[row][column];
                    cells[8 * row + column] = symbol == 'B' ? (sbyte)1 : symbol == 'W' ? (sbyte)(-1) : (sbyte)0;
                }
            }

            return cells;
        }

        private static void AssertCells(GameSnapshot snapshot, sbyte[] expected)
        {
            for (int index = 0; index < expected.Length; index++)
            {
                Assert.AreEqual(expected[index], snapshot[index], "Cell " + index);
            }
        }
    }
}
