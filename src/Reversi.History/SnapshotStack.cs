using System;
using System.IO;

namespace Reversi.History
{
    /// <summary>
    /// Stack of game snapshots on a singly linked list.
    /// </summary>
    public sealed class SnapshotStack
    {
        /// <summary>
        /// Creates an empty stack.
        /// </summary>
        public SnapshotStack()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a stack from an array: element 0 is the bottom, the last element is the top.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="snapshots"/> is null.</exception>
        /// <exception cref="ArgumentException">An element is null.</exception>
        public SnapshotStack(GameSnapshot[] snapshots)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a copy with an independent node structure; snapshots are shared.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
        public SnapshotStack(SnapshotStack source)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the number of snapshots.
        /// </summary>
        public int Count
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Gets the top snapshot without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">The stack is empty.</exception>
        public GameSnapshot Peek
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Gets the snapshot at the given depth; depth 0 is the top.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The depth is negative or not less than Count.</exception>
        public GameSnapshot this[int depth]
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Moves the top of <paramref name="b"/> onto <paramref name="a"/> and returns the moved snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException">An operand is null.</exception>
        /// <exception cref="ArgumentException">Both operands are the same stack.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="b"/> is empty.</exception>
        public static GameSnapshot operator <(SnapshotStack a, SnapshotStack b)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Moves the top of <paramref name="a"/> onto <paramref name="b"/> and returns the moved snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException">An operand is null.</exception>
        /// <exception cref="ArgumentException">Both operands are the same stack.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="a"/> is empty.</exception>
        public static GameSnapshot operator >(SnapshotStack a, SnapshotStack b)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns true for a non-empty stack; false for an empty stack or null.
        /// </summary>
        public static bool operator true(SnapshotStack stack)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns true for an empty stack or null; false for a non-empty stack.
        /// </summary>
        public static bool operator false(SnapshotStack stack)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns true when both stacks are null or have equal snapshots in the same order.
        /// </summary>
        public static bool operator ==(SnapshotStack a, SnapshotStack b)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the negation of the equality operator.
        /// </summary>
        public static bool operator !=(SnapshotStack a, SnapshotStack b)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a stack that holds one snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="snapshot"/> is null.</exception>
        public static implicit operator SnapshotStack(GameSnapshot snapshot)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a new array of the snapshots from the bottom to the top.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="stack"/> is null.</exception>
        public static explicit operator GameSnapshot[](SnapshotStack stack)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Reads a stack in the SNAPSHOTSTACK v1 text format.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> is null.</exception>
        /// <exception cref="FormatException">The text does not match the format.</exception>
        public static SnapshotStack Read(TextReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Writes the stack in the SNAPSHOTSTACK v1 text format with LF line endings.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="writer"/> is null.</exception>
        public void Write(TextWriter writer)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns true when the object is a stack equal to this one by the equality operator.
        /// </summary>
        public override bool Equals(object obj)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a hash code consistent with <see cref="Equals(object)"/>.
        /// </summary>
        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a diagnostic description: the count and the top snapshot.
        /// </summary>
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}
