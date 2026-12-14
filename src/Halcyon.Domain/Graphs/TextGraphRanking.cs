using System.Globalization;

namespace Halcyon.Domain.Graphs;

internal sealed partial class TextGraph
{
    /// <summary>Scores each node by PageRank: the long-run chance that a surfer who follows a random outgoing edge (in proportion to its weight), and jumps to a random node with probability one minus the damping, is at that node.</summary>
    /// <param name="damping">The chance of following an edge rather than jumping, from 0 to 1 (exclusive of 1); 0.85 is the classic choice.</param>
    /// <returns>Each node with its score, highest first (ties keep the order of appearance); the scores add up to 1. Nodes with no outgoing edges share their score with everyone.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="damping" /> is outside 0 to 1, or the graph has no nodes.</exception>
    public IReadOnlyList<(string Node, double Score)> PageRank(double damping)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damping);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(damping, 1);
        var count = _nodes.Count;
        ArgumentOutOfRangeException.ThrowIfZero(count);
        var index = _nodes.Select((name, i) => (name, i)).ToDictionary(pair => pair.name, pair => pair.i);
        var rank = Enumerable.Repeat(1.0 / count, count).ToArray();
        for (var round = 0; round < 500; round++)
        {
            var next = new double[count];
            var dangling = 0.0;
            for (var i = 0; i < count; i++)
            {
                var edges = _outgoing.TryGetValue(_nodes[i], out var found) ? found : [];
                var total = edges.Sum(edge => edge.Weight);
                if (total <= 0)
                {
                    dangling += rank[i];
                    continue;
                }

                foreach (var (to, weight) in edges)
                {
                    next[index[to]] += rank[i] * weight / total;
                }
            }

            var change = 0.0;
            for (var i = 0; i < count; i++)
            {
                next[i] = ((1 - damping) / count) + (damping * (next[i] + (dangling / count)));
                change += Math.Abs(next[i] - rank[i]);
            }

            rank = next;
            if (change < 1e-12)
            {
                break;
            }
        }

        return [.. _nodes.Select((name, i) => (name, rank[i])).OrderByDescending(pair => pair.Item2)];
    }

    /// <summary>Describes the PageRank of every node.</summary>
    /// <param name="damping">The damping, as for <see cref="PageRank" />.</param>
    /// <returns>One line per node, highest first: a four-decimal score, two spaces and the name.</returns>
    public IReadOnlyList<string> RankReport(double damping) =>
        [.. PageRank(damping).Select(rank => string.Create(CultureInfo.InvariantCulture, $"{rank.Score:0.0000}  {rank.Node}"))];
}
