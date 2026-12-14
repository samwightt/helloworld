using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Concordance;

/// <summary>A concordance: every occurrence of a word shown with the text around it, the keywords lined up in a column (the "KWIC" index used in linguistics and old library catalogues).</summary>
internal static class KeywordInContext
{
    /// <summary>Finds each whole-word occurrence of a word and lays the lines out around it.</summary>
    /// <param name="text">The text to search; any run of whitespace (including line breaks) counts as one space.</param>
    /// <param name="word">The word to find; it matches only as a whole word.</param>
    /// <param name="width">How many characters of context to show on each side.</param>
    /// <param name="ignoreCase">Whether to match regardless of letter case.</param>
    /// <returns>One line per occurrence: the left context right-aligned, the keyword as written, then the right context; trailing spaces trimmed. Empty when the word does not occur.</returns>
    /// <exception cref="ArgumentException"><paramref name="word" /> is empty or contains whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width" /> is negative.</exception>
    public static IReadOnlyList<string> Find(string text, string word, int width, bool ignoreCase)
    {
        ArgumentException.ThrowIfNullOrEmpty(word);
        ArgumentOutOfRangeException.ThrowIfNegative(width);
        if (word.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("The word cannot contain whitespace.", nameof(word));
        }

        var flat = Regex.Replace(text, @"\s+", " ").Trim();
        var pattern = @"(?<![\p{L}\p{N}])" + Regex.Escape(word) + @"(?![\p{L}\p{N}])";
        var options = ignoreCase ? RegexOptions.IgnoreCase | RegexOptions.CultureInvariant : RegexOptions.CultureInvariant;
        return Regex.Matches(flat, pattern, options).Select(match => Layout(flat, match, width)).ToList();
    }

    private static string Layout(string flat, Match match, int width)
    {
        var start = Math.Max(0, match.Index - width);
        var left = flat[start..match.Index].PadLeft(width);
        var end = Math.Min(flat.Length, match.Index + match.Length + width);
        var right = flat[(match.Index + match.Length)..end];
        return $"{left}{match.Value}{right}".TrimEnd();
    }
}
