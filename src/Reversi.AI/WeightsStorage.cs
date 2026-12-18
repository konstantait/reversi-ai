using System;
using System.Globalization;
using System.IO;
using System.Text;
using Reversi.Algebra;

namespace Reversi.AI
{
    /// <summary>
    /// Weights file v1: lines "REVERSI-WEIGHTS v1", "schema 1", "dim 389", "config &lt;line&gt;", then one line
    /// "&lt;index&gt; &lt;value&gt;" for each non-zero weight in ascending order. Every line ends with LF.
    /// </summary>
    public static class WeightsStorage
    {
        private const string FormatLine = "REVERSI-WEIGHTS v1";
        private const string ConfigPrefix = "config ";
        private const char LineEnd = '\n';

        private static readonly string SchemaLine = "schema " + FeatureExtractor.SchemaVersion.ToString("D", CultureInfo.InvariantCulture);
        private static readonly string DimensionLine = "dim " + FeatureExtractor.Dimension.ToString("D", CultureInfo.InvariantCulture);

        /// <summary>
        /// Writes the weights file with LF line endings, independent of the NewLine of the writer.
        /// Values are written as "G17" with the invariant culture.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="writer"/>, <paramref name="weights"/> or <paramref name="config"/> is null.</exception>
        /// <exception cref="ArgumentException">The dimension is not 389, or the config is empty or contains CR or LF.</exception>
        public static void Write(TextWriter writer, ISparseVector weights, string config)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (weights.Dimension != FeatureExtractor.Dimension)
            {
                throw new ArgumentException("The dimension of the weights must be 389.", nameof(weights));
            }

            if (config.Length == 0 || config.IndexOf('\r') >= 0 || config.IndexOf('\n') >= 0)
            {
                throw new ArgumentException("The config must be one non-empty line.", nameof(config));
            }

            var text = new StringBuilder();
            AppendLine(text, FormatLine);
            AppendLine(text, SchemaLine);
            AppendLine(text, DimensionLine);
            AppendLine(text, ConfigPrefix + config);
            for (int index = 0; index < FeatureExtractor.Dimension; index++)
            {
                double value = weights.Get(index);
                if (value != 0.0)
                {
                    AppendLine(text, index.ToString("D", CultureInfo.InvariantCulture) + " " +
                        value.ToString("G17", CultureInfo.InvariantCulture));
                }
            }

            writer.Write(text.ToString());
        }

        /// <summary>
        /// Reads a weights file with LF or CRLF line endings; the last line may have no ending.
        /// Returns a new vector of dimension 389 and the config line.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> is null.</exception>
        /// <exception cref="InvalidDataException">The header is wrong or missing, a weight line does not have exactly two
        /// fields, an index is outside 0 to 388 or repeated, or a value is not a finite number.</exception>
        public static ISparseVector Read(TextReader reader, out string config)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }

            ExpectLine(reader, FormatLine);
            ExpectLine(reader, SchemaLine);
            ExpectLine(reader, DimensionLine);
            string configLine = reader.ReadLine();
            if (configLine == null || !configLine.StartsWith(ConfigPrefix, StringComparison.Ordinal) ||
                configLine.Length == ConfigPrefix.Length)
            {
                throw new InvalidDataException("The config line is missing or empty.");
            }

            var weights = new SparseVector(FeatureExtractor.Dimension);
            var seen = new bool[FeatureExtractor.Dimension];
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] fields = line.Split(' ');
                if (fields.Length != 2)
                {
                    throw new InvalidDataException("A weight line must have an index and a value separated by one space.");
                }

                int index;
                if (!int.TryParse(fields[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out index) ||
                    index < 0 || index >= FeatureExtractor.Dimension)
                {
                    throw new InvalidDataException("The index must be an integer from 0 to 388.");
                }

                if (seen[index])
                {
                    throw new InvalidDataException("The index " + index.ToString(CultureInfo.InvariantCulture) + " is repeated.");
                }

                double value;
                if (!double.TryParse(fields[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new InvalidDataException("The weight must be a finite number.");
                }

                seen[index] = true;
                weights.Set(index, value);
            }

            config = configLine.Substring(ConfigPrefix.Length);
            return weights;
        }

        /// <summary>
        /// Builds the text with <see cref="Write"/> and only then writes the file in UTF-8 without a byte order mark.
        /// Input-output exceptions are not caught.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="path"/>, <paramref name="weights"/> or <paramref name="config"/> is null.</exception>
        /// <exception cref="ArgumentException">The dimension is not 389, or the config is empty or contains CR or LF.</exception>
        public static void Save(string path, ISparseVector weights, string config)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            var writer = new StringWriter(CultureInfo.InvariantCulture);
            Write(writer, weights, config);
            File.WriteAllText(path, writer.ToString(), new UTF8Encoding(false));
        }

        /// <summary>
        /// Reads the weights file at the path with <see cref="Read"/>. Input-output exceptions are not caught.
        /// </summary>
        /// <exception cref="InvalidDataException">The file is not a valid weights file.</exception>
        public static ISparseVector Load(string path, out string config)
        {
            using (StreamReader reader = File.OpenText(path))
            {
                return Read(reader, out config);
            }
        }

        private static void AppendLine(StringBuilder text, string line)
        {
            text.Append(line).Append(LineEnd);
        }

        private static void ExpectLine(TextReader reader, string expected)
        {
            string line = reader.ReadLine();
            if (line != expected)
            {
                throw new InvalidDataException("Expected the line \"" + expected + "\".");
            }
        }
    }
}
