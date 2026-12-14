using System.Globalization;
using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>The outcome of density-based clustering.</summary>
/// <param name="Assignments">For each point, its cluster number from 0, or <see cref="DensityClustering.Noise" />.</param>
/// <param name="Sizes">The number of points in each cluster.</param>
/// <param name="NoiseCount">How many points belong to no cluster.</param>
internal sealed record DensityResult(IReadOnlyList<int> Assignments, IReadOnlyList<int> Sizes, int NoiseCount);

/// <summary>DBSCAN: groups points that are packed closely together and marks the lonely ones as noise. Unlike k-means it needs no cluster count, finds clusters of any shape, and refuses to force outliers into a group.</summary>
internal static class DensityClustering
{
    /// <summary>The assignment of a point that belongs to no cluster.</summary>
    public const int Noise = -1;

    /// <summary>The most points (neighbour search is quadratic).</summary>
    public const int MostPoints = 5000;

    /// <summary>The most clusters that can be drawn with a distinct mark.</summary>
    public const int MostMarks = 35;

    private const string Marks = "123456789abcdefghijklmnopqrstuvwxyz";

    /// <summary>Clusters points.</summary>
    /// <param name="points">The points, from 1 to <see cref="MostPoints" />.</param>
    /// <param name="radius">How close two points must be to be neighbours, positive.</param>
    /// <param name="minimum">How many points (itself included) a point needs within its radius to seed a cluster, at least 1.</param>
    /// <returns>The clusters, numbered in the order they are discovered.</returns>
    /// <exception cref="ArgumentException">There are too few or too many points, or the radius or minimum is out of range.</exception>
    public static DensityResult Cluster(IReadOnlyList<(double X, double Y)> points, double radius, int minimum)
    {
        if (points.Count is < 1 or > MostPoints)
        {
            throw new ArgumentException($"Give 1 to {MostPoints} points, not {points.Count}.");
        }

        if (radius <= 0 || !double.IsFinite(radius))
        {
            throw new ArgumentException("The radius must be positive.");
        }

        if (minimum < 1)
        {
            throw new ArgumentException("The minimum must be at least 1.");
        }

        var assignments = Enumerable.Repeat(Noise - 1, points.Count).ToArray();
        var neighbours = Enumerable.Range(0, points.Count).Select(i => Near(points, i, radius)).ToArray();
        var cluster = 0;
        for (var i = 0; i < points.Count; i++)
        {
            if (assignments[i] != Noise - 1)
            {
                continue;
            }

            if (neighbours[i].Count < minimum)
            {
                assignments[i] = Noise;
                continue;
            }

            Grow(assignments, neighbours, i, cluster++, minimum);
        }

        var sizes = Enumerable.Range(0, cluster).Select(c => assignments.Count(a => a == c)).ToList();
        return new DensityResult(assignments, sizes, assignments.Count(a => a == Noise));
    }

    /// <summary>Draws the clusters on a plot, each with its own mark and noise as a dot.</summary>
    /// <param name="points">The clustered points.</param>
    /// <param name="result">The clustering of those points.</param>
    /// <param name="width">The columns, from 10 to 200.</param>
    /// <param name="height">The rows, from 10 to 200.</param>
    /// <returns>The grid lines, then one line per cluster with its size and centre, then the noise count.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A side is out of range.</exception>
    public static IReadOnlyList<string> Render(IReadOnlyList<(double X, double Y)> points, DensityResult result, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, FunctionPlot.MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, FunctionPlot.MostSide);
        var canvas = PlotCanvas.Fitting(points, width, height);
        for (var i = 0; i < points.Count; i++)
        {
            var cluster = result.Assignments[i];
            canvas.Put(points[i].X, points[i].Y, cluster == Noise ? '.' : Marks[Math.Min(cluster, Marks.Length - 1)]);
        }

        var lines = canvas.Lines().ToList();
        for (var c = 0; c < result.Sizes.Count; c++)
        {
            var members = points.Where((_, i) => result.Assignments[i] == c).ToList();
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"{Marks[Math.Min(c, Marks.Length - 1)]}: {result.Sizes[c]} points around ({members.Average(p => p.X):0.###}, {members.Average(p => p.Y):0.###})"));
        }

        lines.Add($". : {result.NoiseCount} noise {(result.NoiseCount == 1 ? "point" : "points")}");
        return lines;
    }

    private static void Grow(int[] assignments, List<int>[] neighbours, int seed, int cluster, int minimum)
    {
        assignments[seed] = cluster;
        var queue = new Queue<int>(neighbours[seed]);
        while (queue.Count > 0)
        {
            var next = queue.Dequeue();
            if (assignments[next] == Noise)
            {
                assignments[next] = cluster;
                continue;
            }

            if (assignments[next] != Noise - 1)
            {
                continue;
            }

            assignments[next] = cluster;
            if (neighbours[next].Count >= minimum)
            {
                foreach (var further in neighbours[next])
                {
                    queue.Enqueue(further);
                }
            }
        }
    }

    private static List<int> Near(IReadOnlyList<(double X, double Y)> points, int index, double radius)
    {
        var near = new List<int>();
        for (var j = 0; j < points.Count; j++)
        {
            var dx = points[j].X - points[index].X;
            var dy = points[j].Y - points[index].Y;
            if ((dx * dx) + (dy * dy) <= radius * radius)
            {
                near.Add(j);
            }
        }

        return near;
    }
}
