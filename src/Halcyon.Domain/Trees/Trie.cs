namespace Halcyon.Domain.Trees;

/// <summary>A trie (prefix tree): words share the nodes of their common beginnings, which makes finding every word with a given prefix quick.</summary>
internal sealed class Trie
{
    /// <summary>The most words a trie may hold.</summary>
    public const int MostWords = 50_000;

    private readonly Node _root = new();

    /// <summary>Gets how many distinct words were inserted.</summary>
    public int WordCount { get; private set; }

    /// <summary>Gets how many letter nodes the trie has (not counting the empty root).</summary>
    public int NodeCount { get; private set; }

    /// <summary>Inserts a word.</summary>
    /// <param name="word">A non-empty word; it is stored exactly as given.</param>
    /// <returns><see langword="true" /> if the word was new.</returns>
    /// <exception cref="ArgumentException">The word is empty, or the trie already holds <see cref="MostWords" /> words.</exception>
    public bool Insert(string word)
    {
        ArgumentException.ThrowIfNullOrEmpty(word);
        var node = _root;
        foreach (var letter in word)
        {
            if (!node.Children.TryGetValue(letter, out var next))
            {
                next = new Node();
                node.Children[letter] = next;
                NodeCount++;
            }

            node = next;
        }

        if (node.IsWord)
        {
            return false;
        }

        if (WordCount >= MostWords)
        {
            throw new ArgumentException($"A trie holds at most {MostWords} words.", nameof(word));
        }

        node.IsWord = true;
        WordCount++;
        return true;
    }

    /// <summary>Lists the words that start with a prefix, in alphabetical order.</summary>
    /// <param name="prefix">The beginning to look for; empty matches every word.</param>
    /// <returns>The matching words.</returns>
    public IEnumerable<string> Complete(string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        var node = _root;
        foreach (var letter in prefix)
        {
            if (!node.Children.TryGetValue(letter, out node))
            {
                return [];
            }
        }

        return Walk(node, prefix);
    }

    /// <summary>Draws the trie with branch characters, marking the letters where a word ends with <c>•</c> (or <c>*</c> in ASCII).</summary>
    /// <param name="ascii">Whether to avoid box-drawing characters.</param>
    /// <returns>The lines of the drawing.</returns>
    public IReadOnlyList<string> Render(bool ascii)
    {
        var lines = new List<string>();
        Draw(_root, string.Empty, lines, ascii ? "|-- " : "├── ", ascii ? "`-- " : "└── ", ascii ? "|   " : "│   ", "    ", ascii ? "*" : "•");
        return lines;
    }

    private static IEnumerable<string> Walk(Node node, string text)
    {
        if (node.IsWord)
        {
            yield return text;
        }

        foreach (var (letter, child) in node.Children.OrderBy(pair => pair.Key))
        {
            foreach (var word in Walk(child, text + letter))
            {
                yield return word;
            }
        }
    }

    private static void Draw(Node node, string prefix, List<string> lines, string branch, string last, string bar, string gap, string mark)
    {
        var children = node.Children.OrderBy(pair => pair.Key).ToList();
        for (var index = 0; index < children.Count; index++)
        {
            var (letter, child) = children[index];
            var isLast = index == children.Count - 1;
            lines.Add($"{prefix}{(isLast ? last : branch)}{letter}{(child.IsWord ? mark : string.Empty)}");
            Draw(child, prefix + (isLast ? gap : bar), lines, branch, last, bar, gap, mark);
        }
    }

    private sealed class Node
    {
        public SortedDictionary<char, Node> Children { get; } = [];

        public bool IsWord { get; set; }
    }
}
