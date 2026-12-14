namespace Halcyon.Domain.Analysis.Learning;

/// <summary>An ID3 decision tree learned from a table of categorical features: at each step it asks about the feature that tells the most about the label (the greatest information gain), splitting until every group agrees or the features run out.</summary>
internal sealed class DecisionTree
{
    /// <summary>The most training rows.</summary>
    public const int MostRows = 20_000;

    /// <summary>The most features.</summary>
    public const int MostFeatures = 20;

    private readonly Node root;
    private readonly List<string[]> rows;

    private DecisionTree(IReadOnlyList<string> features, List<string[]> rows)
    {
        Features = features;
        this.rows = rows;
        root = Grow(rows, [.. Enumerable.Range(0, features.Count)], features);
    }

    /// <summary>Gets the feature names, in column order (the label column is not included).</summary>
    public IReadOnlyList<string> Features { get; }

    /// <summary>Gets the number of leaves, the final answers of the tree.</summary>
    public int Leaves => Count(root);

    /// <summary>Gets the longest chain of questions from the root to an answer.</summary>
    public int Depth => DepthOf(root);

    /// <summary>Gets the fraction of the training rows the tree labels correctly, from 0 to 1.</summary>
    public double Accuracy => rows.Count(row => Predict(row[..^1]) == row[^1]) / (double)rows.Count;

    /// <summary>Reads a training table and the rows to classify.</summary>
    /// <param name="text">A header line naming the features and then the label (separated by commas, tabs or spaces), training rows of values in the same order, and lines starting with <c>?</c> giving feature values (without a label) to classify; blank lines and <c>#</c> comments are skipped.</param>
    /// <returns>The learned tree and the rows to classify.</returns>
    /// <exception cref="FormatException">The header or a row has the wrong number of columns, there are no training rows, or the table is too large.</exception>
    public static (DecisionTree Tree, IReadOnlyList<string[]> Questions) Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        string[]? header = null;
        var rows = new List<string[]>();
        var questions = new List<string[]>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var ask = line.StartsWith('?');
            var words = (ask ? line[1..] : line).Split([' ', '\t', ',', ';', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (header is null)
            {
                if (ask || words.Length < 2 || words.Length > MostFeatures + 1)
                {
                    throw new FormatException($"Line {number}: start with a header naming 1 to {MostFeatures} features and then the label.");
                }

                header = words;
                continue;
            }

            if (words.Length != header.Length - (ask ? 1 : 0))
            {
                throw new FormatException($"Line {number}: expected {header.Length - (ask ? 1 : 0)} values{(ask ? " (the features, without the label)" : string.Empty)}.");
            }

            (ask ? questions : rows).Add(words);
        }

        if (header is null || rows.Count == 0)
        {
            throw new FormatException("Give a header line and at least one training row.");
        }

        if (rows.Count > MostRows)
        {
            throw new FormatException($"At most {MostRows} training rows are accepted.");
        }

        return (new DecisionTree(header[..^1], rows), questions);
    }

    /// <summary>Labels a row of feature values by walking down the tree.</summary>
    /// <param name="values">One value per feature.</param>
    /// <returns>The label; where a value was never seen in training the walk stops and the most common label there is returned.</returns>
    /// <exception cref="ArgumentException">There are not as many values as features.</exception>
    public string Predict(IReadOnlyList<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Count != Features.Count)
        {
            throw new ArgumentException($"Give {Features.Count} values, one per feature.", nameof(values));
        }

        var node = root;
        while (node.Feature is { } feature && node.Branches.TryGetValue(values[feature], out var next))
        {
            node = next;
        }

        return node.Label;
    }

    /// <summary>Draws the tree as indented text.</summary>
    /// <returns>One line per question branch: <c>feature?</c> at the root, then each value and what it leads to.</returns>
    public IReadOnlyList<string> Render()
    {
        var lines = new List<string>();
        if (root.Feature is null)
        {
            return [root.Label];
        }

        lines.Add($"{Features[root.Feature.Value]}?");
        Draw(root, 1, lines);
        return lines;
    }

    private static int Count(Node node) => node.Feature is null ? 1 : node.Branches.Values.Sum(Count);

    private static int DepthOf(Node node) => node.Feature is null ? 0 : 1 + node.Branches.Values.Max(DepthOf);

    private static double Entropy(IEnumerable<string[]> rows)
    {
        var list = rows.ToList();
        return -list.GroupBy(row => row[^1]).Select(group => (double)group.Count() / list.Count).Sum(p => p * Math.Log2(p));
    }

    private static string Majority(List<string[]> rows) =>
        rows.GroupBy(row => row[^1]).OrderByDescending(group => group.Count()).ThenBy(group => rows.FindIndex(row => row[^1] == group.Key)).First().Key;

    private Node Grow(List<string[]> subset, List<int> available, IReadOnlyList<string> names)
    {
        var label = Majority(subset);
        if (available.Count == 0 || subset.All(row => row[^1] == subset[0][^1]))
        {
            return new Node(null, [], label);
        }

        var before = Entropy(subset);
        var best = available
            .Select(feature => (feature, gain: before - subset.GroupBy(row => row[feature]).Sum(group => (double)group.Count() / subset.Count * Entropy(group))))
            .MaxBy(pair => pair.gain);
        if (best.gain <= 1e-12)
        {
            return new Node(null, [], label);
        }

        var rest = available.Where(feature => feature != best.feature).ToList();
        var branches = new Dictionary<string, Node>();
        foreach (var group in subset.GroupBy(row => row[best.feature]))
        {
            branches[group.Key] = Grow([.. group], rest, names);
        }

        return new Node(best.feature, branches, label);
    }

    private void Draw(Node node, int indent, List<string> lines)
    {
        foreach (var (value, child) in node.Branches)
        {
            var pad = new string(' ', indent * 2);
            if (child.Feature is null)
            {
                lines.Add($"{pad}{value} -> {child.Label}");
            }
            else
            {
                lines.Add($"{pad}{value} -> {Features[child.Feature.Value]}?");
                Draw(child, indent + 1, lines);
            }
        }
    }

    private sealed record Node(int? Feature, Dictionary<string, Node> Branches, string Label);
}
