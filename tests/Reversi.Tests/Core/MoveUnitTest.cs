using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Core;

namespace Reversi.Tests.Core
{
    [TestClass]
    public class MoveUnitTest
    {
        // C14: The constructor keeps the row and the column; Cell = 8 * Row + Column.
        [TestMethod]
        public void Constructor_RowTwoColumnThree_SetsRowColumnAndCell()
        {
            // Arrange

            // Act
            var move = new Move(2, 3);

            // Assert
            Assert.AreEqual(2, move.Row);
            Assert.AreEqual(3, move.Column);
            Assert.AreEqual(19, move.Cell);
        }

        // C14: The constructor accepts the upper bound 7 for the row and the column.
        [TestMethod]
        public void Constructor_RowSevenColumnSeven_SetsCell63()
        {
            // Arrange

            // Act
            var move = new Move(7, 7);

            // Assert
            Assert.AreEqual(7, move.Row);
            Assert.AreEqual(7, move.Column);
            Assert.AreEqual(63, move.Cell);
        }

        // C14: A negative row is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_RowMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Move(-1, 0));
        }

        // C14: Row 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_RowEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Move(8, 0));
        }

        // C14: A negative column is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_ColumnMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Move(0, -1));
        }

        // C14: Column 8 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Constructor_ColumnEight_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Move(0, 8));
        }

        // C14: FromCell(0) gives row 0 and column 0.
        [TestMethod]
        public void FromCell_Zero_ReturnsRowZeroColumnZero()
        {
            // Arrange

            // Act
            Move move = Move.FromCell(0);

            // Assert
            Assert.AreEqual(0, move.Row);
            Assert.AreEqual(0, move.Column);
            Assert.AreEqual(0, move.Cell);
        }

        // C14: FromCell(63) gives row 7 and column 7.
        [TestMethod]
        public void FromCell_SixtyThree_ReturnsRowSevenColumnSeven()
        {
            // Arrange

            // Act
            Move move = Move.FromCell(63);

            // Assert
            Assert.AreEqual(7, move.Row);
            Assert.AreEqual(7, move.Column);
            Assert.AreEqual(63, move.Cell);
        }

        // C14: FromCell(19) gives row 2 and column 3.
        [TestMethod]
        public void FromCell_Nineteen_ReturnsRowTwoColumnThree()
        {
            // Arrange

            // Act
            Move move = Move.FromCell(19);

            // Assert
            Assert.AreEqual(2, move.Row);
            Assert.AreEqual(3, move.Column);
        }

        // C14: FromCell(-1) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void FromCell_MinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Move.FromCell(-1));
        }

        // C14: FromCell(64) is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void FromCell_SixtyFour_ThrowsArgumentOutOfRangeException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Move.FromCell(64));
        }

        // C14: Parse("a1") gives row 0 and column 0.
        [TestMethod]
        public void Parse_A1_ReturnsRowZeroColumnZero()
        {
            // Arrange

            // Act
            Move move = Move.Parse("a1");

            // Assert
            Assert.AreEqual(new Move(0, 0), move);
        }

        // C14: Parse("h8") gives row 7 and column 7.
        [TestMethod]
        public void Parse_H8_ReturnsRowSevenColumnSeven()
        {
            // Arrange

            // Act
            Move move = Move.Parse("h8");

            // Assert
            Assert.AreEqual(new Move(7, 7), move);
        }

        // C14: Parse("d3") gives row 2 and column 3.
        [TestMethod]
        public void Parse_D3_ReturnsRowTwoColumnThree()
        {
            // Arrange

            // Act
            Move move = Move.Parse("d3");

            // Assert
            Assert.AreEqual(new Move(2, 3), move);
        }

        // C14: ToString of row 0, column 0 is "a1".
        [TestMethod]
        public void ToString_RowZeroColumnZero_ReturnsA1()
        {
            // Arrange
            var move = new Move(0, 0);

            // Act
            string text = move.ToString();

            // Assert
            Assert.AreEqual("a1", text);
        }

        // C14: ToString of row 7, column 7 is "h8".
        [TestMethod]
        public void ToString_RowSevenColumnSeven_ReturnsH8()
        {
            // Arrange
            var move = new Move(7, 7);

            // Act
            string text = move.ToString();

            // Assert
            Assert.AreEqual("h8", text);
        }

        // C14: ToString of row 2, column 3 is "d3".
        [TestMethod]
        public void ToString_RowTwoColumnThree_ReturnsD3()
        {
            // Arrange
            var move = new Move(2, 3);

            // Act
            string text = move.ToString();

            // Assert
            Assert.AreEqual("d3", text);
        }

        // C14: Parse of ToString returns an equal move.
        [TestMethod]
        public void Parse_ToStringOfMove_ReturnsEqualMove()
        {
            // Arrange
            var move = new Move(5, 6);

            // Act
            Move parsed = Move.Parse(move.ToString());

            // Assert
            Assert.AreEqual(move, parsed);
        }

        // C14: Parse(null) is rejected with ArgumentNullException.
        [TestMethod]
        public void Parse_Null_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => Move.Parse(null));
        }

        // C14: Parse("") is rejected with FormatException.
        [TestMethod]
        public void Parse_EmptyString_ThrowsFormatException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => Move.Parse(""));
        }

        // C14: Parse("i1") is rejected with FormatException: the column letter is outside a-h.
        [TestMethod]
        public void Parse_I1_ThrowsFormatException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => Move.Parse("i1"));
        }

        // C14: Parse("a9") is rejected with FormatException: the row number is outside 1-8.
        [TestMethod]
        public void Parse_A9_ThrowsFormatException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => Move.Parse("a9"));
        }

        // C14: Parse("A1") is rejected with FormatException: only lower-case letters are accepted.
        [TestMethod]
        public void Parse_UpperCaseA1_ThrowsFormatException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => Move.Parse("A1"));
        }

        // C14: Moves with the same row and column are equal and have equal hash codes.
        [TestMethod]
        public void Equals_SameRowAndColumn_ReturnsTrueAndEqualHashCodes()
        {
            // Arrange
            var first = new Move(4, 5);
            var second = new Move(4, 5);

            // Act
            bool equal = first.Equals(second);

            // Assert
            Assert.IsTrue(equal);
            Assert.IsTrue(first.Equals((object)second));
            Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
        }

        // C14: Moves with different cells are not equal.
        [TestMethod]
        public void Equals_DifferentCell_ReturnsFalse()
        {
            // Arrange
            var first = new Move(4, 5);
            var second = new Move(5, 4);

            // Act
            bool equal = first.Equals(second);

            // Assert
            Assert.IsFalse(equal);
            Assert.IsFalse(first.Equals((object)second));
        }

        // C14: A move is not equal to null or to an object of another type.
        [TestMethod]
        public void Equals_NullOrOtherType_ReturnsFalse()
        {
            // Arrange
            var move = new Move(0, 0);

            // Act
            bool equalToNull = move.Equals(null);
            bool equalToText = move.Equals("a1");

            // Assert
            Assert.IsFalse(equalToNull);
            Assert.IsFalse(equalToText);
        }
    }
}
