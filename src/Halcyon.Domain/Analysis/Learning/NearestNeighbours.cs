using System.Globalization;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>The verdict of a nearest-neighbour vote.</summary>
/// <param name="Label">The winning label.</param>
/// <param name="Votes">Each label that got a vote with its count, most votes first.</param>
internal sealed record NeighbourVerdict(string Label, IReadOnlyList<(string Label, int Votes)> Votes);

/// <summary>A k-nearest-neighbours classifier over labelled points on a plane: a new point takes the label most common among the k training points closest to it. There is no training step; the examples are the model.</summary>
internal sealed class NearestNeighbours
{
    /// <summary>The most training points (leave-one-out checking costs the square of this).</summary>
    public const int MostPoints = 5000;

    private readonly (double X, double Y, string Label)[] points;

    private NearestNeighbours((double X, double Y, string Label)[] points) => this.points = points;

    /// <summary>Gets the number of training points.</summary>
    public int Count => points.Length;

    /// <summary>Reads training points, one <c>x y label</c> per line (commas allowed; <c>#</c> starts a comment).</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The classifier.</returns>
    /// <exception cref="FormatException">A line is not <c>x y label</c>, or there are too few or too many points.</exception>
    public static NearestNeighbours Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var points = new List<(double, double, string)>();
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

            points.Add((x, y, words[2]));
        }

        if (points.Count < 2 || points.Count > MostPoints)
        {
            throw new FormatException($"Give 2 to {MostPoints} labelled points, not {points.Count}.");
        }

        return new NearestNeighbours([.. points]);
    }

    /// <summary>Classifies a point.</summary>
    /// <param name="x">Its x coordinate.</param>
    /// <param name="y">Its y coordinate.</param>
    /// <param name="k">How many neighbours vote, from 1 to the number of points.</param>
    /// <returns>The winner and the vote. A tie goes to the tied label whose voters are nearest in total.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k" /> is out of range.</exception>
    public NeighbourVerdict Classify(double x, double y, int k)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(k, points.Length);
        return Vote(Enumerable.Range(0, points.Length), x, y, k);
    }

    /// <summary>Measures how often each training point is labelled correctly by the others, which is an honest estimate because a point never votes for itself.</summary>
    /// <param name="k">The neighbour count, from 1 to one less than the number of points.</param>
    /// <returns>The share labelled correctly, from 0 to 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k" /> is out of range.</exception>
    public double LeaveOneOutAccuracy(int k)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(k, points.Length - 1);
        var right = 0;
        for (var i = 0; i < points.Length; i++)
        {
            var others = Enumerable.Range(0, points.Length).Where(j => j != i);
            if (Vote(others, points[i].X, points[i].Y, k).Label == points[i].Label)
            {
                right++;
            }
        }

        return right / (double)points.Length;
    }

    /// <summary>Finds the neighbour count that does best in leave-one-out checking.</summary>
    /// <param name="most">The largest count to try; capped at one less than the number of points.</param>
    /// <returns>The best count (the smallest on a tie) and its accuracy.</returns>
    public (int K, double Accuracy) BestK(int most)
    {
        var best = (K: 1, Accuracy: -1.0);
        for (var k = 1; k <= Math.Min(most, points.Length - 1); k++)
        {
            var accuracy = LeaveOneOutAccuracy(k);
            if (accuracy > best.Accuracy)
            {
                best = (k, accuracy);
            }
        }

        return best;
    }

    private NeighbourVerdict Vote(IEnumerable<int> candidates, double x, double y, int k)
    {
        var nearest = candidates
            .Select(i => (Label: points[i].Label, Distance: Math.Sqrt(((points[i].X - x) * (points[i].X - x)) + ((points[i].Y - y) * (points[i].Y - y)))))
            .OrderBy(n => n.Distance)
            .Take(k)
            .ToList();
        var votes = nearest
            .GroupBy(n => n.Label)
            .Select(g => (Label: g.Key, Votes: g.Count(), Total: g.Sum(n => n.Distance)))
            .OrderByDescending(v => v.Votes)
            .ThenBy(v => v.Total)
            .ToList();
        return new NeighbourVerdict(votes[0].Label, votes.Select(v => (v.Label, v.Votes)).ToList());
    }
}
