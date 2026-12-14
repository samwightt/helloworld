using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
namespace Halcyon.Domain.Construction;

/// <summary>
/// Words what a thing under construction still needs, in one voice. The greeting builder and the
/// writer builder each used to assemble their own "needs a ... and a ..." sentence by hand, with
/// the article and the list joining written into the calling code; this is that wording, once: the
/// right article for each noun ("a salutation", "an output") and a list that reads as English
/// for one, two or more things.
/// </summary>
internal static class Needs
{
    /// <summary>Puts "a" or "an" in front of a noun, by how the noun starts.</summary>
    /// <param name="noun">The noun, such as "layout" or "output"; not blank.</param>
    /// <returns>"a layout" or "an output".</returns>
    /// <exception cref="ArgumentException"><paramref name="noun"/> is null or blank.</exception>
    public static string WithArticle(string noun)
    {
        Presence.NotBlank(noun, "A noun to put an article before");
        return "aeiouAEIOU".Contains(noun.TrimStart()[0]) ? $"an {noun}" : $"a {noun}";
    }

    /// <summary>Joins phrases into an English list.</summary>
    /// <param name="phrases">The phrases, in order; at least one.</param>
    /// <returns>"x", "x and y" or "x, y and z".</returns>
    /// <exception cref="ArgumentNullException"><paramref name="phrases"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="phrases"/> is empty.</exception>
    public static string Listed(IReadOnlyList<string> phrases)
    {
        if (phrases is null)
        {
            throw new ArgumentNullException(nameof(phrases), "A requirement cannot be worded without the phrases to list, and 'phrases' was null.");
        }
        ArgumentOutOfRangeException.ThrowIfZero(phrases.Count);
        return phrases.Count == 1
            ? phrases[0]
            : $"{string.Join(", ", phrases.Take(phrases.Count - 1))} and {phrases[^1]}";
    }

    /// <summary>Writes the sentence saying what a thing still needs.</summary>
    /// <param name="subject">What is being built, such as "greeting" or "greeting writer".</param>
    /// <param name="nouns">What is missing, such as "salutation" and "recipient"; at least one.</param>
    /// <returns>"A greeting needs a salutation and a recipient."</returns>
    /// <exception cref="ArgumentException"><paramref name="subject"/> is blank.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="nouns"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="nouns"/> is empty.</exception>
    public static string Of(string subject, IReadOnlyList<string> nouns)
    {
        Presence.NotBlank(subject, "The subject of a requirement");
        if (nouns is null)
        {
            throw new ArgumentNullException(nameof(nouns), $"Wording what {WithArticle(subject)} needs requires its nouns, and 'nouns' was null.");
        }
        return $"{WithArticle(subject).Capitalized()} needs {Listed([.. nouns.Select(WithArticle)])}.";
    }

    /// <summary>Upper-cases the first letter of a phrase.</summary>
    /// <param name="phrase">The phrase; not empty.</param>
    /// <returns>The phrase with its first character in upper case.</returns>
    internal static string Capitalized(this string phrase) => $"{char.ToUpperInvariant(phrase[0])}{phrase[1..]}";
}
