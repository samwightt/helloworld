using System.Globalization;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>How a <see cref="LinearClassifier" /> learns.</summary>
internal enum LinearLearner
{
    /// <summary>Logistic regression, fitted by gradient descent on the log loss.</summary>
    Logistic,

    /// <summary>The perceptron, nudged towards every point it gets wrong.</summary>
    Perceptron,
}

/// <summary>A straight line that separates two labelled groups of points in the plane, learned either by logistic regression or by the perceptron rule.</summary>
internal sealed class LinearClassifier
{
    /// <summary>The most points accepted.</summary>
    public const int MostPoints = 20_000;

    private readonly (double X, double Y, int Label)[] points;
    private readonly double meanX;
    private readonly double meanY;
    private readonly double scaleX;
    private readonly double scaleY;
    private readonly double weightX;
    private readonly double weightY;
    private readonly double bias;

    private LinearClassifier(IReadOnlyList<string> labels, (double, double, int)[] points, (double MeanX, double MeanY, double ScaleX, double ScaleY) scaling, (double X, double Y, double Bias) weights, int rounds)
    {
        Labels = labels;
        this.points = points;
        (meanX, meanY, scaleX, scaleY) = scaling;
        (weightX, weightY, bias) = weights;
        Rounds = rounds;
    }

    /// <summary>Gets the two labels: the one that scores below the line first, then the one above it.</summary>
    public IReadOnlyList<string> Labels { get; }

    /// <summary>Gets how many passes over the data the learner made.</summary>
    public int Rounds { get; }

    /// <summary>Gets the fraction of the training points on the correct side of the line, from 0 to 1.</summary>
    public double Accuracy => points.Count(point => Side(point.X, point.Y) == point.Label) / (double)points.Length;

    /// <summary>Reads labelled points and learns a separating line.</summary>
    /// <param name="text">One point per line as <c>x y label</c>; exactly two different labels; blank lines and <c>#</c> comments are skipped.</param>
    /// <param name="learner">The learning rule.</param>
    /// <returns>The classifier.</returns>
    /// <exception cref="FormatException">A line is not <c>x y label</c>, there are not exactly two labels, or there are too many points.</exception>
    public static LinearClassifier Learn(string text, LinearLearner learner)
    {
        ArgumentNullException.ThrowIfNull(text);
        var labels = new List<string>();
        var points = new List<(double, double, int)>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var words = raw.Split('#')[0].Split([' ', '\t', ',', ';', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            if (words.Length != 3
                || !double.TryParse(words[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                || !double.TryParse(words[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
                || !double.IsFinite(x) || !double.IsFinite(y))
            {
                throw new FormatException($"Line {number}: expected 'x y label'.");
            }

            if (!labels.Contains(words[2]))
            {
                labels.Add(words[2]);
            }

            points.Add((x, y, labels.IndexOf(words[2])));
        }

        if (labels.Count != 2)
        {
            throw new FormatException($"Give points of exactly two labels, not {labels.Count}.");
        }

        if (points.Count > MostPoints)
        {
            throw new FormatException($"At most {MostPoints} points are accepted.");
        }

        var array = points.ToArray();
        var mx = array.Average(p => p.Item1);
        var my = array.Average(p => p.Item2);
        var sx = Spread(array.Select(p => p.Item1), mx);
        var sy = Spread(array.Select(p => p.Item2), my);
        var scaled = array.Select(p => ((p.Item1 - mx) / sx, (p.Item2 - my) / sy, p.Item3)).ToArray();
        var (weights, rounds) = learner == LinearLearner.Logistic ? Logistic(scaled) : Perceptron(scaled);
        return new LinearClassifier(labels, array, (mx, my, sx, sy), weights, rounds);
    }

    /// <summary>Tells which side of the line a point is on.</summary>
    /// <param name="x">The x value.</param>
    /// <param name="y">The y value.</param>
    /// <returns>0 for the first label's side, 1 for the second's.</returns>
    public int Side(double x, double y) => (weightX * ((x - meanX) / scaleX)) + (weightY * ((y - meanY) / scaleY)) + bias > 0 ? 1 : 0;

    /// <summary>Describes the line.</summary>
    /// <returns>The boundary as <c>a*x + b*y + c = 0</c> in the original coordinates.</returns>
    public string Equation()
    {
        var a = weightX / scaleX;
        var b = weightY / scaleY;
        var c = bias - (a * meanX) - (b * meanY);
        return string.Create(CultureInfo.InvariantCulture, $"{a:0.###}*x {(b < 0 ? '-' : '+')} {Math.Abs(b):0.###}*y {(c < 0 ? '-' : '+')} {Math.Abs(c):0.###} = 0");
    }

    /// <summary>Draws the picture: each cell shaded by its side of the line, with the points on top.</summary>
    /// <param name="width">The columns, from 10 to 200.</param>
    /// <param name="height">The rows, from 5 to 100.</param>
    /// <returns>One line per row; the first label's side is dotted, the second's blank, and points are <c>o</c> (first label) and <c>x</c> (second).</returns>
    /// <exception cref="ArgumentOutOfRangeException">A size is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 10);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, 200);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 5);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, 100);
        var (left, right) = Pad(points.Min(p => p.X), points.Max(p => p.X));
        var (bottom, top) = Pad(points.Min(p => p.Y), points.Max(p => p.Y));
        var grid = new char[height][];
        for (var row = 0; row < height; row++)
        {
            grid[row] = new char[width];
            var y = top - ((row + 0.5) / height * (top - bottom));
            for (var column = 0; column < width; column++)
            {
                grid[row][column] = Side(left + ((column + 0.5) / width * (right - left)), y) == 0 ? '.' : ' ';
            }
        }

        foreach (var (x, y, label) in points)
        {
            var column = Math.Min(width - 1, (int)((x - left) / (right - left) * width));
            var row = Math.Min(height - 1, (int)((top - y) / (top - bottom) * height));
            grid[row][column] = label == 0 ? 'o' : 'x';
        }

        return [.. grid.Select(row => new string(row).TrimEnd())];
    }

    private static double Spread(IEnumerable<double> values, double mean)
    {
        var deviation = Math.Sqrt(values.Average(value => (value - mean) * (value - mean)));
        return deviation > 0 ? deviation : 1;
    }

    private static (double Low, double High) Pad(double low, double high) => low < high ? (low, high) : (low - 1, high + 1);

    private static ((double X, double Y, double Bias) Weights, int Rounds) Logistic((double X, double Y, int Label)[] data)
    {
        double wx = 0, wy = 0, b = 0;
        const int Epochs = 800;
        for (var epoch = 0; epoch < Epochs; epoch++)
        {
            double gx = 0, gy = 0, gb = 0;
            foreach (var (x, y, label) in data)
            {
                var error = (1 / (1 + Math.Exp(-((wx * x) + (wy * y) + b)))) - label;
                gx += error * x;
                gy += error * y;
                gb += error;
            }

            wx -= 0.5 * gx / data.Length;
            wy -= 0.5 * gy / data.Length;
            b -= 0.5 * gb / data.Length;
        }

        return ((wx, wy, b), Epochs);
    }

    private static ((double X, double Y, double Bias) Weights, int Rounds) Perceptron((double X, double Y, int Label)[] data)
    {
        double wx = 0, wy = 0, b = 0;
        var rounds = 0;
        for (var epoch = 0; epoch < 1000; epoch++)
        {
            rounds++;
            var mistakes = 0;
            foreach (var (x, y, label) in data)
            {
                var predicted = (wx * x) + (wy * y) + b > 0 ? 1 : 0;
                if (predicted != label)
                {
                    var step = label - predicted;
                    wx += step * x;
                    wy += step * y;
                    b += step;
                    mistakes++;
                }
            }

            if (mistakes == 0)
            {
                break;
            }
        }

        return ((wx, wy, b), rounds);
    }
}
