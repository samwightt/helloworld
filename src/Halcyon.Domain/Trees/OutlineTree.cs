using System.Text;

namespace Halcyon.Domain.Trees;

/// <summary>
/// A forest of labelled nodes read from an indented outline or from a list of paths, drawn with branch characters like the <c>tree</c> command.
/// </summary>
internal sealed class OutlineTree
{
    /// <summary>The most nodes a tree may have.</summary>
    public const int MostNodes = 10_000;

    private const int TabWidth = 4;

    private readonly Node _root = new("");
    private int _count;

    private OutlineTree()
    {
    }

    /// <summary>Gets how many nodes the tree has.</summary>
    public int Count => _count;

    /// <summary>
    /// Reads an outline: each non-blank line is a node, nested under the closest earlier line that is indented less.
    /// </summary>
    /// <param name="text">The outline; a tab counts as four spaces.</param>
    /// <returns>The tree.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There are no lines, or too many.</exception>
    public static OutlineTree FromOutline(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var tree = new OutlineTree();
        var open = new Stack<(int Indent, Node Node)>();
        foreach (var line in text.Split('\n'))
        {
            var content = line.TrimEnd();
            if (content.Trim().Length == 0)
            {
                continue;
            }

            var indent = 0;
            var offset = 0;
            while (offset < content.Length && content[offset] is ' ' or '\t')
            {
                indent += content[offset] == '\t' ? TabWidth : 1;
                offset++;
            }

            while (open.Count > 0 && open.Peek().Indent >= indent)
            {
                open.Pop();
            }

            var node = tree.Add(open.Count > 0 ? open.Peek().Node : tree._root, content[offset..]);
            open.Push((indent, node));
        }

        return tree.Count == 0 ? throw new FormatException("There is nothing to draw.") : tree;
    }

    /// <summary>
    /// Reads a list of paths: each line is a path whose <c>/</c>-separated parts become nested nodes, shared prefixes being merged.
    /// </summary>
    /// <param name="text">The paths, one per line; empty parts (leading, trailing or doubled slashes) are ignored.</param>
    /// <returns>The tree.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There are no paths, or too many nodes.</exception>
    public static OutlineTree FromPaths(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var tree = new OutlineTree();
        foreach (var line in text.Split('\n'))
        {
            var node = tree._root;
            foreach (var part in line.Trim().Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                node = node.Children.Find(child => child.Label == part) ?? tree.Add(node, part);
            }
        }

        return tree.Count == 0 ? throw new FormatException("There is nothing to draw.") : tree;
    }

    /// <summary>
    /// Draws the tree.
    /// </summary>
    /// <param name="ascii">Whether to draw branches with plain ASCII (<c>|-- </c>) instead of box-drawing characters.</param>
    /// <returns>One line per node, joined by <c>\n</c>; top-level nodes have no branch characters.</returns>
    public string Render(bool ascii)
    {
        var (branch, last, bar, gap) = ascii
            ? ("|-- ", "`-- ", "|   ", "    ")
            : ("├── ", "└── ", "│   ", "    ");
        var lines = new List<string>();
        foreach (var top in _root.Children)
        {
            lines.Add(top.Label);
            Draw(top, "", lines, branch, last, bar, gap);
        }

        return string.Join('\n', lines);
    }

    private static void Draw(Node node, string prefix, List<string> lines, string branch, string last, string bar, string gap)
    {
        for (var index = 0; index < node.Children.Count; index++)
        {
            var isLast = index == node.Children.Count - 1;
            var child = node.Children[index];
            lines.Add(prefix + (isLast ? last : branch) + child.Label);
            Draw(child, prefix + (isLast ? gap : bar), lines, branch, last, bar, gap);
        }
    }

    private Node Add(Node parent, string label)
    {
        if (++_count > MostNodes)
        {
            throw new FormatException($"A tree may have at most {MostNodes} nodes.");
        }

        var node = new Node(label);
        parent.Children.Add(node);
        return node;
    }

    private sealed class Node(string label)
    {
        public string Label { get; } = label;

        public List<Node> Children { get; } = [];
    }
}
