namespace Halcyon.Composition.Cli;

/// <summary>Reads the value of <c>--name</c>, which may name several people separated by commas.</summary>
/// <remarks>Wording several names as a phrase is the domain's business: see <c>NamePhrasing</c>.</remarks>
internal static class NameList
{
    /// <summary>What separates the names the user typed.</summary>
    public const char Separator = ',';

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
}
