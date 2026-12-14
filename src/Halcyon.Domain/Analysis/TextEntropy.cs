using System.Globalization;

namespace Halcyon.Domain.Analysis;

/// <summary>What the symbols of a text are for entropy measurement.</summary>
internal enum EntropyUnit
{
    /// <summary>Every character, spaces and punctuation included.</summary>
    Characters,

    /// <summary>Letters only, lower-cased.</summary>
    Letters,

    /// <summary>Words, lower-cased.</summary>
    Words,
}

/// <summary>Shannon entropy of a text: how many bits each symbol needs on average, given the symbols before it. Order 0 uses only how common each symbol is; order k also knows the previous k symbols, so predictable text scores lower.</summary>
internal sealed class TextEntropy
{
    /// <summary>The highest order that can be measured.</summary>
    public const int MostOrder = 4;

    /// <summary>The fewest symbols to measure.</summary>
    public const int LeastSymbols = 2;

    private readonly string[] symbols;

    private TextEntropy(string[] symbols) => this.symbols = symbols;

    /// <summary>Gets how many symbols the text has.</summary>
    public int Count => symbols.Length;

    /// <summary>Gets how many different symbols the text has.</summary>
    public int Distinct => symbols.Distinct().Count();

    /// <summary>Gets the most bits per symbol any text with this many different symbols could need: log2 of the alphabet size.</summary>
    public double Maximum => Math.Log2(Math.Max(1, Distinct));

    /// <summary>Splits a text into symbols.</summary>
    /// <param name="text">The text.</param>
    /// <param name="unit">What counts as a symbol.</param>
    /// <returns>The measurable text.</returns>
    /// <exception cref="ArgumentException">The text has fewer than <see cref="LeastSymbols" /> symbols.</exception>
    public static TextEntropy Of(string text, EntropyUnit unit)
    {
        var symbols = unit switch
        {
            EntropyUnit.Characters => text.Replace("\r", string.Empty, StringComparison.Ordinal).Select(c => c.ToString()).ToArray(),
            EntropyUnit.Letters => text.Where(char.IsLetter).Select(c => char.ToLowerInvariant(c).ToString()).ToArray(),
            _ => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(w => w.Trim('.', ',', ';', ':', '!', '?', '"', '\'', '(', ')').ToLowerInvariant()).Where(w => w.Length > 0).ToArray(),
        };
        return symbols.Length < LeastSymbols ? throw new ArgumentException($"The text needs at least {LeastSymbols} symbols to measure.") : new TextEntropy(symbols);
    }

    /// <summary>Measures the conditional entropy of a symbol given the <paramref name="order" /> before it.</summary>
    /// <param name="order">How many previous symbols are known, 0 to <see cref="MostOrder" />.</param>
    /// <returns>Bits per symbol, estimated from the text itself, so high orders on short texts read too low (every context is seen once).</returns>
    /// <exception cref="ArgumentOutOfRangeException">The order is out of range.</exception>
    public double Conditional(int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(order);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(order, MostOrder);
        if (order >= symbols.Length)
        {
            return 0;
        }

        var joint = new Dictionary<(string, string), int>();
        var context = new Dictionary<string, int>();
        var total = symbols.Length - order;
        for (var i = 0; i < total; i++)
        {
            var key = string.Join('\u0001', symbols.Skip(i).Take(order));
            joint[(key, symbols[i + order])] = joint.GetValueOrDefault((key, symbols[i + order])) + 1;
            context[key] = context.GetValueOrDefault(key) + 1;
        }

        var bits = -joint.Sum(pair => (double)pair.Value / total * Math.Log2((double)pair.Value / context[pair.Key.Item1]));
        return bits <= 1e-12 ? 0 : bits;
    }

    /// <summary>Reports each order's entropy next to the maximum, one line per order.</summary>
    /// <param name="highest">The highest order to include.</param>
    /// <returns>A heading line, then one line per order.</returns>
    public IReadOnlyList<string> Report(int highest) =>
    [
        $"{Count} symbols, {Distinct} different; at most {Maximum.ToString("0.###", CultureInfo.InvariantCulture)} bits each",
        .. Enumerable.Range(0, highest + 1).Select(order =>
        {
            var bits = Conditional(order);
            var saved = Maximum > 0 ? 1 - bits / Maximum : 0;
            return $"order {order}: {bits.ToString("0.###", CultureInfo.InvariantCulture)} bits per symbol ({(saved * 100).ToString("0", CultureInfo.InvariantCulture)}% below the maximum)";
        }),
    ];
}
