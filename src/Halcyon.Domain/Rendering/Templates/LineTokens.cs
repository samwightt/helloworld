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

    /// <summary>The token for fixed text.</summary>
    /// <param name="text">The text to append.</param>
    private sealed class LiteralToken(string text) : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) => Argument.NotNull(line).Append(text);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => text.Length;
    }

    /// <summary>The token for the first part.</summary>
    private sealed class FirstSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).First);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => Argument.NotNull(parts).First.Length;
    }

    /// <summary>The token for the second part.</summary>
    private sealed class SecondSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).Second);

        /// <inheritdoc />
        public int LengthFor(LineParts parts) => Argument.NotNull(parts).Second.Length;
    }
}
