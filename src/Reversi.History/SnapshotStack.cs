using System;
using System.Globalization;
using System.IO;

namespace Reversi.History
{
    /// <summary>
    /// Stack of game snapshots on a singly linked list.
    /// </summary>
    public sealed class SnapshotStack
    {
        private const string Header = "SNAPSHOTSTACK v1";
        private const string CountTag = "COUNT";
        private const string SnapshotTag = "SNAPSHOT";
        private const int BoardSize = 8;

        private Node top;
        private int count;

        /// <summary>
        /// Creates an empty stack.
        /// </summary>
        public SnapshotStack()
        {
        }

        /// <summary>
        /// Creates a stack from an array: element 0 is the bottom, the last element is the top.
        /// An empty array gives an empty stack.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="snapshots"/> is null.</exception>
        /// <exception cref="ArgumentException">An element is null.</exception>
        public SnapshotStack(GameSnapshot[] snapshots)
        {
            if (snapshots == null)
            {
                throw new ArgumentNullException(nameof(snapshots));
            }

            for (int index = 0; index < snapshots.Length; index++)
            {
                if (snapshots[index] == null)
                {
                    throw new ArgumentException("An element of the array is null.", nameof(snapshots));
                }
            }

            for (int index = 0; index < snapshots.Length; index++)
            {
                AddOnTop(snapshots[index]);
            }
        }

        /// <summary>
        /// Creates a copy with an independent node structure; snapshots are shared.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
        public SnapshotStack(SnapshotStack source)
        {
            if ((object)source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            Node last = null;
            for (Node node = source.top; node != null; node = node.Next)
            {
                var copy = new Node(node.Value, null);
                if (last == null)
                {
                    top = copy;
                }
                else
                {
                    last.Next = copy;
                }

                last = copy;
            }

            count = source.count;
        }

        /// <summary>
        /// Gets the number of snapshots.
        /// </summary>
        public int Count
        {
            get { return count; }
        }

        /// <summary>
        /// Gets the top snapshot without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">The stack is empty.</exception>
        public GameSnapshot Peek
        {
            get
            {
                if (top == null)
                {
                    throw new InvalidOperationException("The stack is empty.");
                }

                return top.Value;
            }
        }

        /// <summary>
        /// Gets the snapshot at the given depth; depth 0 is the top.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The depth is negative or not less than Count.</exception>
        public GameSnapshot this[int depth]
        {
            get
            {
                if (depth < 0 || depth >= count)
                {
                    throw new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must be from 0 to Count - 1.");
                }

                Node node = top;
                for (int step = 0; step < depth; step++)
                {
                    node = node.Next;
                }

                return node.Value;
            }
        }

        /// <summary>
        /// Moves the top of <paramref name="b"/> onto <paramref name="a"/> and returns the moved snapshot.
        /// After an exception neither stack is changed.
        /// </summary>
        /// <exception cref="ArgumentNullException">An operand is null.</exception>
        /// <exception cref="ArgumentException">Both operands are the same stack.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="b"/> is empty.</exception>
        public static GameSnapshot operator <(SnapshotStack a, SnapshotStack b)
        {
            CheckOperands(a, b);
            return Transfer(b, a);
        }

        /// <summary>
        /// Moves the top of <paramref name="a"/> onto <paramref name="b"/> and returns the moved snapshot.
        /// After an exception neither stack is changed.
        /// </summary>
        /// <exception cref="ArgumentNullException">An operand is null.</exception>
        /// <exception cref="ArgumentException">Both operands are the same stack.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="a"/> is empty.</exception>
        public static GameSnapshot operator >(SnapshotStack a, SnapshotStack b)
        {
            CheckOperands(a, b);
            return Transfer(a, b);
        }

        /// <summary>
        /// Returns true for a non-empty stack; false for an empty stack or null.
        /// </summary>
        public static bool operator true(SnapshotStack stack)
        {
            return (object)stack != null && stack.count > 0;
        }

        /// <summary>
        /// Returns true for an empty stack or null; false for a non-empty stack.
        /// </summary>
        public static bool operator false(SnapshotStack stack)
        {
            return (object)stack == null || stack.count == 0;
        }

        /// <summary>
        /// Returns true when both stacks are null or have equal snapshots in the same order.
        /// The stacks are not changed.
        /// </summary>
        public static bool operator ==(SnapshotStack a, SnapshotStack b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            if ((object)a == null || (object)b == null || a.count != b.count)
            {
                return false;
            }

            for (Node first = a.top, second = b.top; first != null; first = first.Next, second = second.Next)
            {
                if (!first.Value.Equals(second.Value))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns the negation of the equality operator.
        /// </summary>
        public static bool operator !=(SnapshotStack a, SnapshotStack b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Creates a stack that holds one snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="snapshot"/> is null.</exception>
        public static implicit operator SnapshotStack(GameSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            var stack = new SnapshotStack();
            stack.AddOnTop(snapshot);
            return stack;
        }

        /// <summary>
        /// Returns a new array of the snapshots from the bottom to the top.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="stack"/> is null.</exception>
        public static explicit operator GameSnapshot[](SnapshotStack stack)
        {
            if ((object)stack == null)
            {
                throw new ArgumentNullException(nameof(stack));
            }

            var result = new GameSnapshot[stack.count];
            int index = stack.count;
            for (Node node = stack.top; node != null; node = node.Next)
            {
                index--;
                result[index] = node.Value;
            }

            return result;
        }

        /// <summary>
        /// Reads a stack in the SNAPSHOTSTACK v1 text format.
        /// Accepts LF and CRLF line endings, a last line without an ending and empty lines after the last snapshot.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> is null.</exception>
        /// <exception cref="FormatException">The text does not match the format.</exception>
        public static SnapshotStack Read(TextReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            if (reader.ReadLine() != Header)
            {
                throw new FormatException("The first line must be \"" + Header + "\".");
            }

            int declared = ParseNumber(ReadTaggedLine(reader, CountTag, 2)[1]);
            var stack = new SnapshotStack();
            for (int index = 0; index < declared; index++)
            {
                stack.AddOnTop(ReadSnapshot(reader));
            }

            for (string line = reader.ReadLine(); line != null; line = reader.ReadLine())
            {
                if (line.Length != 0)
                {
                    throw new FormatException("Only empty lines may follow the last snapshot.");
                }
            }

            return stack;
        }

        /// <summary>
        /// Writes the stack in the SNAPSHOTSTACK v1 text format with LF line endings,
        /// snapshots from the bottom to the top.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="writer"/> is null.</exception>
        public void Write(TextWriter writer)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            writer.Write(Header + "\n");
            writer.Write(CountTag + " " + count.ToString(CultureInfo.InvariantCulture) + "\n");
            GameSnapshot[] snapshots = (GameSnapshot[])this;
            for (int index = 0; index < snapshots.Length; index++)
            {
                GameSnapshot snapshot = snapshots[index];
                writer.Write(
                    SnapshotTag + " " + SymbolOf(snapshot.SideToMove) + " " +
                    snapshot.MoveNumber.ToString(CultureInfo.InvariantCulture) + "\n");
                var line = new char[BoardSize];
                for (int row = 0; row < BoardSize; row++)
                {
                    for (int column = 0; column < BoardSize; column++)
                    {
                        line[column] = SymbolOf(snapshot[BoardSize * row + column]);
                    }

                    writer.Write(new string(line) + "\n");
                }
            }
        }

        /// <summary>
        /// Returns true when the object is a stack equal to this one by the equality operator.
        /// </summary>
        public override bool Equals(object obj)
        {
            return this == (obj as SnapshotStack);
        }

        /// <summary>
        /// Returns a hash code consistent with <see cref="Equals(object)"/>:
        /// it combines the count and the snapshot hash codes from the top to the bottom.
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + count;
                for (Node node = top; node != null; node = node.Next)
                {
                    hash = hash * 31 + node.Value.GetHashCode();
                }

                return hash;
            }
        }

        /// <summary>
        /// Returns a diagnostic description: the count and the top snapshot,
        /// for example "SnapshotStack(Count=0)" or "SnapshotStack(Count=1, Top=SNAPSHOT B 1 (black 2, white 2))".
        /// </summary>
        public override string ToString()
        {
            if (top == null)
            {
                return string.Format(CultureInfo.InvariantCulture, "SnapshotStack(Count={0})", count);
            }

            return string.Format(CultureInfo.InvariantCulture, "SnapshotStack(Count={0}, Top={1})", count, top.Value);
        }

        // Checks the operands of a transfer: null operands first, then the same stack on both sides.
        private static void CheckOperands(SnapshotStack a, SnapshotStack b)
        {
            if ((object)a == null)
            {
                throw new ArgumentNullException(nameof(a));
            }

            if ((object)b == null)
            {
                throw new ArgumentNullException(nameof(b));
            }

            if (ReferenceEquals(a, b))
            {
                throw new ArgumentException("The operands must be different stacks.", nameof(b));
            }
        }

        // Moves the top snapshot of the source onto the target; an empty source changes nothing.
        private static GameSnapshot Transfer(SnapshotStack source, SnapshotStack target)
        {
            if (source.top == null)
            {
                throw new InvalidOperationException("The source stack is empty.");
            }

            GameSnapshot snapshot = source.top.Value;
            source.top = source.top.Next;
            source.count--;
            target.AddOnTop(snapshot);
            return snapshot;
        }

        private void AddOnTop(GameSnapshot snapshot)
        {
            top = new Node(snapshot, top);
            count++;
        }

        // Reads a required line of fields separated by single spaces; the first field must be the tag.
        private static string[] ReadTaggedLine(TextReader reader, string tag, int fieldCount)
        {
            string[] fields = ReadRequiredLine(reader).Split(' ');
            if (fields.Length != fieldCount || fields[0] != tag)
            {
                throw new FormatException("Expected a line \"" + tag + "\" with " + fieldCount.ToString(CultureInfo.InvariantCulture) + " fields.");
            }

            return fields;
        }

        private static string ReadRequiredLine(TextReader reader)
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                throw new FormatException("The text ends before a required line.");
            }

            return line;
        }

        // Reads a SNAPSHOT line and the 8 board lines that follow it.
        private static GameSnapshot ReadSnapshot(TextReader reader)
        {
            string[] fields = ReadTaggedLine(reader, SnapshotTag, 3);
            sbyte sideToMove = ParseSide(fields[1]);
            int moveNumber = ParseNumber(fields[2]);
            if (moveNumber < 1)
            {
                throw new FormatException("The position number must be 1 or greater.");
            }

            var cells = new sbyte[BoardSize * BoardSize];
            for (int row = 0; row < BoardSize; row++)
            {
                string line = ReadRequiredLine(reader);
                if (line.Length != BoardSize)
                {
                    throw new FormatException("A board line must have 8 characters.");
                }

                for (int column = 0; column < BoardSize; column++)
                {
                    cells[BoardSize * row + column] = ParseCell(line[column]);
                }
            }

            return new GameSnapshot(cells, sideToMove, moveNumber);
        }

        // Parses a non-negative decimal integer without sign, spaces or other characters.
        private static int ParseNumber(string text)
        {
            int value;
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException("Expected a non-negative integer: \"" + text + "\".");
            }

            return value;
        }

        private static sbyte ParseSide(string symbol)
        {
            switch (symbol)
            {
                case "B":
                    return 1;
                case "W":
                    return -1;
                default:
                    throw new FormatException("The side to move must be B or W.");
            }
        }

        private static sbyte ParseCell(char symbol)
        {
            switch (symbol)
            {
                case '.':
                    return 0;
                case 'B':
                    return 1;
                case 'W':
                    return -1;
                default:
                    throw new FormatException("A board cell must be '.', 'B' or 'W'.");
            }
        }

        // Returns the file symbol of a cell or a side: 'B' for 1, 'W' for -1, '.' for 0.
        private static char SymbolOf(sbyte value)
        {
            return value == 1 ? 'B' : value == -1 ? 'W' : '.';
        }

        // Node of the singly linked list; the snapshot is immutable and may be shared between stacks.
        private sealed class Node
        {
            internal readonly GameSnapshot Value;
            internal Node Next;

            internal Node(GameSnapshot value, Node next)
            {
                Value = value;
                Next = next;
            }
        }
    }
}
