using System;
using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.AI;
using Reversi.Algebra;

namespace Reversi.Tests.AI
{
    [TestClass]
    public class WeightsStorageUnitTest
    {
        private const string Config = "games=3 alpha=0.1:0.05 seed=2";

        // Exact LF text of the weights {0: 0.5, 7: -1.25, 388: 3}.
        private const string ExpectedText =
            "REVERSI-WEIGHTS v1\n" +
            "schema 1\n" +
            "dim 389\n" +
            "config games=3 alpha=0.1:0.05 seed=2\n" +
            "0 0.5\n" +
            "7 -1.25\n" +
            "388 3\n";

        private const string Header =
            "REVERSI-WEIGHTS v1\n" +
            "schema 1\n" +
            "dim 389\n" +
            "config c\n";

        // L14: Write produces the exact LF text even when the writer uses CRLF as its NewLine.
        [TestMethod]
        public void Write_ThreeWeights_WritesExactLfText()
        {
            // Arrange
            var writer = new StringWriter();
            writer.NewLine = "\r\n";

            // Act
            WeightsStorage.Write(writer, CreateWeights(), Config);

            // Assert
            Assert.AreEqual(ExpectedText, writer.ToString());
        }

        // L14: Zero weights write only the four header lines.
        [TestMethod]
        public void Write_ZeroWeights_WritesHeaderOnly()
        {
            // Arrange
            var writer = new StringWriter();

            // Act
            WeightsStorage.Write(writer, new SparseVector(389), "c");

            // Assert
            Assert.AreEqual(Header, writer.ToString());
        }

        // L14: Values are written with 17 significant digits and are read back bit for bit.
        [TestMethod]
        public void WriteThenRead_AwkwardValues_RoundTripsExactly()
        {
            // Arrange
            var weights = new SparseVector(389);
            weights.Set(5, 0.1);
            weights.Set(6, -1.0 / 3.0);
            weights.Set(300, 1e-300);
            weights.Set(301, 123456789.123456789);
            var writer = new StringWriter();
            WeightsStorage.Write(writer, weights, "c");
            string config;

            // Act
            ISparseVector read = WeightsStorage.Read(new StringReader(writer.ToString()), out config);

            // Assert
            Assert.AreEqual(weights, read);
            Assert.IsTrue(writer.ToString().Contains("\n5 0.10000000000000001\n"));
        }

        // L14: The LF text is read into equal weights and the same config.
        [TestMethod]
        public void Read_LfText_ReturnsWeightsAndConfig()
        {
            // Arrange
            string config;

            // Act
            ISparseVector weights = WeightsStorage.Read(new StringReader(ExpectedText), out config);

            // Assert
            Assert.AreEqual(CreateWeights(), weights);
            Assert.AreEqual(389, weights.Dimension);
            Assert.AreEqual(Config, config);
        }

        // L14: The same text with CRLF endings is read in the same way.
        [TestMethod]
        public void Read_CrlfText_ReturnsSameWeightsAndConfig()
        {
            // Arrange
            string text = ExpectedText.Replace("\n", "\r\n");
            string config;

            // Act
            ISparseVector weights = WeightsStorage.Read(new StringReader(text), out config);

            // Assert
            Assert.AreEqual(CreateWeights(), weights);
            Assert.AreEqual(Config, config);
        }

        // L14: The last line may have no ending.
        [TestMethod]
        public void Read_NoFinalLineEnding_ReturnsSameWeightsAndConfig()
        {
            // Arrange
            string text = ExpectedText.Substring(0, ExpectedText.Length - 1);
            string config;

            // Act
            ISparseVector weights = WeightsStorage.Read(new StringReader(text), out config);

            // Assert
            Assert.AreEqual(CreateWeights(), weights);
            Assert.AreEqual(Config, config);
        }

        // L14: Save writes the exact LF text in UTF-8 without a byte order mark, and Load reads it back.
        [TestMethod]
        public void SaveThenLoad_TemporaryFile_RoundTrips()
        {
            // Arrange
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                // Act
                WeightsStorage.Save(path, CreateWeights(), Config);
                string config;
                ISparseVector weights = WeightsStorage.Load(path, out config);
                byte[] bytes = File.ReadAllBytes(path);

                // Assert
                Assert.AreEqual(CreateWeights(), weights);
                Assert.AreEqual(Config, config);
                CollectionAssert.AreEqual(new UTF8Encoding(false).GetBytes(ExpectedText), bytes);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // L15: A wrong first line is rejected with InvalidDataException.
        [TestMethod]
        public void Read_WrongFirstLine_ThrowsInvalidDataException()
        {
            // Arrange
            string text = ExpectedText.Replace("REVERSI-WEIGHTS v1", "REVERSI-WEIGHTS v2");

            // Act & Assert
            AssertRejected(text);
        }

        // L15: Schema 2 is rejected with InvalidDataException.
        [TestMethod]
        public void Read_Schema2_ThrowsInvalidDataException()
        {
            // Arrange
            string text = ExpectedText.Replace("schema 1", "schema 2");

            // Act & Assert
            AssertRejected(text);
        }

        // L15: Dimension 388 is rejected with InvalidDataException.
        [TestMethod]
        public void Read_Dim388_ThrowsInvalidDataException()
        {
            // Arrange
            string text = ExpectedText.Replace("dim 389", "dim 388");

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A missing config line (weights right after dim) is rejected with InvalidDataException.
        [TestMethod]
        public void Read_MissingConfig_ThrowsInvalidDataException()
        {
            // Arrange
            string text = "REVERSI-WEIGHTS v1\nschema 1\ndim 389\n0 0.5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A config line with nothing after the prefix is rejected with InvalidDataException.
        [TestMethod]
        public void Read_EmptyConfig_ThrowsInvalidDataException()
        {
            // Arrange
            string text = "REVERSI-WEIGHTS v1\nschema 1\ndim 389\nconfig \n0 0.5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A file that ends after the first line is rejected with InvalidDataException.
        [TestMethod]
        public void Read_MissingHeaderLines_ThrowsInvalidDataException()
        {
            // Arrange
            string text = "REVERSI-WEIGHTS v1\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: Index -1 is rejected with InvalidDataException.
        [TestMethod]
        public void Read_IndexMinusOne_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "-1 0.5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: Index 389 is rejected with InvalidDataException.
        [TestMethod]
        public void Read_Index389_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "389 0.5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A repeated index is rejected with InvalidDataException.
        [TestMethod]
        public void Read_RepeatedIndex_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "7 0.5\n7 0.25\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A NaN weight is rejected with InvalidDataException.
        [TestMethod]
        public void Read_NaNValue_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "7 NaN\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: An infinite weight is rejected with InvalidDataException.
        [TestMethod]
        public void Read_InfinityValue_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "7 Infinity\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A line with three fields is rejected with InvalidDataException.
        [TestMethod]
        public void Read_ThreeFields_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "7 0.5 1\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: An empty line between weights is rejected with InvalidDataException.
        [TestMethod]
        public void Read_EmptyLineInMiddle_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "0 0.5\n\n7 -1.25\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: An index that is not a number is rejected with InvalidDataException.
        [TestMethod]
        public void Read_IndexNotNumber_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "x 0.5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A value with a decimal comma is rejected with InvalidDataException.
        [TestMethod]
        public void Read_DecimalComma_ThrowsInvalidDataException()
        {
            // Arrange
            string text = Header + "7 0,5\n";

            // Act & Assert
            AssertRejected(text);
        }

        // L15: A null reader is rejected with ArgumentNullException.
        [TestMethod]
        public void Read_NullReader_ThrowsArgumentNullException()
        {
            // Arrange
            string config;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => WeightsStorage.Read(null, out config));
        }

        // L15: Write rejects a null writer with ArgumentNullException.
        [TestMethod]
        public void Write_NullWriter_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => WeightsStorage.Write(null, CreateWeights(), Config));
        }

        // L15: Write rejects null weights with ArgumentNullException.
        [TestMethod]
        public void Write_NullWeights_ThrowsArgumentNullException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => WeightsStorage.Write(writer, null, Config));
        }

        // L15: Write rejects a null config with ArgumentNullException.
        [TestMethod]
        public void Write_NullConfig_ThrowsArgumentNullException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => WeightsStorage.Write(writer, CreateWeights(), null));
        }

        // L15: Write rejects dimension 388 with ArgumentException.
        [TestMethod]
        public void Write_Dimension388_ThrowsArgumentException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => WeightsStorage.Write(writer, new SparseVector(388), Config));
        }

        // L15: Write rejects a config with "\n" with ArgumentException.
        [TestMethod]
        public void Write_ConfigWithLf_ThrowsArgumentException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => WeightsStorage.Write(writer, CreateWeights(), "a\nb"));
        }

        // L15: Write rejects a config with "\r" with ArgumentException.
        [TestMethod]
        public void Write_ConfigWithCr_ThrowsArgumentException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => WeightsStorage.Write(writer, CreateWeights(), "a\rb"));
        }

        // L15: Write rejects an empty config with ArgumentException.
        [TestMethod]
        public void Write_EmptyConfig_ThrowsArgumentException()
        {
            // Arrange
            var writer = new StringWriter();

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => WeightsStorage.Write(writer, CreateWeights(), string.Empty));
        }

        // L15: Save rejects a null path with ArgumentNullException.
        [TestMethod]
        public void Save_NullPath_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => WeightsStorage.Save(null, CreateWeights(), Config));
        }

        // Asserts that Read rejects the text with InvalidDataException.
        private static void AssertRejected(string text)
        {
            string config;
            Assert.ThrowsException<InvalidDataException>(() => WeightsStorage.Read(new StringReader(text), out config));
        }

        // Weights {0: 0.5, 7: -1.25, 388: 3}.
        private static SparseVector CreateWeights()
        {
            var weights = new SparseVector(389);
            weights.Set(0, 0.5);
            weights.Set(7, -1.25);
            weights.Set(388, 3.0);
            return weights;
        }
    }
}
