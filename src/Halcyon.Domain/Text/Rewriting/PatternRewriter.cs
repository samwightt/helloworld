using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Rewriting;

/// <summary>
/// Finds and rewrites text with a regular expression. <c>^</c> and <c>$</c> match at every line, and a pattern that takes more than a
/// second to match is abandoned, so a hostile expression cannot hang the program.
/// </summary>
internal sealed class PatternRewriter
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(1);

    private readonly Regex _regex;

    /// <summary>
    /// Compiles a pattern.
    /// </summary>
    /// <param name="pattern">The .NET regular expression.</param>
    /// <param name="ignoreCase">Whether letters match whatever their case.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pattern" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="pattern" /> is empty or not a valid regular expression.</exception>
    public PatternRewriter(string pattern, bool ignoreCase)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        if (pattern.Length == 0)
        {
            throw new ArgumentException("The pattern cannot be empty.", nameof(pattern));
        }

        var options = RegexOptions.Multiline | RegexOptions.CultureInvariant | (ignoreCase ? RegexOptions.IgnoreCase : RegexOptions.None);
        _regex = new Regex(pattern, options, Limit);
    }

    /// <summary>
    /// Replaces every match.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="replacement">What to put in place of a match; <c>$1</c>, <c>${name}</c> and <c>$&amp;</c> insert groups and the whole match, <c>$$</c> a dollar sign.</param>
    /// <returns>The rewritten text.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">Matching took too long.</exception>
    public string Replace(string text, string replacement)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(replacement);
        return Guard(() => _regex.Replace(text, replacement));
    }

    /// <summary>
    /// Lists the matches.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="replacement">When given, each match is rewritten like <see cref="Replace" /> before it is listed.</param>
    /// <returns>Each match (or its rewrite), in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">Matching took too long.</exception>
    public IReadOnlyList<string> Matches(string text, string? replacement = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Guard(() => _regex.Matches(text).Select(match => replacement is null ? match.Value : match.Result(replacement)).ToList());
    }

    /// <summary>
    /// Tells whether the pattern matches anywhere in <paramref name="text" />.
    /// </summary>
    /// <param name="text">The text (usually one line) to test.</param>
    /// <returns><see langword="true" /> when there is at least one match.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">Matching took too long.</exception>
    public bool IsMatch(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Guard(() => _regex.IsMatch(text));
    }

    private static T Guard<T>(Func<T> work)
    {
        try
        {
            return work();
        }
        catch (RegexMatchTimeoutException)
        {
            throw new InvalidOperationException("The pattern took too long to match; try a simpler one.");
        }
    }
}
