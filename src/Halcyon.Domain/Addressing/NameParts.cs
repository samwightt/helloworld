namespace Halcyon.Domain.Addressing;

/// <summary>What can be said about the words a person's name is made of: its first word, last word and initials.</summary>
internal static class NameParts
{
    /// <summary>Reduces a name to its first word: <c>Ada Lovelace</c> becomes <c>Ada</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The text before the first space; the name as it is when it has no space or starts with one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string First(string name)
    {
        var space = Argument.NotNull(name, typeof(NameParts)).IndexOf(' ');
        return space <= 0 ? name : name[..space];
    }

    /// <summary>Reduces a name to its last word: <c>Ada Lovelace</c> becomes <c>Lovelace</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The text after the last space; the name as it is when it has no space or ends with one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string Last(string name)
    {
        var space = Argument.NotNull(name, typeof(NameParts)).LastIndexOf(' ');
        return space < 0 || space == name.Length - 1 ? name : name[(space + 1)..];
    }

    /// <summary>The word a name is sorted by when sorting by surname.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The text after the last space; the whole name when it has no space.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string Surname(string name) => Argument.NotNull(name, typeof(NameParts))[(name.LastIndexOf(' ') + 1)..];

    /// <summary>Reduces a name to its initials: <c>Ada Lovelace</c> becomes <c>A.L.</c>.</summary>
    /// <param name="name">The name; its parts are the pieces between spaces and hyphens.</param>
    /// <returns>The first letter of each part, upper-cased, each followed by a full stop; the name as it is when no part starts with a letter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string Initials(string name)
    {
        var initials = Argument.NotNull(name, typeof(NameParts))
            .Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries)
            .Where(part => char.IsLetter(part[0]))
            .Select(part => char.ToUpperInvariant(part[0]) + ".");
        var text = string.Concat(initials);
        return text.Length == 0 ? name : text;
    }
}
