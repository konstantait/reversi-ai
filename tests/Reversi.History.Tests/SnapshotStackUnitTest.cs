using System;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reversi.History.Tests
{
    [TestClass]
    public class SnapshotStackUnitTest
    {
        private const string Header = "SNAPSHOTSTACK v1\n";

        private const string SnapshotAText =
            "SNAPSHOT B 1\n" +
            "........\n" +
            "........\n" +
            "........\n" +
            "...WB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........\n";

        private const string SnapshotBText =
            "SNAPSHOT W 2\n" +
            "........\n" +
            "........\n" +
            "...B....\n" +
            "...BB...\n" +
            "...BW...\n" +
            "........\n" +
            "........\n" +
            "........\n";

        private const string StackAbText = Header + "COUNT 2\n" + SnapshotAText + SnapshotBText;

        // H07: The default constructor creates an empty stack: Count = 0, operator true is false, operator false is true.
        [TestMethod]
        public void Constructor_Default_CreatesEmptyStack()
        {
            // Arrange

            // Act
            var stack = new SnapshotStack();

            // Assert
            Assert.AreEqual(0, stack.Count);
            Assert.IsFalse(stack ? true : false);
            Assert.IsTrue(InvokeOperatorFalse(stack));
        }

        // H07: The constructor from an empty array creates an empty stack: Count = 0, operator true is false, operator false is true.
        [TestMethod]
        public void Constructor_EmptyArray_CreatesEmptyStack()
        {
            // Arrange
            var snapshots = new GameSnapshot[0];

            // Act
            var stack = new SnapshotStack(snapshots);

            // Assert
            Assert.AreEqual(0, stack.Count);
            Assert.IsFalse(stack ? true : false);
            Assert.IsTrue(InvokeOperatorFalse(stack));
        }

        // H08: stack[A,B,C]: Count = 3 and Peek returns C without removing it.
        [TestMethod]
        public void Peek_ThreeElements_ReturnsTopWithoutRemoval()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var stack = new SnapshotStack(new[] { a, b, c });

            // Act
            GameSnapshot top = stack.Peek;

            // Assert
            Assert.AreEqual(3, stack.Count);
            Assert.AreSame(c, top);
            AssertStack(stack, a, b, c);
        }

        // H08: stack[A,B,C]: Count = 3 and the indexer at depth 0 returns C without changing the stack.
        [TestMethod]
        public void Indexer_DepthZero_ReturnsTop()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var stack = new SnapshotStack(new[] { a, b, c });

            // Act
            GameSnapshot snapshot = stack[0];

            // Assert
            Assert.AreEqual(3, stack.Count);
            Assert.AreSame(c, snapshot);
            AssertStack(stack, a, b, c);
        }

        // H08: stack[A,B,C]: Count = 3 and the indexer at depth 2 returns A without changing the stack.
        [TestMethod]
        public void Indexer_DepthTwo_ReturnsBottom()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var stack = new SnapshotStack(new[] { a, b, c });

            // Act
            GameSnapshot snapshot = stack[2];

            // Assert
            Assert.AreEqual(3, stack.Count);
            Assert.AreSame(a, snapshot);
            AssertStack(stack, a, b, c);
        }

        // H09: A copy of stack[A,B] keeps both elements in the same order after the top is moved out of the source.
        [TestMethod]
        public void CopyConstructor_TransferFromSource_CopyKeepsElements()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var source = new SnapshotStack(new[] { a, b });
            var copy = new SnapshotStack(source);
            var target = new SnapshotStack();

            // Act
            GameSnapshot moved = source > target;

            // Assert
            Assert.AreSame(b, moved);
            AssertStack(source, a);
            AssertStack(copy, a, b);
        }

        // H10: Constructing a stack from a null array throws ArgumentNullException.
        [TestMethod]
        public void Constructor_NullArray_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot[] snapshots = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new SnapshotStack(snapshots));
        }

        // H10: Copying a null source stack throws ArgumentNullException.
        [TestMethod]
        public void CopyConstructor_NullSource_ThrowsArgumentNullException()
        {
            // Arrange
            SnapshotStack source = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new SnapshotStack(source));
        }

        // H10: Constructing a stack from the array [A, null] throws ArgumentException.
        [TestMethod]
        public void Constructor_ArrayWithNullElement_ThrowsArgumentException()
        {
            // Arrange
            var snapshots = new GameSnapshot[] { CreateSnapshotA(), null };

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => new SnapshotStack(snapshots));
        }

        // H11: a = [A], b = [B,C]; a < b returns C, a = [A,C], b = [B].
        [TestMethod]
        public void OperatorLess_TopOfRightMovedToLeft_ReturnsMovedSnapshot()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            GameSnapshot snapshotC = CreateSnapshotC();
            var a = new SnapshotStack(new[] { snapshotA });
            var b = new SnapshotStack(new[] { snapshotB, snapshotC });

            // Act
            GameSnapshot moved = a < b;

            // Assert
            Assert.AreSame(snapshotC, moved);
            AssertStack(a, snapshotA, snapshotC);
            AssertStack(b, snapshotB);
        }

        // H12: a = [A,B], b = [C]; a > b returns B, a = [A], b = [C,B].
        [TestMethod]
        public void OperatorGreater_TopOfLeftMovedToRight_ReturnsMovedSnapshot()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            GameSnapshot snapshotC = CreateSnapshotC();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            var b = new SnapshotStack(new[] { snapshotC });

            // Act
            GameSnapshot moved = a > b;

            // Assert
            Assert.AreSame(snapshotB, moved);
            AssertStack(a, snapshotA);
            AssertStack(b, snapshotC, snapshotB);
        }

        // H13: An empty history; history < A through the implicit conversion returns A, Count = 1, Peek = A.
        [TestMethod]
        public void OperatorLess_EmptyHistoryAndImplicitSnapshot_PushesSnapshot()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            var history = new SnapshotStack();

            // Act
            GameSnapshot moved = history < a;

            // Assert
            Assert.AreSame(a, moved);
            Assert.AreEqual(1, history.Count);
            Assert.AreSame(a, history.Peek);
        }

        // H14: null < b throws ArgumentNullException; b = [A,B] is unchanged.
        [TestMethod]
        public void OperatorLess_NullLeft_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            SnapshotStack a = null;
            var b = new SnapshotStack(new[] { snapshotA, snapshotB });

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => a < b);
            AssertStack(b, snapshotA, snapshotB);
        }

        // H14: a < null throws ArgumentNullException; a = [A,B] is unchanged.
        [TestMethod]
        public void OperatorLess_NullRight_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            SnapshotStack b = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => a < b);
            AssertStack(a, snapshotA, snapshotB);
        }

        // H14: a < a (one stack on both sides) throws ArgumentException; a = [A,B] is unchanged.
        [TestMethod]
        public void OperatorLess_SameStack_ThrowsArgumentException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            SnapshotStack b = a;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => a < b);
            AssertStack(a, snapshotA, snapshotB);
        }

        // H14: a < b with an empty source b throws InvalidOperationException; a = [A,B] and b = [] are unchanged.
        [TestMethod]
        public void OperatorLess_EmptySource_ThrowsInvalidOperationException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            var b = new SnapshotStack();

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => a < b);
            AssertStack(a, snapshotA, snapshotB);
            AssertStack(b);
        }

        // H14: null > b throws ArgumentNullException; b = [A,B] is unchanged.
        [TestMethod]
        public void OperatorGreater_NullLeft_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            SnapshotStack a = null;
            var b = new SnapshotStack(new[] { snapshotA, snapshotB });

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => a > b);
            AssertStack(b, snapshotA, snapshotB);
        }

        // H14: a > null throws ArgumentNullException; a = [A,B] is unchanged.
        [TestMethod]
        public void OperatorGreater_NullRight_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            SnapshotStack b = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => a > b);
            AssertStack(a, snapshotA, snapshotB);
        }

        // H14: a > a (one stack on both sides) throws ArgumentException; a = [A,B] is unchanged.
        [TestMethod]
        public void OperatorGreater_SameStack_ThrowsArgumentException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack(new[] { snapshotA, snapshotB });
            SnapshotStack b = a;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => a > b);
            AssertStack(a, snapshotA, snapshotB);
        }

        // H14: a > b with an empty source a throws InvalidOperationException; a = [] and b = [A,B] are unchanged.
        [TestMethod]
        public void OperatorGreater_EmptySource_ThrowsInvalidOperationException()
        {
            // Arrange
            GameSnapshot snapshotA = CreateSnapshotA();
            GameSnapshot snapshotB = CreateSnapshotB();
            var a = new SnapshotStack();
            var b = new SnapshotStack(new[] { snapshotA, snapshotB });

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => a > b);
            AssertStack(a);
            AssertStack(b, snapshotA, snapshotB);
        }

        // H15: The stack indexer at depth -1 throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Indexer_DepthMinusOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA(), CreateSnapshotB() });

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => stack[-1]);
        }

        // H15: The stack indexer at depth = Count throws ArgumentOutOfRangeException.
        [TestMethod]
        public void Indexer_DepthEqualsCount_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA(), CreateSnapshotB() });

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => stack[2]);
        }

        // H15: Peek of an empty stack throws InvalidOperationException.
        [TestMethod]
        public void Peek_EmptyStack_ThrowsInvalidOperationException()
        {
            // Arrange
            var stack = new SnapshotStack();

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => stack.Peek);
        }

        // H16: Operator true of a non-empty stack returns true.
        [TestMethod]
        public void OperatorTrue_NonEmptyStack_ReturnsTrue()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA() });

            // Act
            bool result = stack ? true : false;

            // Assert
            Assert.IsTrue(result);
        }

        // H16: Operator false of a non-empty stack returns false.
        [TestMethod]
        public void OperatorFalse_NonEmptyStack_ReturnsFalse()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA() });

            // Act
            bool result = InvokeOperatorFalse(stack);

            // Assert
            Assert.IsFalse(result);
        }

        // H16: Operator true of a null stack returns false.
        [TestMethod]
        public void OperatorTrue_NullStack_ReturnsFalse()
        {
            // Arrange
            SnapshotStack stack = null;

            // Act
            bool result = stack ? true : false;

            // Assert
            Assert.IsFalse(result);
        }

        // H16: Operator false of a null stack returns true.
        [TestMethod]
        public void OperatorFalse_NullStack_ReturnsTrue()
        {
            // Arrange
            SnapshotStack stack = null;

            // Act
            bool result = InvokeOperatorFalse(stack);

            // Assert
            Assert.IsTrue(result);
        }

        // H17: Two stack[A,B] with equal snapshots: == returns true and moves no elements.
        [TestMethod]
        public void OperatorEquality_EqualStacks_ReturnsTrue()
        {
            // Arrange
            GameSnapshot a1 = CreateSnapshotA();
            GameSnapshot b1 = CreateSnapshotB();
            GameSnapshot a2 = CreateSnapshotA();
            GameSnapshot b2 = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a1, b1 });
            var second = new SnapshotStack(new[] { a2, b2 });

            // Act
            bool result = first == second;

            // Assert
            Assert.IsTrue(result);
            AssertStack(first, a1, b1);
            AssertStack(second, a2, b2);
        }

        // H17: Two stack[A,B] with equal snapshots: != returns false and moves no elements.
        [TestMethod]
        public void OperatorInequality_EqualStacks_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a1 = CreateSnapshotA();
            GameSnapshot b1 = CreateSnapshotB();
            GameSnapshot a2 = CreateSnapshotA();
            GameSnapshot b2 = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a1, b1 });
            var second = new SnapshotStack(new[] { a2, b2 });

            // Act
            bool result = first != second;

            // Assert
            Assert.IsFalse(result);
            AssertStack(first, a1, b1);
            AssertStack(second, a2, b2);
        }

        // H17: Two stack[A,B] with equal snapshots: Equals returns true and moves no elements.
        [TestMethod]
        public void Equals_EqualStacks_ReturnsTrue()
        {
            // Arrange
            GameSnapshot a1 = CreateSnapshotA();
            GameSnapshot b1 = CreateSnapshotB();
            GameSnapshot a2 = CreateSnapshotA();
            GameSnapshot b2 = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a1, b1 });
            var second = new SnapshotStack(new[] { a2, b2 });

            // Act
            bool result = first.Equals(second);

            // Assert
            Assert.IsTrue(result);
            AssertStack(first, a1, b1);
            AssertStack(second, a2, b2);
        }

        // H17: Two stack[A,B] with equal snapshots have equal hash codes; no elements are moved.
        [TestMethod]
        public void GetHashCode_EqualStacks_ReturnsEqualValues()
        {
            // Arrange
            GameSnapshot a1 = CreateSnapshotA();
            GameSnapshot b1 = CreateSnapshotB();
            GameSnapshot a2 = CreateSnapshotA();
            GameSnapshot b2 = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a1, b1 });
            var second = new SnapshotStack(new[] { a2, b2 });

            // Act
            int firstHash = first.GetHashCode();
            int secondHash = second.GetHashCode();

            // Assert
            Assert.AreEqual(firstHash, secondHash);
            AssertStack(first, a1, b1);
            AssertStack(second, a2, b2);
        }

        // H18: stack[A,B] == stack[B,A] returns false; both stacks are unchanged.
        [TestMethod]
        public void OperatorEquality_ReversedOrder_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { b, a });

            // Act
            bool result = first == second;

            // Assert
            Assert.IsFalse(result);
            AssertStack(first, a, b);
            AssertStack(second, b, a);
        }

        // H18: stack[A,B] != stack[B,A] returns true; both stacks are unchanged.
        [TestMethod]
        public void OperatorInequality_ReversedOrder_ReturnsTrue()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { b, a });

            // Act
            bool result = first != second;

            // Assert
            Assert.IsTrue(result);
            AssertStack(first, a, b);
            AssertStack(second, b, a);
        }

        // H18: stack[A,B].Equals(stack[B,A]) returns false; both stacks are unchanged.
        [TestMethod]
        public void Equals_ReversedOrder_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { b, a });

            // Act
            bool result = first.Equals(second);

            // Assert
            Assert.IsFalse(result);
            AssertStack(first, a, b);
            AssertStack(second, b, a);
        }

        // H18: stack[A,B] == stack[A] returns false in both orders; both stacks are unchanged.
        [TestMethod]
        public void OperatorEquality_DifferentCount_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { a });

            // Act
            bool firstEqualsSecond = first == second;
            bool secondEqualsFirst = second == first;

            // Assert
            Assert.IsFalse(firstEqualsSecond);
            Assert.IsFalse(secondEqualsFirst);
            AssertStack(first, a, b);
            AssertStack(second, a);
        }

        // H18: stack[A,B] != stack[A] returns true in both orders; both stacks are unchanged.
        [TestMethod]
        public void OperatorInequality_DifferentCount_ReturnsTrue()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { a });

            // Act
            bool firstDiffersFromSecond = first != second;
            bool secondDiffersFromFirst = second != first;

            // Assert
            Assert.IsTrue(firstDiffersFromSecond);
            Assert.IsTrue(secondDiffersFromFirst);
            AssertStack(first, a, b);
            AssertStack(second, a);
        }

        // H18: stack[A,B].Equals(stack[A]) returns false in both orders; both stacks are unchanged.
        [TestMethod]
        public void Equals_DifferentCount_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { a });

            // Act
            bool firstEqualsSecond = first.Equals(second);
            bool secondEqualsFirst = second.Equals(first);

            // Assert
            Assert.IsFalse(firstEqualsSecond);
            Assert.IsFalse(secondEqualsFirst);
            AssertStack(first, a, b);
            AssertStack(second, a);
        }

        // H19: Two null stacks: == returns true.
        [TestMethod]
        public void OperatorEquality_BothNull_ReturnsTrue()
        {
            // Arrange
            SnapshotStack first = null;
            SnapshotStack second = null;

            // Act
            bool result = first == second;

            // Assert
            Assert.IsTrue(result);
        }

        // H19: Two null stacks: != returns false.
        [TestMethod]
        public void OperatorInequality_BothNull_ReturnsFalse()
        {
            // Arrange
            SnapshotStack first = null;
            SnapshotStack second = null;

            // Act
            bool result = first != second;

            // Assert
            Assert.IsFalse(result);
        }

        // H19: null == an empty stack returns false.
        [TestMethod]
        public void OperatorEquality_NullLeft_ReturnsFalse()
        {
            // Arrange
            SnapshotStack first = null;
            var second = new SnapshotStack();

            // Act
            bool result = first == second;

            // Assert
            Assert.IsFalse(result);
        }

        // H19: An empty stack == null returns false.
        [TestMethod]
        public void OperatorEquality_NullRight_ReturnsFalse()
        {
            // Arrange
            var first = new SnapshotStack();
            SnapshotStack second = null;

            // Act
            bool result = first == second;

            // Assert
            Assert.IsFalse(result);
        }

        // H19: null != an empty stack returns true.
        [TestMethod]
        public void OperatorInequality_NullLeft_ReturnsTrue()
        {
            // Arrange
            SnapshotStack first = null;
            var second = new SnapshotStack();

            // Act
            bool result = first != second;

            // Assert
            Assert.IsTrue(result);
        }

        // H19: An empty stack != null returns true.
        [TestMethod]
        public void OperatorInequality_NullRight_ReturnsTrue()
        {
            // Arrange
            var first = new SnapshotStack();
            SnapshotStack second = null;

            // Act
            bool result = first != second;

            // Assert
            Assert.IsTrue(result);
        }

        // H19: stack[A,B].Equals(null) returns false.
        [TestMethod]
        public void Equals_NullArgument_ReturnsFalse()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA(), CreateSnapshotB() });

            // Act
            bool result = stack.Equals(null);

            // Assert
            Assert.IsFalse(result);
        }

        // H19: stack[A].Equals(A as an object of another type) returns false.
        [TestMethod]
        public void Equals_SnapshotArgument_ReturnsFalse()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            var stack = new SnapshotStack(new[] { a });
            object other = a;

            // Act
            bool result = stack.Equals(other);

            // Assert
            Assert.IsFalse(result);
        }

        // H20: A copy of stack[A,B] before changes: == and Equals return true and the hash codes are equal.
        [TestMethod]
        public void CopyConstructor_BeforeChanges_EqualsSource()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            var source = new SnapshotStack(new[] { a, b });

            // Act
            var copy = new SnapshotStack(source);

            // Assert
            Assert.AreNotSame(source, copy);
            Assert.IsTrue(copy == source);
            Assert.IsTrue(copy.Equals(source));
            Assert.AreEqual(source.GetHashCode(), copy.GetHashCode());
            AssertStack(copy, a, b);
        }

        // H20: Changing a copy of stack[A,B] (move B out, move C in) leaves the source stack[A,B] unchanged.
        [TestMethod]
        public void CopyConstructor_CopyChanged_SourceUnchanged()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var source = new SnapshotStack(new[] { a, b });
            var copy = new SnapshotStack(source);
            var other = new SnapshotStack(new[] { c });

            // Act
            GameSnapshot removed = copy > new SnapshotStack();
            GameSnapshot added = copy < other;

            // Assert
            Assert.AreSame(b, removed);
            Assert.AreSame(c, added);
            AssertStack(copy, a, c);
            AssertStack(source, a, b);
        }

        // H21: The implicit conversion of A returns a stack of one element A.
        [TestMethod]
        public void ImplicitConversion_Snapshot_CreatesSingleElementStack()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();

            // Act
            SnapshotStack stack = a;

            // Assert
            AssertStack(stack, a);
        }

        // H21: The implicit conversion of a null snapshot throws ArgumentNullException.
        [TestMethod]
        public void ImplicitConversion_Null_ThrowsArgumentNullException()
        {
            // Arrange
            GameSnapshot snapshot = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() =>
            {
                SnapshotStack stack = snapshot;
                return stack;
            });
        }

        // H22: The explicit conversion of stack[A,B,C] returns the array [A,B,C]; the stack is unchanged.
        [TestMethod]
        public void ExplicitConversion_ThreeElements_ReturnsBottomToTopArray()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var stack = new SnapshotStack(new[] { a, b, c });

            // Act
            var array = (GameSnapshot[])stack;

            // Assert
            Assert.AreEqual(3, array.Length);
            Assert.AreSame(a, array[0]);
            Assert.AreSame(b, array[1]);
            Assert.AreSame(c, array[2]);
            AssertStack(stack, a, b, c);
        }

        // H22: The explicit conversion of an empty stack returns an empty array; the stack is unchanged.
        [TestMethod]
        public void ExplicitConversion_EmptyStack_ReturnsEmptyArray()
        {
            // Arrange
            var stack = new SnapshotStack();

            // Act
            var array = (GameSnapshot[])stack;

            // Assert
            Assert.IsNotNull(array);
            Assert.AreEqual(0, array.Length);
            AssertStack(stack);
        }

        // H23: Changing the array returned by the explicit conversion of stack[A,B,C] leaves the stack unchanged.
        [TestMethod]
        public void ExplicitConversion_ResultArrayModified_StackUnchanged()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var stack = new SnapshotStack(new[] { a, b, c });
            var array = (GameSnapshot[])stack;

            // Act
            array[0] = c;
            array[1] = null;
            array[2] = a;

            // Assert
            AssertStack(stack, a, b, c);
        }

        // H24: The explicit conversion of a null stack to an array throws ArgumentNullException.
        [TestMethod]
        public void ExplicitConversion_NullStack_ThrowsArgumentNullException()
        {
            // Arrange
            SnapshotStack stack = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => (GameSnapshot[])stack);
        }

        // H24: Read(null) throws ArgumentNullException.
        [TestMethod]
        public void Read_NullReader_ThrowsArgumentNullException()
        {
            // Arrange
            TextReader reader = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => SnapshotStack.Read(reader));
        }

        // H24: Write(null) throws ArgumentNullException.
        [TestMethod]
        public void Write_NullWriter_ThrowsArgumentNullException()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA() });
            TextWriter writer = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => stack.Write(writer));
        }

        // H25: Write then Read of stack[A,B,C] returns an equal stack with equal hash codes and the same order.
        [TestMethod]
        public void WriteRead_ThreeElements_RoundTripsStack()
        {
            // Arrange
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();
            var source = new SnapshotStack(new[] { a, b, c });
            var writer = new StringWriter();

            // Act
            source.Write(writer);
            SnapshotStack result = SnapshotStack.Read(new StringReader(writer.ToString()));

            // Assert
            Assert.IsTrue(result == source);
            Assert.IsTrue(result.Equals(source));
            Assert.AreEqual(source.GetHashCode(), result.GetHashCode());
            AssertStackValues(result, a, b, c);
            AssertStack(source, a, b, c);
        }

        // H25: Write then Read of an empty stack returns an equal empty stack with an equal hash code.
        [TestMethod]
        public void WriteRead_EmptyStack_RoundTripsStack()
        {
            // Arrange
            var source = new SnapshotStack();
            var writer = new StringWriter();

            // Act
            source.Write(writer);
            SnapshotStack result = SnapshotStack.Read(new StringReader(writer.ToString()));

            // Assert
            Assert.IsTrue(result == source);
            Assert.IsTrue(result.Equals(source));
            Assert.AreEqual(source.GetHashCode(), result.GetHashCode());
            AssertStackValues(result);
        }

        // H25: Read accepts CRLF line endings and returns stack[A,B].
        [TestMethod]
        public void Read_CrLfLineEndings_ReturnsStack()
        {
            // Arrange
            string text = StackAbText.Replace("\n", "\r\n");

            // Act
            SnapshotStack result = SnapshotStack.Read(new StringReader(text));

            // Assert
            AssertStackValues(result, CreateSnapshotA(), CreateSnapshotB());
        }

        // H25: Read accepts a last line without a line ending and returns stack[A,B].
        [TestMethod]
        public void Read_NoFinalLineEnding_ReturnsStack()
        {
            // Arrange
            string text = StackAbText.TrimEnd('\n');

            // Act
            SnapshotStack result = SnapshotStack.Read(new StringReader(text));

            // Assert
            AssertStackValues(result, CreateSnapshotA(), CreateSnapshotB());
        }

        // H25: Read accepts empty lines after the last snapshot and returns stack[A,B].
        [TestMethod]
        public void Read_TrailingEmptyLines_ReturnsStack()
        {
            // Arrange
            string text = StackAbText + "\n\n";

            // Act
            SnapshotStack result = SnapshotStack.Read(new StringReader(text));

            // Assert
            AssertStackValues(result, CreateSnapshotA(), CreateSnapshotB());
        }

        // H25: Write of stack[A,B] produces the exact text with LF line endings, including the last line.
        [TestMethod]
        public void Write_TwoElements_WritesExactLfText()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA(), CreateSnapshotB() });
            var writer = new StringWriter();

            // Act
            stack.Write(writer);

            // Assert
            Assert.AreEqual(
                "SNAPSHOTSTACK v1\n" +
                "COUNT 2\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "SNAPSHOT W 2\n" +
                "........\n" +
                "........\n" +
                "...B....\n" +
                "...BB...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n",
                writer.ToString());
        }

        // H26: Read with a wrong header throws FormatException.
        [TestMethod]
        public void Read_WrongHeader_ThrowsFormatException()
        {
            // Arrange
            string text = "SNAPSHOTSTACK v2\n" + "COUNT 1\n" + SnapshotAText;

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a COUNT that is not a number throws FormatException.
        [TestMethod]
        public void Read_CountNotNumber_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT one\n" + SnapshotAText;

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a negative COUNT throws FormatException.
        [TestMethod]
        public void Read_NegativeCount_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT -1\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with COUNT 2 and only one snapshot throws FormatException.
        [TestMethod]
        public void Read_MissingSnapshot_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 2\n" + SnapshotAText;

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a snapshot of seven board lines throws FormatException.
        [TestMethod]
        public void Read_MissingBoardLine_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a board line of seven characters throws FormatException.
        [TestMethod]
        public void Read_BoardLineSevenCharacters_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB..\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a board line of nine characters throws FormatException.
        [TestMethod]
        public void Read_BoardLineNineCharacters_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB....\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with an unknown cell symbol throws FormatException.
        [TestMethod]
        public void Read_UnknownCell_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WX...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with an unknown side to move throws FormatException.
        [TestMethod]
        public void Read_UnknownSide_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT X 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with MoveNumber = 0 throws FormatException.
        [TestMethod]
        public void Read_MoveNumberZero_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 0\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB...\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with an empty line between two board lines throws FormatException.
        [TestMethod]
        public void Read_EmptyLineBetweenRequiredLines_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" +
                "SNAPSHOT B 1\n" +
                "........\n" +
                "........\n" +
                "........\n" +
                "...WB...\n" +
                "\n" +
                "...BW...\n" +
                "........\n" +
                "........\n" +
                "........\n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with a tail line of spaces after the last snapshot throws FormatException.
        [TestMethod]
        public void Read_TrailingSpaces_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" + SnapshotAText + "  \n";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H26: Read with other data (an extra snapshot) after the declared COUNT throws FormatException.
        [TestMethod]
        public void Read_TrailingData_ThrowsFormatException()
        {
            // Arrange
            string text = Header + "COUNT 1\n" + SnapshotAText + SnapshotBText;

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => SnapshotStack.Read(new StringReader(text)));
        }

        // H27: ToString of an empty stack returns "SnapshotStack(Count=0)" without an exception.
        [TestMethod]
        public void ToString_EmptyStack_ReturnsCount()
        {
            // Arrange
            var stack = new SnapshotStack();

            // Act
            string text = stack.ToString();

            // Assert
            Assert.AreEqual("SnapshotStack(Count=0)", text);
        }

        // H27: ToString of stack[A,B,C] returns the count and the diagnostic text of the top C.
        [TestMethod]
        public void ToString_NonEmptyStack_ReturnsCountAndTop()
        {
            // Arrange
            var stack = new SnapshotStack(new[] { CreateSnapshotA(), CreateSnapshotB(), CreateSnapshotC() });

            // Act
            string text = stack.ToString();

            // Assert
            Assert.AreEqual("SnapshotStack(Count=3, Top=SNAPSHOT B 3 (black 3, white 3))", text);
        }

        // Snapshot A: the initial position, black to move, position 1.
        private static GameSnapshot CreateSnapshotA()
        {
            return CreateSnapshot(1, 1,
                "........",
                "........",
                "........",
                "...WB...",
                "...BW...",
                "........",
                "........",
                "........");
        }

        // Snapshot B: after black plays row 2, column 3; white to move, position 2.
        private static GameSnapshot CreateSnapshotB()
        {
            return CreateSnapshot(-1, 2,
                "........",
                "........",
                "...B....",
                "...BB...",
                "...BW...",
                "........",
                "........",
                "........");
        }

        // Snapshot C: after white plays row 2, column 2; black to move, position 3.
        private static GameSnapshot CreateSnapshotC()
        {
            return CreateSnapshot(1, 3,
                "........",
                "........",
                "..WB....",
                "...WB...",
                "...BW...",
                "........",
                "........",
                "........");
        }

        private static GameSnapshot CreateSnapshot(sbyte sideToMove, int moveNumber, params string[] rows)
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

            return new GameSnapshot(cells, sideToMove, moveNumber);
        }

        // Checks Count, Peek, every depth of the indexer and the explicit array by reference.
        private static void AssertStack(SnapshotStack stack, params GameSnapshot[] bottomToTop)
        {
            int count = bottomToTop.Length;
            Assert.AreEqual(count, stack.Count, "Count");
            if (count > 0)
            {
                Assert.AreSame(bottomToTop[count - 1], stack.Peek, "Peek");
            }

            for (int depth = 0; depth < count; depth++)
            {
                Assert.AreSame(bottomToTop[count - 1 - depth], stack[depth], "Depth " + depth);
            }

            var array = (GameSnapshot[])stack;
            Assert.AreEqual(count, array.Length, "Array length");
            for (int index = 0; index < count; index++)
            {
                Assert.AreSame(bottomToTop[index], array[index], "Array index " + index);
            }
        }

        // Checks Count and every depth of the indexer by snapshot equality.
        private static void AssertStackValues(SnapshotStack stack, params GameSnapshot[] bottomToTop)
        {
            int count = bottomToTop.Length;
            Assert.AreEqual(count, stack.Count, "Count");
            for (int depth = 0; depth < count; depth++)
            {
                Assert.AreEqual(bottomToTop[count - 1 - depth], stack[depth], "Depth " + depth);
            }
        }

        // Operator false is reachable only through && or || with user-defined & and |, so it is invoked by reflection.
        private static bool InvokeOperatorFalse(SnapshotStack stack)
        {
            MethodInfo method = typeof(SnapshotStack).GetMethod("op_False");
            try
            {
                return (bool)method.Invoke(null, new object[] { stack });
            }
            catch (TargetInvocationException e)
            {
                ExceptionDispatchInfo.Capture(e.InnerException).Throw();
                throw;
            }
        }
    }
}
