using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Reversi.Rendering
{
    /// <summary>
    /// Draws the learning curve: the score against the control opponents Random and Greedy by game number.
    /// </summary>
    public static class LearningCurveChart
    {
        /// <summary>
        /// The colour of the background of the whole bounds.
        /// </summary>
        public static readonly Color BackgroundColor = Color.White;

        /// <summary>
        /// The colour of the axes and their labels.
        /// </summary>
        public static readonly Color AxisColor = Color.Black;

        /// <summary>
        /// The colour of the series against Random.
        /// </summary>
        public static readonly Color RandomColor = Color.Blue;

        /// <summary>
        /// The colour of the series against Greedy.
        /// </summary>
        public static readonly Color GreedyColor = Color.Red;

        private const int LeftMargin = 40;
        private const int TopMargin = 30;
        private const int RightMargin = 10;
        private const int BottomMargin = 25;
        private const int MinWidth = LeftMargin + RightMargin + 10;
        private const int MinHeight = TopMargin + BottomMargin + 10;
        private const float SeriesWidth = 2f;
        private const int MarkerRadius = 3;
        private const float FontSize = 8f;
        private const int SwatchLength = 14;
        private const int SwatchGap = 4;
        private const int EntryGap = 10;

        private static readonly double[] ScoreLabels = { 0.0, 0.5, 1.0 };

        /// <summary>
        /// Returns the plot area: the bounds without margins left 40, top 30 (the strip of the legend), right 10 and bottom 25.
        /// </summary>
        /// <exception cref="ArgumentException">The width of the bounds is less than 60 or the height less than 65.</exception>
        public static Rectangle GetPlotArea(Rectangle bounds)
        {
            if (bounds.Width < MinWidth || bounds.Height < MinHeight)
            {
                throw new ArgumentException("The bounds must be at least 60 wide and 65 high.", nameof(bounds));
            }

            return new Rectangle(
                bounds.X + LeftMargin, bounds.Y + TopMargin, bounds.Width - LeftMargin - RightMargin, bounds.Height - TopMargin - BottomMargin);
        }

        /// <summary>
        /// Returns the point of a game and a score: x = Left + Round(Width * game / maxGame), y = Bottom - Round(Height * score).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxGame"/> is less than 1.</exception>
        public static Point Map(Rectangle plotArea, int maxGame, int game, double score)
        {
            if (maxGame < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxGame), maxGame, "The last game must be at least 1.");
            }

            int x = plotArea.Left + (int)Math.Round((double)plotArea.Width * game / maxGame);
            int y = plotArea.Bottom - (int)Math.Round(plotArea.Height * score);
            return new Point(x, y);
        }

        /// <summary>
        /// Draws the background, the left and bottom axes with labels, the legend in one line in the strip above the plot area
        /// (right-aligned to the area: "Random", then "Greedy", each with a short line in its colour), and the series Greedy,
        /// then Random:
        /// a polyline of width 2 and a filled circle of radius 3 at every point. The last game number is the maximum
        /// of the x axis; with empty arrays it is 1 and only the background, the axes, the labels and the legend are drawn.
        /// Nothing is drawn outside the bounds; the clip region and the smoothing mode of the graphics are restored.
        /// </summary>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        /// <exception cref="ArgumentException">The arrays differ in length; a game number is less than 1 or the numbers
        /// do not strictly increase; the bounds are less than 60 x 65.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A score is outside 0 to 1 or NaN.</exception>
        public static void Draw(Graphics graphics, Rectangle bounds, int[] games, double[] randomScores, double[] greedyScores)
        {
            CheckArguments(graphics, games, randomScores, greedyScores);
            Rectangle plot = GetPlotArea(bounds);
            int maxGame = games.Length == 0 ? 1 : games[games.Length - 1];

            SmoothingMode smoothing = graphics.SmoothingMode;
            Region clip = graphics.Clip;
            try
            {
                // Nothing is drawn outside the bounds, the legend at the least width included.
                graphics.SetClip(bounds, CombineMode.Intersect);
                graphics.SmoothingMode = SmoothingMode.None;
                using (var background = new SolidBrush(BackgroundColor))
                {
                    graphics.FillRectangle(background, bounds);
                }

                DrawAxes(graphics, bounds, plot, maxGame);
                DrawLegend(graphics, bounds, plot);

                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                DrawSeries(graphics, plot, maxGame, games, greedyScores, GreedyColor);
                DrawSeries(graphics, plot, maxGame, games, randomScores, RandomColor);
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
                graphics.Clip = clip;
                clip.Dispose();
            }
        }

        private static void CheckArguments(Graphics graphics, int[] games, double[] randomScores, double[] greedyScores)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException(nameof(graphics));
            }

            if (games == null)
            {
                throw new ArgumentNullException(nameof(games));
            }

            if (randomScores == null)
            {
                throw new ArgumentNullException(nameof(randomScores));
            }

            if (greedyScores == null)
            {
                throw new ArgumentNullException(nameof(greedyScores));
            }

            if (randomScores.Length != games.Length || greedyScores.Length != games.Length)
            {
                throw new ArgumentException("The games and both series must have the same length.", nameof(games));
            }

            for (int index = 0; index < games.Length; index++)
            {
                if (games[index] < 1 || (index > 0 && games[index] <= games[index - 1]))
                {
                    throw new ArgumentException("The game numbers must be at least 1 and strictly increase.", nameof(games));
                }
            }

            CheckScores(randomScores, nameof(randomScores));
            CheckScores(greedyScores, nameof(greedyScores));
        }

        private static void CheckScores(double[] scores, string parameterName)
        {
            foreach (double score in scores)
            {
                if (!(score >= 0.0 && score <= 1.0))
                {
                    throw new ArgumentOutOfRangeException(parameterName, score, "A score must be from 0 to 1.");
                }
            }
        }

        private static void DrawAxes(Graphics graphics, Rectangle bounds, Rectangle plot, int maxGame)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            using (var pen = new Pen(AxisColor, 1))
            using (var brush = new SolidBrush(AxisColor))
            using (var font = new Font(FontFamily.GenericSansSerif, FontSize))
            using (var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            using (var last = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
            {
                graphics.DrawLine(pen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                graphics.DrawLine(pen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

                foreach (double score in ScoreLabels)
                {
                    int y = Map(plot, maxGame, 0, score).Y;
                    var label = new RectangleF(bounds.Left, y - FontSize, LeftMargin - 4, 2 * FontSize);
                    graphics.DrawString(score.ToString("0.#", culture), font, brush, label, right);
                }

                int labelTop = plot.Bottom + 3;
                float labelHeight = BottomMargin - 3;
                graphics.DrawString("0", font, brush, new RectangleF(plot.Left - 30, labelTop, 60, labelHeight), centre);
                graphics.DrawString(maxGame.ToString(culture), font, brush, new RectangleF(bounds.Right - 80, labelTop, 80, labelHeight), last);
            }
        }

        private static void DrawLegend(Graphics graphics, Rectangle bounds, Rectangle plot)
        {
            using (var font = new Font(FontFamily.GenericSansSerif, FontSize))
            using (var format = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                float middle = (bounds.Top + plot.Top) / 2f;
                float lineHeight = font.GetHeight(graphics);
                float right = plot.Right;
                right = DrawLegendEntry(graphics, font, format, "Greedy", GreedyColor, right, middle, lineHeight) - EntryGap;
                DrawLegendEntry(graphics, font, format, "Random", RandomColor, right, middle, lineHeight);
            }
        }

        // Draws a short line and the name in the colour, ending at the right edge; returns the left edge of the entry.
        private static float DrawLegendEntry(
            Graphics graphics, Font font, StringFormat format, string name, Color color, float right, float middle, float lineHeight)
        {
            float textWidth = graphics.MeasureString(name, font, PointF.Empty, format).Width;
            float textLeft = right - textWidth;
            int lineRight = (int)Math.Floor(textLeft) - SwatchGap;
            int lineLeft = lineRight - SwatchLength;
            int lineY = (int)Math.Round(middle);
            using (var pen = new Pen(color, SeriesWidth))
            using (var brush = new SolidBrush(color))
            {
                graphics.DrawLine(pen, lineLeft, lineY, lineRight, lineY);
                graphics.DrawString(name, font, brush, new RectangleF(textLeft, middle - lineHeight / 2f, textWidth, lineHeight), format);
            }

            return lineLeft;
        }

        private static void DrawSeries(Graphics graphics, Rectangle plot, int maxGame, int[] games, double[] scores, Color color)
        {
            if (games.Length == 0)
            {
                return;
            }

            var points = new Point[games.Length];
            for (int index = 0; index < games.Length; index++)
            {
                points[index] = Map(plot, maxGame, games[index], scores[index]);
            }

            using (var pen = new Pen(color, SeriesWidth))
            using (var brush = new SolidBrush(color))
            {
                if (points.Length > 1)
                {
                    graphics.DrawLines(pen, points);
                }

                foreach (Point point in points)
                {
                    graphics.FillEllipse(brush, point.X - MarkerRadius, point.Y - MarkerRadius, 2 * MarkerRadius, 2 * MarkerRadius);
                }
            }
        }
    }
}
