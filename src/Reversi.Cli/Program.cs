using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Reversi.History;

namespace Reversi.Cli
{
    /// <summary>
    /// Console demonstration of the overloaded operators, conversions, indexer and text input and output of SnapshotStack.
    /// </summary>
    internal static class Program
    {
        private const int BoardSize = 8;
        private const string SampleFolderName = "samples";
        private const string SampleFileName = "stack.txt";
        private const string OutputFileName = "history-out.txt";

        private static void Main()
        {
            GameSnapshot a = CreateSnapshotA();
            GameSnapshot b = CreateSnapshotB();
            GameSnapshot c = CreateSnapshotC();

            ShowSnapshots(a, b, c);
            ShowConstructors(a, b, c);
            ShowImplicitConversion(a, b);
            ShowTransfer(a, b, c);
            ShowCountPeekIndexer(a, b, c);
            ShowTrueFalse(a);
            ShowEquality(a, b);
            ShowExplicitConversion(a, b, c);
            ShowWriteToConsole(a, b, c);
            ShowFileReadWrite();
            ShowErrors(a);
            ShowReadFromConsole();
        }

        // 1. Snapshot constructor, snapshot indexer and ToString.
        private static void ShowSnapshots(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(1, "Snapshots A, B, C");
            PrintSnapshot("A", a);
            PrintSnapshot("B", b);
            PrintSnapshot("C", c);
            Print("A[27] (row 3, column 3) -> {0}; A[28] (row 3, column 4) -> {1}", a[27], a[28]);
        }

        // 2. Default constructor, constructor from an array and copy constructor.
        private static void ShowConstructors(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(2, "Stack constructors");
            var empty = new SnapshotStack();
            Print("new SnapshotStack() -> {0}", empty);

            var original = new SnapshotStack(new[] { a, b, c });
            Print("new SnapshotStack(array [A, B, C]) -> {0}", original);

            var copy = new SnapshotStack(original);
            Print("new SnapshotStack(original) -> {0}", copy);

            GameSnapshot removed = copy > new SnapshotStack();
            Print("copy > new SnapshotStack() returned {0}", removed);
            Print("copy -> {0}; original -> {1}", copy, original);
        }

        // 3. Implicit conversion GameSnapshot -> SnapshotStack and writing with history < snapshot.
        private static void ShowImplicitConversion(GameSnapshot a, GameSnapshot b)
        {
            PrintHeader(3, "Implicit conversion and history < snapshot");
            SnapshotStack single = a;
            Print("SnapshotStack single = A -> {0}", single);

            var history = new SnapshotStack();
            GameSnapshot written = history < a;
            Print("history < A returned {0}; history -> {1}", written, history);
            written = history < b;
            Print("history < B returned {0}; history -> {1}", written, history);
        }

        // 4. Transfer between the history and the redo stack: undo with >, redo with <.
        private static void ShowTransfer(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(4, "Transfer: undo and redo");
            var history = new SnapshotStack(new[] { a, b, c });
            var redo = new SnapshotStack();
            Print("history -> {0}; redo -> {1}", history, redo);

            GameSnapshot moved = history > redo;
            Print("Undo: history > redo returned {0}; history -> {1}; redo -> {2}", moved, history, redo);
            moved = history > redo;
            Print("Undo: history > redo returned {0}; history -> {1}; redo -> {2}", moved, history, redo);
            moved = history < redo;
            Print("Redo: history < redo returned {0}; history -> {1}; redo -> {2}", moved, history, redo);
        }

        // 5. Count, Peek and the stack indexer.
        private static void ShowCountPeekIndexer(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(5, "Count, Peek and indexer");
            var stack = new SnapshotStack(new[] { a, b, c });
            Print("stack -> {0}", stack);
            Print("stack.Count -> {0}", stack.Count);
            Print("stack.Peek -> {0}", stack.Peek);
            PrintDepths(stack);
            Print("stack after reading -> {0}", stack);
        }

        // 6. Operators true and false for a non-empty, an empty and a null stack.
        private static void ShowTrueFalse(GameSnapshot a)
        {
            PrintHeader(6, "Operators true and false");
            ShowTruth("non-empty stack", new SnapshotStack(new[] { a }));
            ShowTruth("empty stack", new SnapshotStack());
            ShowTruth("null stack", null);
            Print("Operator false is called only by && and || with user-defined & and |, which the class does not declare, so it is invoked by reflection.");
        }

        // 7. Equality operators, Equals and GetHashCode.
        private static void ShowEquality(GameSnapshot a, GameSnapshot b)
        {
            PrintHeader(7, "Equality: ==, !=, Equals, GetHashCode");
            var first = new SnapshotStack(new[] { a, b });
            var second = new SnapshotStack(new[] { a, b });
            Print("first = stack[A,B]; second = stack[A,B]");
            Print(
                "first == second -> {0}; first != second -> {1}; first.Equals(second) -> {2}; equal hash codes -> {3}",
                first == second,
                first != second,
                first.Equals(second),
                first.GetHashCode() == second.GetHashCode());
            Print("after comparison: first -> {0}; second -> {1}", first, second);

            var reversed = new SnapshotStack(new[] { b, a });
            Print(
                "reversed = stack[B,A]: first == reversed -> {0}; first != reversed -> {1}; first.Equals(reversed) -> {2}",
                first == reversed,
                first != reversed,
                first.Equals(reversed));

            SnapshotStack none = null;
            SnapshotStack otherNone = null;
            Print(
                "null == null -> {0}; first == null -> {1}; null == first -> {2}; first != null -> {3}",
                none == otherNone,
                first == none,
                none == first,
                first != none);
            Print("first.Equals(null) -> {0}; first.Equals(\"text\") -> {1}", first.Equals(null), first.Equals("text"));

            var copy = new SnapshotStack(first);
            Print(
                "copy = new SnapshotStack(first): first == copy -> {0}; first.Equals(copy) -> {1}; equal hash codes -> {2}; same object -> {3}",
                first == copy,
                first.Equals(copy),
                first.GetHashCode() == copy.GetHashCode(),
                ReferenceEquals(first, copy));
        }

        // 8. Explicit conversion SnapshotStack -> GameSnapshot[] (from the bottom to the top).
        private static void ShowExplicitConversion(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(8, "Explicit conversion to GameSnapshot[]");
            var stack = new SnapshotStack(new[] { a, b, c });
            var array = (GameSnapshot[])stack;
            Print("(GameSnapshot[])stack[A,B,C] -> Length {0}", array.Length);
            for (int index = 0; index < array.Length; index++)
            {
                Print("  [{0}] -> {1}", index, array[index]);
            }

            Print("stack after conversion -> {0}", stack);
            var emptyArray = (GameSnapshot[])new SnapshotStack();
            Print("(GameSnapshot[])new SnapshotStack() -> Length {0}", emptyArray.Length);
        }

        // 9. Write to Console.Out.
        private static void ShowWriteToConsole(GameSnapshot a, GameSnapshot b, GameSnapshot c)
        {
            PrintHeader(9, "Write to Console.Out");
            var stack = new SnapshotStack(new[] { a, b, c });
            Print("stack[A,B,C].Write(Console.Out):");
            stack.Write(Console.Out);
        }

        // 10. Read from the sample file, Write to a file and Read it back.
        private static void ShowFileReadWrite()
        {
            PrintHeader(10, "File: Read, Write and Read back");
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string samplePath = Path.Combine(Path.Combine(folder, SampleFolderName), SampleFileName);
            string outputPath = Path.Combine(folder, OutputFileName);
            try
            {
                SnapshotStack fromSample;
                using (var reader = new StreamReader(samplePath))
                {
                    fromSample = SnapshotStack.Read(reader);
                }

                Print("Read({0}\\{1}) -> {2}", SampleFolderName, SampleFileName, fromSample);
                PrintDepths(fromSample);

                using (var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false)))
                {
                    fromSample.Write(writer);
                }

                Print("Write -> {0}", OutputFileName);

                SnapshotStack readBack;
                using (var reader = new StreamReader(outputPath))
                {
                    readBack = SnapshotStack.Read(reader);
                }

                Print("Read({0}) -> {1}", OutputFileName, readBack);
                Print("read back == read from sample -> {0}", readBack == fromSample);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is FormatException)
            {
                PrintError(e);
            }
        }

        // 11. Errors: transfer from an empty stack and Read of wrong text.
        private static void ShowErrors(GameSnapshot a)
        {
            PrintHeader(11, "Errors");
            var target = new SnapshotStack(new[] { a });
            var source = new SnapshotStack();
            try
            {
                GameSnapshot moved = target < source;
                Print("target < source returned {0}", moved);
            }
            catch (InvalidOperationException e)
            {
                Print("target < source (source is empty):");
                PrintError(e);
            }

            Print("after the error: target -> {0}; source -> {1}", target, source);

            try
            {
                SnapshotStack stack = SnapshotStack.Read(new StringReader("NOT A STACK\n"));
                Print("Read returned {0}", stack);
            }
            catch (FormatException e)
            {
                Print("Read(\"NOT A STACK\"):");
                PrintError(e);
            }
        }

        // 12. Read from Console.In: redirected input is read at once, otherwise the user pastes a stack.
        private static void ShowReadFromConsole()
        {
            PrintHeader(12, "Read from Console.In");
            if (Console.IsInputRedirected)
            {
                Print("Input is redirected; reading the stack from it.");
            }
            else
            {
                Print("Paste a stack in the file format and press Ctrl+Z, Enter");
            }

            try
            {
                SnapshotStack fromConsole = SnapshotStack.Read(Console.In);
                Print("Read(Console.In) -> {0}", fromConsole);
                PrintDepths(fromConsole);
            }
            catch (FormatException e)
            {
                PrintError(e);
            }
        }

        private static void ShowTruth(string name, SnapshotStack stack)
        {
            string branch;
            if (stack)
            {
                branch = "then";
            }
            else
            {
                branch = "else";
            }

            Print(
                "{0}: if (stack) -> {1} branch; stack ? \"non-empty\" : \"empty or null\" -> {2}; operator false (op_False) -> {3}",
                name,
                branch,
                stack ? "non-empty" : "empty or null",
                InvokeOperatorFalse(stack));
        }

        // Operator false is reachable only through && or || with user-defined & and |, so it is invoked by reflection.
        private static bool InvokeOperatorFalse(SnapshotStack stack)
        {
            MethodInfo method = typeof(SnapshotStack).GetMethod("op_False");
            return (bool)method.Invoke(null, new object[] { stack });
        }

        private static void PrintSnapshot(string name, GameSnapshot snapshot)
        {
            Print("{0} -> {1}; SideToMove {2}; MoveNumber {3}", name, snapshot, snapshot.SideToMove, snapshot.MoveNumber);
            var line = new char[BoardSize];
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    line[column] = SymbolOf(snapshot[BoardSize * row + column]);
                }

                Print("  {0}", new string(line));
            }
        }

        private static void PrintDepths(SnapshotStack stack)
        {
            for (int depth = 0; depth < stack.Count; depth++)
            {
                Print("  stack[{0}] -> {1}", depth, stack[depth]);
            }
        }

        private static void PrintHeader(int number, string title)
        {
            Console.WriteLine();
            Print("== {0}. {1} ==", number, title);
        }

        private static void PrintError(Exception e)
        {
            Print("  {0}: {1}", e.GetType().Name, e.Message);
        }

        private static void Print(string format, params object[] args)
        {
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
        }

        private static char SymbolOf(sbyte value)
        {
            return value == 1 ? 'B' : value == -1 ? 'W' : '.';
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

        // Builds a snapshot from 8 rows of '.', 'B' and 'W'.
        private static GameSnapshot CreateSnapshot(sbyte sideToMove, int moveNumber, params string[] rows)
        {
            var cells = new sbyte[BoardSize * BoardSize];
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    char symbol = rows[row][column];
                    cells[BoardSize * row + column] = symbol == 'B' ? (sbyte)1 : symbol == 'W' ? (sbyte)(-1) : (sbyte)0;
                }
            }

            return new GameSnapshot(cells, sideToMove, moveNumber);
        }
    }
}
