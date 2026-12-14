namespace Halcyon.Composition.Hosting;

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

    /// <summary>Splits a typed list into its names and words them as one phrase.</summary>
    /// <param name="text">What the user typed after <c>--name</c>, such as <c>Ada, Grace,Linus</c>.</param>
    /// <param name="phrase">The names worded as one phrase, such as <c>Ada, Grace and Linus</c>; one name is returned as typed (trimmed).</param>
    /// <returns><see langword="true"/> when every name in the list has some text; <see langword="false"/> when one is empty, as in <c>Ada,,Grace</c> or a trailing comma.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryPhrase(string text, out string phrase)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "There is no list of names to read.");
        }

        var names = text.Split(Separator).Select(name => name.Trim()).ToArray();
        phrase = names.Length == 1
            ? names[0]
            : $"{string.Join(", ", names[..^1])} {Conjunction} {names[^1]}";
        return names.All(name => name.Length > 0);
    }
}
