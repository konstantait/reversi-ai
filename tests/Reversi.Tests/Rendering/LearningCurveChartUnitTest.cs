using System;
using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reversi.Rendering;

namespace Reversi.Tests.Rendering
{
    [TestClass]
    public class LearningCurveChartUnitTest
    {
        private static readonly int[] ThreeGames = { 10, 20, 30 };

        private static readonly double[] ThreeRandomScores = { 0.2, 0.5, 0.9 };

        private static readonly double[] ThreeGreedyScores = { 0.1, 0.3, 0.4 };

        // D05: GetPlotArea of (0, 0, 400, 250) leaves margins left 40, top 30, right 10, bottom 25.
        [TestMethod]
        public void GetPlotArea_Bounds400x250_ReturnsMarginedArea()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);

            // Act
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(40, 30, 350, 195), plot);
        }

        // D05: GetPlotArea of offset bounds (5, 6, 400, 250) moves the area by the offset.
        [TestMethod]
        public void GetPlotArea_OffsetBounds_ReturnsShiftedArea()
        {
            // Arrange
            var bounds = new Rectangle(5, 6, 400, 250);

            // Act
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(45, 36, 350, 195), plot);
        }

        // D05: The least bounds 60 x 65 give an area 10 x 10.
        [TestMethod]
        public void GetPlotArea_LeastBounds_ReturnsTenByTen()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 60, 65);

            // Act
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            // Assert
            Assert.AreEqual(new Rectangle(40, 30, 10, 10), plot);
        }

        // D05: Width 59 and height 64 are rejected with ArgumentException.
        [TestMethod]
        public void GetPlotArea_TooSmall_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => LearningCurveChart.GetPlotArea(new Rectangle(0, 0, 59, 100)));
            Assert.ThrowsException<ArgumentException>(() => LearningCurveChart.GetPlotArea(new Rectangle(0, 0, 100, 64)));
        }

        // D05: Map on the area (40, 10, 350, 215) with maxGame 30: game 0 is the left edge 40, game 30 the right edge 390,
        // game 15 the middle 40 + 175 = 215; score 0 is the bottom 225, score 1 the top 10, score 0.5 is
        // 225 - Math.Round(107.5) = 225 - 108 = 117.
        [TestMethod]
        public void Map_EdgesAndMiddle_ReturnsExactPoints()
        {
            // Arrange
            var plot = new Rectangle(40, 10, 350, 215);

            // Act
            Point origin = LearningCurveChart.Map(plot, 30, 0, 0.0);
            Point last = LearningCurveChart.Map(plot, 30, 30, 1.0);
            Point middle = LearningCurveChart.Map(plot, 30, 15, 0.5);

            // Assert
            Assert.AreEqual(new Point(40, 225), origin);
            Assert.AreEqual(new Point(390, 10), last);
            Assert.AreEqual(new Point(215, 117), middle);
        }

        // D05: Map rounds x: game 10 of 30 is 40 + Math.Round(350 * 10 / 30.0) = 40 + 117 = 157.
        [TestMethod]
        public void Map_GameTenOfThirty_RoundsX()
        {
            // Arrange
            var plot = new Rectangle(40, 10, 350, 215);

            // Act
            Point point = LearningCurveChart.Map(plot, 30, 10, 0.2);

            // Assert
            Assert.AreEqual(new Point(157, 182), point);
        }

        // D05: maxGame 0 is rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Map_MaxGameZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var plot = new Rectangle(40, 10, 350, 215);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => LearningCurveChart.Map(plot, 0, 0, 0.5));
        }

        // D06: A curve of three points (games 10, 20, 30): the pixel at Map of each point has the colour of its series.
        [TestMethod]
        public void Draw_ThreePoints_MarkersHaveSeriesColors()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, ThreeGames, ThreeRandomScores, ThreeGreedyScores);

                // Assert
                for (int index = 0; index < ThreeGames.Length; index++)
                {
                    Point random = LearningCurveChart.Map(plot, 30, ThreeGames[index], ThreeRandomScores[index]);
                    Point greedy = LearningCurveChart.Map(plot, 30, ThreeGames[index], ThreeGreedyScores[index]);
                    AssertPixel(LearningCurveChart.RandomColor, bitmap, random, "Random point " + index);
                    AssertPixel(LearningCurveChart.GreedyColor, bitmap, greedy, "Greedy point " + index);
                }
            }
        }

        // D06: Far from the series the plot keeps BackgroundColor; the left axis and the bottom axis have AxisColor.
        [TestMethod]
        public void Draw_ThreePoints_BackgroundAndAxes()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, ThreeGames, ThreeRandomScores, ThreeGreedyScores);

                // Assert
                AssertPixel(LearningCurveChart.BackgroundColor, bitmap, new Point(60, 30), "Background");
                AssertPixel(LearningCurveChart.BackgroundColor, bitmap, new Point(300, 215), "Background");
                AssertPixel(LearningCurveChart.BackgroundColor, bitmap, new Point(20, 240), "Background outside the area");
                AssertPixel(LearningCurveChart.AxisColor, bitmap, new Point(40, 100), "Left axis");
                AssertPixel(LearningCurveChart.AxisColor, bitmap, new Point(300, 225), "Bottom axis");
            }
        }

        // D06: Offset bounds (20, 30, 400, 250) in a 450 x 300 bitmap: the markers follow Map of the shifted area,
        // and the point (5, 5) outside the bounds stays untouched.
        [TestMethod]
        public void Draw_OffsetBounds_DrawsInsideBoundsOnly()
        {
            // Arrange
            var bounds = new Rectangle(20, 30, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            using (var bitmap = new Bitmap(450, 300))
            {
                // Act
                DrawChart(bitmap, bounds, ThreeGames, ThreeRandomScores, ThreeGreedyScores);

                // Assert
                AssertPixel(LearningCurveChart.RandomColor, bitmap, LearningCurveChart.Map(plot, 30, 30, 0.9), "Last random point");
                AssertPixel(LearningCurveChart.GreedyColor, bitmap, LearningCurveChart.Map(plot, 30, 10, 0.1), "First greedy point");
                Assert.AreEqual(0, bitmap.GetPixel(5, 5).ToArgb(), "Outside the bounds");
                Assert.AreEqual(0, bitmap.GetPixel(440, 290).ToArgb(), "Outside the bounds");
            }
        }

        // D06: Where both series meet at one point, Random is drawn after Greedy and covers it.
        [TestMethod]
        public void Draw_EqualScores_RandomCoversGreedy()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, new[] { 5 }, new[] { 0.5 }, new[] { 0.5 });

                // Assert
                AssertPixel(LearningCurveChart.RandomColor, bitmap, LearningCurveChart.Map(plot, 5, 5, 0.5), "Shared point");
            }
        }

        // D10: A curve of one point (game 7, Random 0.25, Greedy 0.75): the marker of each series has its colour
        // at Map of the point, which lies on the right edge of the plot area.
        [TestMethod]
        public void Draw_OnePoint_DrawsMarkersOfBothSeries()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);
            Point random = LearningCurveChart.Map(plot, 7, 7, 0.25);
            Point greedy = LearningCurveChart.Map(plot, 7, 7, 0.75);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, new[] { 7 }, new[] { 0.25 }, new[] { 0.75 });

                // Assert
                Assert.AreEqual(plot.Right, random.X);
                AssertPixel(LearningCurveChart.RandomColor, bitmap, random, "Random point");
                AssertPixel(LearningCurveChart.GreedyColor, bitmap, greedy, "Greedy point");
            }
        }

        // D11: Draw into a 200 x 100 bitmap filled with magenta, bounds (100, 10, 60, 65) - the least size: every pixel
        // outside the bounds stays magenta, the legend included.
        [TestMethod]
        public void Draw_LeastBoundsInsideBitmap_LeavesPixelsOutsideBoundsUnchanged()
        {
            // Arrange
            var bounds = new Rectangle(100, 10, 60, 65);
            int marker = Color.Magenta.ToArgb();

            using (var bitmap = new Bitmap(200, 100))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Magenta);
                }

                // Act
                DrawChart(bitmap, bounds, ThreeGames, ThreeRandomScores, ThreeGreedyScores);

                // Assert
                int changed = 0;
                for (int x = 0; x < bitmap.Width; x++)
                {
                    for (int y = 0; y < bitmap.Height; y++)
                    {
                        if (!bounds.Contains(x, y) && bitmap.GetPixel(x, y).ToArgb() != marker)
                        {
                            changed++;
                        }
                    }
                }

                Assert.AreEqual(0, changed, "Pixels changed outside the bounds");
                Assert.AreNotEqual(marker, bitmap.GetPixel(bounds.Left, bounds.Top).ToArgb(), "The background fills the bounds");
            }
        }

        // D07: An empty curve is drawn without an exception: axes, background in the middle of the area.
        [TestMethod]
        public void Draw_EmptyCurve_DrawsAxesAndBackground()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, new int[0], new double[0], new double[0]);

                // Assert
                AssertPixel(LearningCurveChart.AxisColor, bitmap, new Point(40, 100), "Left axis");
                AssertPixel(LearningCurveChart.AxisColor, bitmap, new Point(300, 225), "Bottom axis");
                AssertPixel(LearningCurveChart.BackgroundColor, bitmap, new Point(215, 117), "Centre of the area");
            }
        }

        // D09: A curve of three points with scores 0.95 to 1 in 400 x 250: inside the plot area, without the axes
        // and without the pixels within 4 of the series and markers, every pixel is BackgroundColor.
        [TestMethod]
        public void Draw_ScoresNearOne_PlotAreaHoldsOnlySeries()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);
            int[] games = { 10, 20, 30 };
            double[] randomScores = { 0.95, 0.98, 1.0 };
            double[] greedyScores = { 0.96, 0.99, 0.97 };
            Point[] randomPoints = MapAll(plot, games, randomScores);
            Point[] greedyPoints = MapAll(plot, games, greedyScores);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, games, randomScores, greedyScores);

                // Assert
                int background = LearningCurveChart.BackgroundColor.ToArgb();
                for (int x = plot.Left + 1; x < plot.Right; x++)
                {
                    for (int y = plot.Top; y < plot.Bottom; y++)
                    {
                        if (IsNearSeries(x, y, randomPoints) || IsNearSeries(x, y, greedyPoints))
                        {
                            continue;
                        }

                        Assert.AreEqual(background, bitmap.GetPixel(x, y).ToArgb(), "Plot area at (" + x + ", " + y + ")");
                    }
                }
            }
        }

        // D09: The legend is drawn in the strip above the plot area: away from the markers the strip holds pixels
        // of RandomColor and of GreedyColor.
        [TestMethod]
        public void Draw_ScoresNearOne_LegendAbovePlotArea()
        {
            // Arrange
            var bounds = new Rectangle(0, 0, 400, 250);
            Rectangle plot = LearningCurveChart.GetPlotArea(bounds);
            int[] games = { 10, 20, 30 };
            double[] randomScores = { 0.95, 0.98, 1.0 };
            double[] greedyScores = { 0.96, 0.99, 0.97 };
            Point[] randomPoints = MapAll(plot, games, randomScores);
            Point[] greedyPoints = MapAll(plot, games, greedyScores);

            using (var bitmap = new Bitmap(400, 250))
            {
                // Act
                DrawChart(bitmap, bounds, games, randomScores, greedyScores);

                // Assert
                bool random = false;
                bool greedy = false;
                for (int x = bounds.Left; x < bounds.Right; x++)
                {
                    for (int y = bounds.Top; y < plot.Top; y++)
                    {
                        if (IsNearSeries(x, y, randomPoints) || IsNearSeries(x, y, greedyPoints))
                        {
                            continue;
                        }

                        int color = bitmap.GetPixel(x, y).ToArgb();
                        random |= color == LearningCurveChart.RandomColor.ToArgb();
                        greedy |= color == LearningCurveChart.GreedyColor.ToArgb();
                    }
                }

                Assert.IsTrue(random, "RandomColor in the legend strip");
                Assert.IsTrue(greedy, "GreedyColor in the legend strip");
            }
        }

        // D08: A null graphics is rejected with ArgumentNullException.
        [TestMethod]
        public void Draw_NullGraphics_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => LearningCurveChart.Draw(null, new Rectangle(0, 0, 400, 250), ThreeGames, ThreeRandomScores, ThreeGreedyScores));
        }

        // D08: Null games, random scores or greedy scores are rejected with ArgumentNullException.
        [TestMethod]
        public void Draw_NullArrays_ThrowArgumentNullException()
        {
            // Arrange

            // Act & Assert
            AssertDrawThrows<ArgumentNullException>(null, ThreeRandomScores, ThreeGreedyScores);
            AssertDrawThrows<ArgumentNullException>(ThreeGames, null, ThreeGreedyScores);
            AssertDrawThrows<ArgumentNullException>(ThreeGames, ThreeRandomScores, null);
        }

        // D08: Arrays of different lengths are rejected with ArgumentException.
        [TestMethod]
        public void Draw_DifferentLengths_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertDrawThrows<ArgumentException>(new[] { 1, 2 }, new[] { 0.5, 0.5 }, new[] { 0.5 });
            AssertDrawThrows<ArgumentException>(new[] { 1, 2 }, new[] { 0.5 }, new[] { 0.5, 0.5 });
            AssertDrawThrows<ArgumentException>(new[] { 1 }, new[] { 0.5, 0.5 }, new[] { 0.5, 0.5 });
        }

        // D08: Game number 0, a repeated number and a decreasing number are rejected with ArgumentException.
        [TestMethod]
        public void Draw_WrongGameNumbers_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            AssertDrawThrows<ArgumentException>(new[] { 0 }, new[] { 0.5 }, new[] { 0.5 });
            AssertDrawThrows<ArgumentException>(new[] { 5, 5 }, new[] { 0.5, 0.5 }, new[] { 0.5, 0.5 });
            AssertDrawThrows<ArgumentException>(new[] { 5, 3 }, new[] { 0.5, 0.5 }, new[] { 0.5, 0.5 });
        }

        // D08: Scores -0.1, 1.1 and NaN in either series are rejected with ArgumentOutOfRangeException.
        [TestMethod]
        public void Draw_ScoresOutside_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            int[] games = { 1, 2 };

            // Act & Assert
            foreach (double score in new[] { -0.1, 1.1, double.NaN })
            {
                AssertDrawThrows<ArgumentOutOfRangeException>(games, new[] { 0.5, score }, new[] { 0.5, 0.5 });
                AssertDrawThrows<ArgumentOutOfRangeException>(games, new[] { 0.5, 0.5 }, new[] { score, 0.5 });
            }
        }

        // D08: Bounds 59 x 65 and 60 x 64 are rejected with ArgumentException.
        [TestMethod]
        public void Draw_TooSmallBounds_ThrowsArgumentException()
        {
            // Arrange
            using (var bitmap = new Bitmap(100, 100))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Act & Assert
                Assert.ThrowsException<ArgumentException>(
                    () => LearningCurveChart.Draw(graphics, new Rectangle(0, 0, 59, 65), ThreeGames, ThreeRandomScores, ThreeGreedyScores));
                Assert.ThrowsException<ArgumentException>(
                    () => LearningCurveChart.Draw(graphics, new Rectangle(0, 0, 60, 64), ThreeGames, ThreeRandomScores, ThreeGreedyScores));
            }
        }

        // Draws the chart into the bitmap through Graphics.FromImage.
        private static void DrawChart(Bitmap bitmap, Rectangle bounds, int[] games, double[] randomScores, double[] greedyScores)
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                LearningCurveChart.Draw(graphics, bounds, games, randomScores, greedyScores);
            }
        }

        // Maps every point of a series on the plot area; the last game is the maximum.
        private static Point[] MapAll(Rectangle plot, int[] games, double[] scores)
        {
            var points = new Point[games.Length];
            for (int index = 0; index < games.Length; index++)
            {
                points[index] = LearningCurveChart.Map(plot, games[games.Length - 1], games[index], scores[index]);
            }

            return points;
        }

        // True when the pixel lies within 4 of a marker centre or of a segment of the series.
        private static bool IsNearSeries(int x, int y, Point[] points)
        {
            const double Radius = 4.0;
            for (int index = 0; index < points.Length; index++)
            {
                Point start = points[index];
                Point end = index + 1 < points.Length ? points[index + 1] : start;
                double dx = end.X - start.X;
                double dy = end.Y - start.Y;
                double length = dx * dx + dy * dy;
                double t = length == 0.0 ? 0.0 : Math.Max(0.0, Math.Min(1.0, ((x - start.X) * dx + (y - start.Y) * dy) / length));
                double distanceX = x - (start.X + t * dx);
                double distanceY = y - (start.Y + t * dy);
                if (distanceX * distanceX + distanceY * distanceY <= Radius * Radius)
                {
                    return true;
                }
            }

            return false;
        }

        // Asserts that Draw into a 400 x 250 bitmap throws exactly the given exception.
        private static void AssertDrawThrows<T>(int[] games, double[] randomScores, double[] greedyScores)
            where T : Exception
        {
            using (var bitmap = new Bitmap(400, 250))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                Assert.ThrowsException<T>(() => LearningCurveChart.Draw(graphics, new Rectangle(0, 0, 400, 250), games, randomScores, greedyScores));
            }
        }

        // Asserts that the pixel has exactly the expected colour.
        private static void AssertPixel(Color expected, Bitmap bitmap, Point point, string message)
        {
            Assert.AreEqual(expected.ToArgb(), bitmap.GetPixel(point.X, point.Y).ToArgb(), message + " at " + point);
        }
    }
}
