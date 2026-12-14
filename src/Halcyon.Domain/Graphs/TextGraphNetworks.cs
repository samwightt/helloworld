namespace Halcyon.Domain.Graphs;

internal sealed partial class TextGraph
{
    /// <summary>Finds a minimum spanning forest with Kruskal's algorithm, treating every edge as undirected.</summary>
    /// <returns>The chosen edges cheapest first (ties keep the order of appearance), with their total weight. A graph with several components gets one tree per component.</returns>
    public (IReadOnlyList<(string A, string B, double Weight)> Edges, double Total) MinimumSpanningForest()
    {
        var parent = _nodes.ToDictionary(node => node, node => node);
        string Find(string node) => parent[node] == node ? node : parent[node] = Find(parent[node]);
        var chosen = new List<(string, string, double)>();
        foreach (var (from, to, weight) in Edges().Select((edge, order) => (edge, order)).OrderBy(pair => pair.edge.Weight).ThenBy(pair => pair.order).Select(pair => pair.edge))
        {
            var (a, b) = (Find(from), Find(to));
            if (a != b)
            {
                parent[a] = b;
                chosen.Add((from, to, weight));
            }
        }

        return (chosen, chosen.Sum(edge => edge.Item3));
    }

    /// <summary>Finds the maximum flow from one node to another with Edmonds-Karp, reading each edge's weight as its capacity.</summary>
    /// <param name="source">The node the flow starts at.</param>
    /// <param name="sink">The node the flow ends at.</param>
    /// <returns>The total flow, and the edges that carry some of it with the flow and capacity of each (parallel edges are added together).</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">A node is not in the graph, or the two are the same node.</exception>
    public (double Flow, IReadOnlyList<(string From, string To, double Carried, double Capacity)> Edges) MaximumFlow(string source, string sink)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(sink);
        foreach (var node in new[] { source, sink })
        {
            if (!_outgoing.ContainsKey(node))
            {
                throw new ArgumentException($"There is no node '{node}' in the graph.");
            }
        }

        if (source == sink)
        {
            throw new ArgumentException("The source and the sink must be different nodes.");
        }

        var capacity = new Dictionary<(string, string), double>();
        foreach (var (from, to, weight) in Edges().Where(edge => edge.From != edge.To))
        {
            capacity[(from, to)] = capacity.GetValueOrDefault((from, to)) + weight;
        }

        var residual = new Dictionary<(string, string), double>(capacity);
        var neighbours = _nodes.ToDictionary(node => node, _ => new List<string>());
        foreach (var (from, to) in capacity.Keys)
        {
            neighbours[from].Add(to);
            neighbours[to].Add(from);
        }

        var total = 0.0;
        while (true)
        {
            var came = new Dictionary<string, string> { [source] = source };
            var queue = new Queue<string>([source]);
            while (queue.Count > 0 && !came.ContainsKey(sink))
            {
                var node = queue.Dequeue();
                foreach (var next in neighbours[node].Where(next => !came.ContainsKey(next) && residual.GetValueOrDefault((node, next)) > 1e-12))
                {
                    came[next] = node;
                    queue.Enqueue(next);
                }
            }

            if (!came.ContainsKey(sink))
            {
                break;
            }

            var push = double.MaxValue;
            for (var node = sink; node != source; node = came[node])
            {
                push = Math.Min(push, residual[(came[node], node)]);
            }

            for (var node = sink; node != source; node = came[node])
            {
                residual[(came[node], node)] -= push;
                residual[(node, came[node])] = residual.GetValueOrDefault((node, came[node])) + push;
            }

            total += push;
        }

        var carrying = capacity
            .Select(pair => (pair.Key.Item1, pair.Key.Item2, Carried: pair.Value - residual[pair.Key], Capacity: pair.Value))
            .Where(edge => edge.Carried > 1e-12)
            .ToList();
        return (total, carrying);
    }
}
