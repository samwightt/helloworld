using System.Globalization;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Graphs;

/// <summary>A graph written as text: one edge per line as <c>A -&gt; B</c> (directed) or <c>A -- B</c> (both ways), optionally weighted as <c>A -&gt; B : 2.5</c>; a line holding just a name declares a node on its own.</summary>
internal sealed partial class TextGraph
{
    private readonly List<string> _nodes = [];
    private readonly Dictionary<string, List<(string To, double Weight)>> _outgoing = [];

    private TextGraph()
    {
    }

    /// <summary>Gets the nodes in the order they first appear in the text.</summary>
    public IReadOnlyList<string> Nodes => _nodes;

    /// <summary>Reads a graph.</summary>
    /// <param name="text">The graph; blank lines and lines starting with <c>#</c> are ignored.</param>
    /// <returns>The graph.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A line is an edge with a missing name or a bad or negative weight.</exception>
    public static TextGraph Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var graph = new TextGraph();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (!line.Contains("->") && !line.Contains("--"))
            {
                graph.Add(line);
                continue;
            }

            var match = EdgePattern().Match(line);
            if (!match.Success)
            {
                throw new FormatException($"Line {number}: '{line}' is not an edge such as A -> B or A -- B : 3.");
            }

            var weight = 1.0;
            if (match.Groups[4].Success && (!double.TryParse(match.Groups[4].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out weight) || weight < 0 || !double.IsFinite(weight)))
            {
                throw new FormatException($"Line {number}: the weight '{match.Groups[4].Value}' must be a number that is not negative.");
            }

            graph.AddEdge(match.Groups[1].Value, match.Groups[3].Value, weight, both: match.Groups[2].Value == "--");
        }

        return graph;
    }

    /// <summary>Orders the nodes so every edge points forwards (a dependency order).</summary>
    /// <returns>The nodes; among those free to go first, earlier-appearing ones come first. Undirected edges count as edges in both directions, so any of them forms a cycle.</returns>
    /// <exception cref="InvalidOperationException">The graph has a cycle; the message shows one.</exception>
    public IReadOnlyList<string> TopologicalOrder()
    {
        var waiting = _nodes.ToDictionary(node => node, _ => 0);
        foreach (var (_, to, _) in Edges())
        {
            waiting[to]++;
        }

        var order = new List<string>();
        var ready = new SortedSet<(int Index, string Node)>(_nodes.Where(node => waiting[node] == 0).Select(node => (_nodes.IndexOf(node), node)));
        while (ready.Count > 0)
        {
            var (_, node) = ready.Min;
            ready.Remove(ready.Min);
            order.Add(node);
            foreach (var (next, _) in _outgoing[node])
            {
                if (--waiting[next] == 0)
                {
                    ready.Add((_nodes.IndexOf(next), next));
                }
            }
        }

        return order.Count == _nodes.Count ? order : throw new InvalidOperationException($"The graph has a cycle: {string.Join(" -> ", FindCycle(order))}.");
    }

    /// <summary>Finds the cheapest route between two nodes.</summary>
    /// <param name="from">The start node.</param>
    /// <param name="to">The end node.</param>
    /// <param name="undirected"><see langword="true" /> to ignore edge direction.</param>
    /// <returns>The nodes along the route and its total weight, or <see langword="null" /> when there is no route. Ties go to the route found first, which prefers earlier-appearing nodes.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">A node is not in the graph.</exception>
    public (IReadOnlyList<string> Route, double Cost)? ShortestPath(string from, string to, bool undirected)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        foreach (var node in new[] { from, to })
        {
            if (!_outgoing.ContainsKey(node))
            {
                throw new ArgumentException($"There is no node '{node}' in the graph.");
            }
        }

        var neighbours = undirected ? Symmetric() : _outgoing;
        var best = new Dictionary<string, double> { [from] = 0 };
        var parent = new Dictionary<string, string>();
        var queue = new PriorityQueue<string, (double Cost, int Index)>();
        queue.Enqueue(from, (0, _nodes.IndexOf(from)));
        var done = new HashSet<string>();
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (!done.Add(node))
            {
                continue;
            }

            foreach (var (next, weight) in neighbours[node])
            {
                var cost = best[node] + weight;
                if (!best.TryGetValue(next, out var known) || cost < known)
                {
                    best[next] = cost;
                    parent[next] = node;
                    queue.Enqueue(next, (cost, _nodes.IndexOf(next)));
                }
            }
        }

        if (!best.ContainsKey(to))
        {
            return null;
        }

        var route = new List<string> { to };
        while (route[^1] != from)
        {
            route.Add(parent[route[^1]]);
        }

        route.Reverse();
        return (route, best[to]);
    }

    /// <summary>Groups the nodes that are connected to each other, ignoring edge direction.</summary>
    /// <returns>The groups in order of their earliest node; nodes within a group are in order of appearance.</returns>
    public IReadOnlyList<IReadOnlyList<string>> Components()
    {
        var neighbours = Symmetric();
        var seen = new HashSet<string>();
        var groups = new List<IReadOnlyList<string>>();
        foreach (var start in _nodes.Where(seen.Add))
        {
            var group = new List<string> { start };
            for (var index = 0; index < group.Count; index++)
            {
                foreach (var (next, _) in neighbours[group[index]])
                {
                    if (seen.Add(next))
                    {
                        group.Add(next);
                    }
                }
            }

            groups.Add(group.OrderBy(node => _nodes.IndexOf(node)).ToArray());
        }

        return groups;
    }

    /// <summary>The most search steps <see cref="Coloring" /> will take before giving up.</summary>
    public const int ColoringStepLimit = 2_000_000;

    /// <summary>Colours the nodes with the fewest colours so that no edge joins two nodes of the same colour (edge direction and weights are ignored). The search tries 1, 2, 3, ... colours, always colouring the most constrained node next.</summary>
    /// <returns>The nodes of each colour, colours in order and nodes in order of appearance; its length is the chromatic number.</returns>
    /// <exception cref="InvalidOperationException">A node has an edge to itself, or the search exceeded <see cref="ColoringStepLimit" /> steps.</exception>
    public IReadOnlyList<IReadOnlyList<string>> Coloring()
    {
        var neighbours = Symmetric();
        if (_nodes.Any(node => neighbours[node].Any(edge => edge.To == node)))
        {
            throw new InvalidOperationException("A node joined to itself cannot be coloured.");
        }

        var index = _nodes.Select((node, position) => (node, position)).ToDictionary(pair => pair.node, pair => pair.position);
        var adjacent = _nodes.Select(node => neighbours[node].Select(edge => index[edge.To]).Distinct().ToArray()).ToArray();
        var steps = 0;
        for (var colors = _nodes.Count == 0 ? 0 : 1; colors <= _nodes.Count; colors++)
        {
            var assigned = Enumerable.Repeat(-1, _nodes.Count).ToArray();
            if (Paint(adjacent, assigned, colors, ref steps))
            {
                return [.. Enumerable.Range(0, colors).Select(color => (IReadOnlyList<string>)[.. _nodes.Where((_, position) => assigned[position] == color)])];
            }
        }

        return [];
    }

    private static bool Paint(int[][] adjacent, int[] assigned, int colors, ref int steps)
    {
        if (++steps > ColoringStepLimit)
        {
            throw new InvalidOperationException($"No colouring was settled within {ColoringStepLimit} search steps.");
        }

        var next = -1;
        var fewest = int.MaxValue;
        var most = -1;
        for (var node = 0; node < assigned.Length; node++)
        {
            if (assigned[node] >= 0)
            {
                continue;
            }

            var usable = Enumerable.Range(0, colors).Count(color => adjacent[node].All(other => assigned[other] != color));
            var degree = adjacent[node].Length;
            if (usable < fewest || usable == fewest && degree > most)
            {
                (next, fewest, most) = (node, usable, degree);
            }
        }

        if (next < 0)
        {
            return true;
        }

        var highest = assigned.Max();
        for (var color = 0; color < colors && color <= highest + 1; color++)
        {
            if (adjacent[next].All(other => assigned[other] != color))
            {
                assigned[next] = color;
                if (Paint(adjacent, assigned, colors, ref steps))
                {
                    return true;
                }

                assigned[next] = -1;
            }
        }

        return false;
    }

    private IEnumerable<(string From, string To, double Weight)> Edges() =>
        _outgoing.SelectMany(pair => pair.Value.Select(edge => (pair.Key, edge.To, edge.Weight)));

    private Dictionary<string, List<(string To, double Weight)>> Symmetric()
    {
        var both = _nodes.ToDictionary(node => node, node => _outgoing[node].ToList());
        foreach (var (from, to, weight) in Edges())
        {
            both[to].Add((from, weight));
        }

        return both;
    }

    private IEnumerable<string> FindCycle(List<string> sorted)
    {
        var stuck = _nodes.Except(sorted).ToHashSet();
        var current = stuck.OrderBy(node => _nodes.IndexOf(node)).First();
        var path = new List<string>();
        while (!path.Contains(current))
        {
            path.Add(current);
            current = _outgoing[current].First(edge => stuck.Contains(edge.To)).To;
        }

        return path.Skip(path.IndexOf(current)).Append(current);
    }

    private void Add(string node)
    {
        if (!_outgoing.ContainsKey(node))
        {
            _nodes.Add(node);
            _outgoing[node] = [];
        }
    }

    private void AddEdge(string from, string to, double weight, bool both)
    {
        Add(from);
        Add(to);
        _outgoing[from].Add((to, weight));
        if (both)
        {
            _outgoing[to].Add((from, weight));
        }
    }

    [GeneratedRegex(@"^(.+?)\s*(->|--)\s*(.+?)(?:\s*:\s*(\S+))?$")]
    private static partial Regex EdgePattern();
}
