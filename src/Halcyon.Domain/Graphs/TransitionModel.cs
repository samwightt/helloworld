namespace Halcyon.Domain.Graphs;

/// <summary>A Markov chain over the nodes of a <see cref="TextGraph" />: from each node the walker moves to a neighbour with a chance proportional to the edge weight.</summary>
internal sealed class TransitionModel
{
    /// <summary>The most steps a distribution can be advanced.</summary>
    public const int MostSteps = 1_000_000;

    /// <summary>The longest random walk.</summary>
    public const int MostWalk = 10_000;

    private readonly double[,] matrix;

    private TransitionModel(IReadOnlyList<string> nodes, double[,] matrix)
    {
        Nodes = nodes;
        this.matrix = matrix;
    }

    /// <summary>Gets the nodes, in the order they appear in the graph.</summary>
    public IReadOnlyList<string> Nodes { get; }

    /// <summary>Builds the chain a graph describes.</summary>
    /// <param name="graph">The graph; its weights are the relative chances of each move.</param>
    /// <returns>The chain.</returns>
    /// <exception cref="ArgumentException">The graph has no nodes.</exception>
    public static TransitionModel From(TextGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        return graph.Nodes.Count == 0 ? throw new ArgumentException("The graph has no nodes.", nameof(graph)) : new TransitionModel(graph.Nodes, graph.TransitionMatrix());
    }

    /// <summary>Gets the nodes that can never be left.</summary>
    /// <returns>Every node whose only move is to itself.</returns>
    public IReadOnlyList<string> AbsorbingNodes() => [.. Nodes.Where((_, i) => matrix[i, i] >= 1 - 1e-12)];

    /// <summary>Spreads a walker that starts on one node over the nodes after some moves.</summary>
    /// <param name="start">The starting node.</param>
    /// <param name="steps">The moves to make, from 0 to <see cref="MostSteps" />.</param>
    /// <returns>The chance of being on each node, in node order; they add up to 1.</returns>
    /// <exception cref="ArgumentException"><paramref name="start" /> is not a node.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps" /> is out of range.</exception>
    public double[] After(string start, int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        var at = Nodes.ToList().IndexOf(start);
        if (at < 0)
        {
            throw new ArgumentException($"There is no node '{start}' in the graph.", nameof(start));
        }

        var distribution = new double[Nodes.Count];
        distribution[at] = 1;
        for (var step = 0; step < steps; step++)
        {
            distribution = Advance(distribution);
        }

        return distribution;
    }

    /// <summary>Finds the long-run share of time spent on each node, starting from an even spread.</summary>
    /// <returns>The shares, in node order; they add up to 1. A chain with several closed groups settles into one that depends on the even start. A lazy version of the chain (staying put half the time) is iterated so that cycles still converge; it has the same long-run shares.</returns>
    public double[] Stationary()
    {
        var count = Nodes.Count;
        var distribution = Enumerable.Repeat(1.0 / count, count).ToArray();
        for (var round = 0; round < 100_000; round++)
        {
            var advanced = Advance(distribution);
            var next = distribution.Select((value, i) => (value + advanced[i]) / 2).ToArray();
            var change = next.Select((value, i) => Math.Abs(value - distribution[i])).Sum();
            distribution = next;
            if (change < 1e-13)
            {
                break;
            }
        }

        return distribution;
    }

    /// <summary>Takes a random walk.</summary>
    /// <param name="start">The starting node.</param>
    /// <param name="length">The number of moves, from 0 to <see cref="MostWalk" />.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The nodes visited, starting with <paramref name="start" />.</returns>
    /// <exception cref="ArgumentException"><paramref name="start" /> is not a node.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length" /> is out of range.</exception>
    public IReadOnlyList<string> Walk(string start, int length, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MostWalk);
        ArgumentNullException.ThrowIfNull(random);
        var at = Nodes.ToList().IndexOf(start);
        if (at < 0)
        {
            throw new ArgumentException($"There is no node '{start}' in the graph.", nameof(start));
        }

        var path = new List<string> { start };
        for (var step = 0; step < length; step++)
        {
            var roll = random.NextDouble();
            var next = at;
            for (var to = 0; to < Nodes.Count; to++)
            {
                roll -= matrix[at, to];
                if (roll < 0)
                {
                    next = to;
                    break;
                }
            }

            at = next;
            path.Add(Nodes[at]);
        }

        return path;
    }

    private double[] Advance(double[] distribution)
    {
        var next = new double[distribution.Length];
        for (var from = 0; from < distribution.Length; from++)
        {
            if (distribution[from] == 0)
            {
                continue;
            }

            for (var to = 0; to < next.Length; to++)
            {
                next[to] += distribution[from] * matrix[from, to];
            }
        }

        return next;
    }
}
