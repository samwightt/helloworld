using Halcyon.Composition.Cli.Choices;
namespace Halcyon.Composition.Cli;

/// <summary>
/// Reads the value of <c>--name</c>, which may name several people separated by commas, and words
/// them as one phrase ("Ada, Grace and Linus"), so the greeting still has a single recipient.
/// </summary>
internal static class NameList
{
    /// <summary>What separates the names the user typed.</summary>
    public const char Separator = ',';

    /// <summary>The word that joins the last name to the rest.</summary>
    public const string Conjunction = "and";

    /// <summary>Splits a typed list into its trimmed names.</summary>
    /// <param name="text">What the user typed after <c>--name</c>, such as <c>Ada, Grace,Linus</c>.</param>
    /// <param name="names">The names in the order typed, trimmed.</param>
    /// <returns><see langword="true"/> when every name in the list has some text; <see langword="false"/> when one is empty, as in <c>Ada,,Grace</c> or a trailing comma.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TrySplit(string text, out IReadOnlyList<string> names)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "There is no list of names to read.");
        }

        names = text.Split(Separator).Select(name => name.Trim()).ToArray();
        return names.All(name => name.Length > 0);
    }

    /// <summary>Words a list of names as one phrase.</summary>
    /// <param name="names">The names, at least one.</param>
    /// <param name="conjunction">The word that joins the last name to the rest; <see cref="Conjunction"/> by default.</param>
    /// <param name="oxfordComma">Whether three or more names get a comma before the conjunction.</param>
    /// <returns>For example <c>Ada, Grace and Linus</c>, or <c>Ada, Grace, and Linus</c> with an Oxford comma; a single name is returned as it is.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> or <paramref name="conjunction"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="names"/> is empty.</exception>
    public static string Phrase(IReadOnlyList<string> names, string conjunction = Conjunction, bool oxfordComma = false)
    {
        ArgumentNullException.ThrowIfNull(conjunction);

        if (names is null)
        {
            throw new ArgumentNullException(nameof(names), "There are no names to word.");
        }

        if (names.Count == 0)
        {
            throw new ArgumentException("There is no name to word.", nameof(names));
        }

        return names.Count == 1
            ? names[0]
            : $"{string.Join(", ", names.Take(names.Count - 1))}{(oxfordComma && names.Count > 2 ? "," : "")} {conjunction} {names[^1]}";
    }

    /// <summary>Words the names a few at a time, one phrase per line.</summary>
    /// <param name="names">The names, at least one.</param>
    /// <param name="perLine">How many names share a phrase; at least 1. The last phrase has the leftovers.</param>
    /// <param name="conjunction">The word that joins the last name of a phrase to the rest.</param>
    /// <param name="oxfordComma">Whether a phrase of three or more names gets a comma before the conjunction.</param>
    /// <returns>For example <c>Ada and Grace</c>, <c>Linus and Alan</c>, <c>Edsger</c> for five names two at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> or <paramref name="conjunction"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="names"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="perLine"/> is less than 1.</exception>
    public static IReadOnlyList<string> Phrases(IReadOnlyList<string> names, int perLine, string conjunction = Conjunction, bool oxfordComma = false)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentOutOfRangeException.ThrowIfLessThan(perLine, 1);

        if (names.Count == 0)
        {
            throw new ArgumentException("There is no name to word.", nameof(names));
        }

        return names.Chunk(perLine).Select(chunk => Phrase(chunk, conjunction, oxfordComma)).ToArray();
    }

    /// <summary>Splits a typed list into its names and words them as one phrase.</summary>
    /// <param name="text">What the user typed after <c>--name</c>, such as <c>Ada, Grace,Linus</c>.</param>
    /// <param name="phrase">The names worded as one phrase, such as <c>Ada, Grace and Linus</c>; one name is returned as typed (trimmed).</param>
    /// <returns><see langword="true"/> when every name in the list has some text; <see langword="false"/> when one is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryPhrase(string text, out string phrase)
    {
        var valid = TrySplit(text, out var names);
        phrase = Phrase(names);
        return valid;
    }
}
