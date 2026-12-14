namespace Halcyon.Domain.Text;

/// <summary>
/// The rule that a piece of a greeting line stays on its line. A greeting is written as one line
/// by a line sink, so a separator, terminator or part that carries a line break would split it
/// into two lines downstream, far from where the stray break came from. The rule is checked where
/// the pieces are made, and the failure says which break was found and where.
/// </summary>
internal static class SingleLineText
{
    /// <summary>Checks that text holds no line break.</summary>
    /// <param name="text">The text to check; empty text is allowed.</param>
    /// <param name="parameterName">The name reported if the check fails; defaults to the argument's expression.</param>
    /// <returns><paramref name="text"/>, guaranteed to contain neither a line feed nor a carriage return.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> contains a line break; the message names it and its one-based position.</exception>
    public static string Require(string? text, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(text))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(text, parameterName);
        var at = text.AsSpan().IndexOfAny('\r', '\n');
        if (at >= 0)
        {
            throw new ArgumentException($"A line of text cannot contain a line break. Found {Describe(text[at])} at position {at + 1}.", parameterName);
        }

        return text;
    }

    /// <summary>Names a line-break character.</summary>
    /// <param name="character">A line feed or a carriage return.</param>
    /// <returns>"a line feed" or "a carriage return".</returns>
    private static string Describe(char character) => character == '\n' ? "a line feed" : "a carriage return";
}
