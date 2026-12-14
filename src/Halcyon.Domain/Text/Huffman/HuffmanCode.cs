using System.Text;

namespace Halcyon.Domain.Text.Huffman;

/// <summary>A Huffman code for a text: frequent characters get short bit strings and rare ones long, so the text packs into the fewest bits any symbol-by-symbol prefix code can use.</summary>
internal sealed class HuffmanCode
{
    private readonly IReadOnlyDictionary<char, string> _codes;
    private readonly IReadOnlyDictionary<char, int> _counts;

    private HuffmanCode(IReadOnlyDictionary<char, string> codes, IReadOnlyDictionary<char, int> counts)
    {
        _codes = codes;
        _counts = counts;
    }

    /// <summary>Gets the characters with their frequency and bit string, shortest code first (then by character).</summary>
    public IReadOnlyList<(char Symbol, int Count, string Bits)> Table =>
        _codes.OrderBy(pair => pair.Value.Length).ThenBy(pair => pair.Key).Select(pair => (pair.Key, _counts[pair.Key], pair.Value)).ToArray();

    /// <summary>Builds the code for a text.</summary>
    /// <param name="text">The text whose character frequencies decide the code; it must not be empty.</param>
    /// <returns>The code. Ties between equal weights are broken by the smallest character, so the same text always gives the same code; a text of one distinct character gets the code <c>0</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="text" /> is empty.</exception>
    public static HuffmanCode For(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length == 0)
        {
            throw new ArgumentException("There is no text to build a code for.", nameof(text));
        }

        var counts = text.GroupBy(c => c).ToDictionary(group => group.Key, group => group.Count());
        var queue = new PriorityQueue<Node, (int Weight, char First)>();
        foreach (var (symbol, count) in counts)
        {
            queue.Enqueue(new Node(symbol, count, null, null), (count, symbol));
        }

        while (queue.Count > 1)
        {
            var left = queue.Dequeue();
            var right = queue.Dequeue();
            var first = (char)Math.Min(left.First, right.First);
            queue.Enqueue(new Node(first, left.Weight + right.Weight, left, right), (left.Weight + right.Weight, first));
        }

        var codes = new Dictionary<char, string>();
        Assign(queue.Dequeue(), string.Empty, codes);
        return new HuffmanCode(codes, counts);
    }

    /// <summary>Writes a text as bits.</summary>
    /// <param name="text">The text to write; every character must be one the code was built from.</param>
    /// <returns>The bit string, as <c>0</c> and <c>1</c> characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="text" /> has a character the code does not know.</exception>
    public string Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var bits = new StringBuilder();
        foreach (var c in text)
        {
            bits.Append(_codes.TryGetValue(c, out var code) ? code : throw new ArgumentException($"The code has no entry for '{c}'.", nameof(text)));
        }

        return bits.ToString();
    }

    /// <summary>Reads bits back into text.</summary>
    /// <param name="bits">A bit string made by <see cref="Encode" />; whitespace is ignored.</param>
    /// <returns>The text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bits" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There is a character other than 0 and 1, or the bits end in the middle of a character's code, or a stretch of bits matches no code.</exception>
    public string Decode(string bits)
    {
        ArgumentNullException.ThrowIfNull(bits);
        var lookup = _codes.ToDictionary(pair => pair.Value, pair => pair.Key);
        var text = new StringBuilder();
        var pending = new StringBuilder();
        foreach (var bit in bits.Where(c => !char.IsWhiteSpace(c)))
        {
            if (bit is not ('0' or '1'))
            {
                throw new FormatException($"'{bit}' is not a bit; use 0 and 1.");
            }

            pending.Append(bit);
            if (lookup.TryGetValue(pending.ToString(), out var symbol))
            {
                text.Append(symbol);
                pending.Clear();
            }
            else if (pending.Length > _codes.Values.Max(code => code.Length))
            {
                throw new FormatException($"The bits '{pending}' match no code.");
            }
        }

        return pending.Length == 0 ? text.ToString() : throw new FormatException("The bits end in the middle of a character's code.");
    }

    /// <summary>Counts the bits a text takes under this code.</summary>
    /// <returns>The sum over characters of count times code length.</returns>
    public long EncodedLength => _codes.Sum(pair => (long)pair.Value.Length * _counts[pair.Key]);

    /// <summary>Gets the information content of the text in bits, a lower bound for any symbol-by-symbol code.</summary>
    public double Entropy
    {
        get
        {
            var total = (double)_counts.Values.Sum();
            return _counts.Values.Sum(count => -count / total * Math.Log2(count / total)) * total;
        }
    }

    private static void Assign(Node node, string prefix, Dictionary<char, string> codes)
    {
        if (node.Left is null || node.Right is null)
        {
            codes[node.First] = prefix.Length == 0 ? "0" : prefix;
            return;
        }

        Assign(node.Left, prefix + "0", codes);
        Assign(node.Right, prefix + "1", codes);
    }

    private sealed record Node(char First, int Weight, Node? Left, Node? Right);
}
