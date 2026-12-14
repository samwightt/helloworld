using System.Text;

namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// Splits text with <c>{...}</c> placeholders into parts: literal text, and one part for each placeholder, built by a supplied function.
/// <c>{{</c> and <c>}}</c> are literal braces. Shared by every generator that fills in templates, so they all read braces and report
/// stray ones the same way.
/// </summary>
internal static class BraceTemplate
{
    /// <summary>Parses a template into parts that each make a piece of text from some state.</summary>
    /// <typeparam name="TState">What the parts read when they run (a random source, say).</typeparam>
    /// <param name="text">The template.</param>
    /// <param name="placeholder">Builds the part for a placeholder, given what is between its braces and the 1-based position of its opening brace.</param>
    /// <returns>The parts in order; running them all and joining the results fills in the template.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">A brace is unclosed or stray, or <paramref name="placeholder"/> rejected a placeholder.</exception>
    public static List<Func<TState, string>> Parse<TState>(string text, Func<string, int, Func<TState, string>> placeholder)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(placeholder);

        var parts = new List<Func<TState, string>>();
        var literal = new StringBuilder();
        for (var index = 0; index < text.Length; index++)
        {
            var c = text[index];
            if ((c == '{' || c == '}') && index + 1 < text.Length && text[index + 1] == c)
            {
                literal.Append(c);
                index++;
            }
            else if (c == '}')
            {
                throw new FormatException($"Unexpected '}}' at position {index + 1}; write '}}}}' for a literal brace.");
            }
            else if (c == '{')
            {
                var close = text.IndexOf('}', index);
                if (close < 0)
                {
                    throw new FormatException($"The '{{' at position {index + 1} is never closed; write '{{{{' for a literal brace.");
                }

                FlushLiteral(parts, literal);
                parts.Add(placeholder(text[(index + 1)..close], index + 1));
                index = close;
            }
            else
            {
                literal.Append(c);
            }
        }

        FlushLiteral(parts, literal);
        return parts;
    }

    private static void FlushLiteral<TState>(List<Func<TState, string>> parts, StringBuilder literal)
    {
        if (literal.Length > 0)
        {
            var text = literal.ToString();
            parts.Add(_ => text);
            literal.Clear();
        }
    }
}
