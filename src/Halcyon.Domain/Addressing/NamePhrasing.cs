namespace Halcyon.Domain.Addressing;

/// <summary>Words several names as one phrase ("Ada, Grace and Linus"), so a line still has a single recipient.</summary>
internal static class NamePhrasing
{
    /// <summary>The word that joins the last name to the rest unless another is given.</summary>
    public const string DefaultConjunction = "and";

    /// <summary>Words a list of names as one phrase.</summary>
    /// <param name="names">The names, at least one.</param>
    /// <param name="conjunction">The word that joins the last name to the rest; <see cref="DefaultConjunction"/> by default.</param>
    /// <param name="oxfordComma">Whether three or more names get a comma before the conjunction.</param>
    /// <returns>For example <c>Ada, Grace and Linus</c>, or <c>Ada, Grace, and Linus</c> with an Oxford comma; a single name is returned as it is.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> or <paramref name="conjunction"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="names"/> is empty.</exception>
    public static string Phrase(IReadOnlyList<string> names, string conjunction = DefaultConjunction, bool oxfordComma = false)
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

    /// <summary>Words each line a grouping makes of the names.</summary>
    /// <param name="names">The names, at least one.</param>
    /// <param name="grouping">How the names share lines.</param>
    /// <param name="conjunction">The word that joins the last name of a line to the rest.</param>
    /// <param name="oxfordComma">Whether a line of three or more names gets a comma before the conjunction.</param>
    /// <returns>One phrase per line, in order.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="names"/> is empty.</exception>
    public static IReadOnlyList<string> Lines(IReadOnlyList<string> names, NameGrouping grouping, string conjunction = DefaultConjunction, bool oxfordComma = false)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(grouping);
        if (names.Count == 0)
        {
            throw new ArgumentException("There is no name to word.", nameof(names));
        }

        return grouping.Partition(names).Select(line => Phrase(line, conjunction, oxfordComma)).ToArray();
    }
}
