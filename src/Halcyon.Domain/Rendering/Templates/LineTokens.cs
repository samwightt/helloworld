using System.Text;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>The standard tokens of a line, named so a template reads as the line it makes.</summary>
internal static class LineTokens
{
    /// <summary>The slot filled with the first part of the line.</summary>
    public static ILineToken First { get; } = new FirstSlot();

    /// <summary>The slot filled with the second part of the line.</summary>
    public static ILineToken Second { get; } = new SecondSlot();

    /// <summary>Every slot a template can fill, with the name a failure message uses for it, in line order.</summary>
    public static IReadOnlyList<(string Name, ILineToken Token)> Slots { get; } =
    [
        ("first part", First),
        ("second part", Second),
    ];

    /// <summary>Makes a token that always appends the same text.</summary>
    /// <param name="text">The text to append.</param>
    /// <returns>A token appending <paramref name="text"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static ILineToken Literal(string text) => new LiteralToken(Argument.NotNull(text));

    /// <summary>
    /// Compiles a sequence of tokens into the shortest one that fills the same line: fixed text that
    /// sits side by side becomes one literal and empty literals vanish, so filling a line visits
    /// fewer tokens. Slots keep their places and their order.
    /// </summary>
    /// <param name="tokens">The tokens, in the order they appear in the line.</param>
    /// <returns>Tokens that fill every line exactly as <paramref name="tokens"/> would.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="tokens"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<ILineToken> Compact(IEnumerable<ILineToken> tokens)
    {
        var compacted = new List<ILineToken>();
        var fixedText = new StringBuilder();
        foreach (var token in Argument.NotNull(tokens))
        {
            if (token is LiteralToken literal)
            {
                fixedText.Append(literal.Text);
                continue;
            }

            Flush(fixedText, compacted);
            compacted.Add(token);
        }

        Flush(fixedText, compacted);
        return compacted;
    }

    /// <summary>Moves gathered fixed text into the compacted tokens as one literal.</summary>
    /// <param name="fixedText">The text gathered so far; emptied.</param>
    /// <param name="compacted">The tokens being built.</param>
    private static void Flush(StringBuilder fixedText, List<ILineToken> compacted)
    {
        if (fixedText.Length == 0)
        {
            return;
        }

        compacted.Add(Literal(fixedText.ToString()));
        fixedText.Clear();
    }

    /// <summary>The token for fixed text.</summary>
    /// <param name="text">The text to append.</param>
    private sealed class LiteralToken(string text) : ILineToken
    {
        /// <summary>The fixed text.</summary>
        public string Text => text;

        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) => Argument.NotNull(line).Append(text);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => text.Length;

        /// <inheritdoc />
        public string Describe() => text;
    }

    /// <summary>The token for the first part.</summary>
    private sealed class FirstSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).First);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => Argument.NotNull(parts).First.Length;

        /// <inheritdoc />
        public string Describe() => "{first}";
    }

    /// <summary>The token for the second part.</summary>
    private sealed class SecondSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).Second);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => Argument.NotNull(parts).Second.Length;

        /// <inheritdoc />
        public string Describe() => "{second}";
    }
}
