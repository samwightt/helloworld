using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Tokenizing;

/// <summary>Finds the words of a text: the one definition of "word" shared by statistics and frequency counting.</summary>
internal static partial class WordTokenizer
{
    /// <summary>Lists the words of <paramref name="text" />.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>Each word in order, as written: a run of letters and digits that may contain inner apostrophes or hyphens (<c>don't</c>, <c>well-known</c>).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<string> Words(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return WordPattern().Matches(text).Select(match => match.Value).ToArray();
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+(?:['’-][\p{L}\p{N}]+)*")]
    private static partial Regex WordPattern();
}
