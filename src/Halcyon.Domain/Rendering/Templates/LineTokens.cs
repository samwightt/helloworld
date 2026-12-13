using System.Text;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>The standard tokens of a line, named so a template reads as the line it makes.</summary>
internal static class LineTokens
{
    /// <summary>The slot filled with the first part of the line.</summary>
    public static ILineToken First { get; } = new FirstSlot();

    /// <summary>The slot filled with the second part of the line.</summary>
    public static ILineToken Second { get; } = new SecondSlot();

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
    }

    /// <summary>The token for the first part.</summary>
    private sealed class FirstSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).First);
    }

    /// <summary>The token for the second part.</summary>
    private sealed class SecondSlot : ILineToken
    {
        /// <inheritdoc />
        public StringBuilder AppendTo(StringBuilder line, LineParts parts) =>
            Argument.NotNull(line).Append(Argument.NotNull(parts).Second);
    }
}
