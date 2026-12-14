using System.Globalization;
using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>One k-means clustering of two-dimensional points.</summary>
/// <param name="Assignments">The cluster index of each input point.</param>
/// <param name="Centroids">The centre of each cluster.</param>
/// <param name="Sizes">The number of points in each cluster.</param>
/// <param name="SumOfSquares">The total squared distance of the points from their centres; smaller is tighter.</param>
/// <param name="Iterations">The rounds of reassignment it took to settle.</param>
internal sealed record KMeansResult(IReadOnlyList<int> Assignments, IReadOnlyList<(double X, double Y)> Centroids, IReadOnlyList<int> Sizes, double SumOfSquares, int Iterations);

/// <summary>Lloyd's k-means clustering with k-means++ seeding, plus the "elbow" curve of tightness against k.</summary>
internal static class KMeansClustering
{
    /// <summary>The most clusters, so each has its own digit on the plot.</summary>
    public const int MostClusters = 9;

    /// <summary>The most points accepted.</summary>
    public const int MostPoints = 20_000;

    private const int MostIterations = 200;

    /// <summary>Groups points around k centres.</summary>
    /// <param name="points">The points.</param>
    /// <param name="k">The number of clusters, from 1 to <see cref="MostClusters" /> and not more than the points.</param>
    /// <param name="random">The source of randomness for the starting centres.</param>
    /// <returns>The clustering.</returns>
    /// <exception cref="ArgumentException">There are too many points, or fewer points than clusters.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k" /> is out of range.</exception>
    public static KMeansResult Cluster(IReadOnlyList<(double X, double Y)> points, int k, Random random)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(k, MostClusters);
        if (points.Count > MostPoints)
        {
            throw new ArgumentException($"At most {MostPoints} points can be clustered.", nameof(points));
        }

        if (points.Count < k)
        {
            throw new ArgumentException($"There are only {points.Count} points, too few for {k} clusters.", nameof(points));
        }

        var centroids = Seed(points, k, random);
        var assignments = new int[points.Count];
        Array.Fill(assignments, -1);
        var iterations = 0;
        for (var changed = true; changed && iterations < MostIterations; iterations++)
        {
            changed = false;
            for (var i = 0; i < points.Count; i++)
            {
                var nearest = Nearest(points[i], centroids);
                if (nearest != assignments[i])
                {
                    assignments[i] = nearest;
                    changed = true;
                }
            }

            centroids = Recentre(points, assignments, centroids);
        }

        var sizes = new int[k];
        double sum = 0;
        for (var i = 0; i < points.Count; i++)
        {
            sizes[assignments[i]]++;
            sum += Distance(points[i], centroids[assignments[i]]);
        }

        return new KMeansResult(assignments, centroids, sizes, sum, iterations);
    }

    /// <summary>Clusters with every k from 1 up, to show where adding clusters stops paying off.</summary>
    /// <param name="points">The points.</param>
    /// <param name="mostK">The largest k to try; not more than <see cref="MostClusters" /> or the points.</param>
    /// <param name="seed">The seed, shared by every k.</param>
    /// <returns>The sum of squares for k = 1, 2, and so on.</returns>
    /// <exception cref="ArgumentException">There are too few points.</exception>
    public static IReadOnlyList<double> Elbow(IReadOnlyList<(double X, double Y)> points, int mostK, int seed) =>
        [.. Enumerable.Range(1, mostK).Select(k => Cluster(points, k, new Random(seed)).SumOfSquares)];

    /// <summary>Draws the points as their cluster's digit, with each centre as <c>X</c>.</summary>
    /// <param name="points">The points that were clustered.</param>
    /// <param name="result">The clustering.</param>
    /// <param name="width">The columns, from 10 to 200.</param>
    /// <param name="height">The rows, from 10 to 200.</param>
    /// <returns>The grid lines followed by one line per cluster with its size and centre.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A side is out of range.</exception>
    public static IReadOnlyList<string> Render(IReadOnlyList<(double X, double Y)> points, KMeansResult result, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(result);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, FunctionPlot.MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, FunctionPlot.MostSide);
        var (left, right) = Pad(points.Min(p => p.X), points.Max(p => p.X));
        var (bottom, top) = Pad(points.Min(p => p.Y), points.Max(p => p.Y));
        var canvas = new PlotCanvas(width, height, left, right, bottom, top);
        for (var i = 0; i < points.Count; i++)
        {
            canvas.Put(points[i].X, points[i].Y, (char)('1' + result.Assignments[i]));
        }

        foreach (var (x, y) in result.Centroids)
        {
            canvas.Put(x, y, 'X');
        }

        var lines = canvas.Lines().ToList();
        for (var c = 0; c < result.Centroids.Count; c++)
        {
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"{c + 1}: {result.Sizes[c]} points around ({result.Centroids[c].X:0.###}, {result.Centroids[c].Y:0.###})"));
        }

        return lines;
    }

    private static List<(double X, double Y)> Seed(IReadOnlyList<(double X, double Y)> points, int k, Random random)
    {
        var centres = new List<(double X, double Y)> { points[random.Next(points.Count)] };
        while (centres.Count < k)
        {
            var distances = points.Select(point => centres.Min(centre => Distance(point, centre))).ToArray();
            var total = distances.Sum();
            if (total <= 0)
            {
                centres.Add(points[random.Next(points.Count)]);
                continue;
            }

            var target = random.NextDouble() * total;
            var index = 0;
            for (double running = distances[0]; running < target && index < distances.Length - 1; running += distances[++index])
            {
            }

            centres.Add(points[index]);
        }

        return centres;
    }

    private static List<(double X, double Y)> Recentre(IReadOnlyList<(double X, double Y)> points, int[] assignments, List<(double X, double Y)> old)
    {
        var sums = new (double X, double Y, int Count)[old.Count];
        for (var i = 0; i < points.Count; i++)
        {
            var s = sums[assignments[i]];
            sums[assignments[i]] = (s.X + points[i].X, s.Y + points[i].Y, s.Count + 1);
        }

        return [.. sums.Select((s, c) => s.Count == 0 ? old[c] : (s.X / s.Count, s.Y / s.Count))];
    }

    private static int Nearest((double X, double Y) point, IReadOnlyList<(double X, double Y)> centres)
    {
        var best = 0;
        for (var c = 1; c < centres.Count; c++)
        {
            if (Distance(point, centres[c]) < Distance(point, centres[best]))
            {
                best = c;
            }
        }

        return best;
    }

    private static double Distance((double X, double Y) a, (double X, double Y) b) => ((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y));

    private static (double Low, double High) Pad(double low, double high) => low < high ? (low, high) : (low - 1, high + 1);
}
