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

    /// <summary>Tidies the spacing of a name: <c>Ada   Lovelace</c> becomes <c>Ada Lovelace</c>.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The name with every run of white space replaced by one space and none at either end.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string Tidied(string name) =>
        string.Join(' ', Argument.NotNull(name, typeof(NameParts)).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Writes a name surname first, as in a list: <c>Ada Lovelace</c> becomes <c>Lovelace, Ada</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The last word, a comma and the other words; the name as it is when it has a single word or ends with a space.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string SurnameFirst(string name)
    {
        var space = Argument.NotNull(name, typeof(NameParts)).LastIndexOf(' ');
        return space <= 0 || space == name.Length - 1 ? name : name[(space + 1)..] + ", " + name[..space].TrimEnd();
    }

    /// <summary>Writes the words of a name in the opposite order: <c>Ada Byron Lovelace</c> becomes <c>Lovelace Byron Ada</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The words last to first, separated by single spaces; the name as it is when it has fewer than two words.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string ReverseWords(string name)
    {
        var words = Argument.NotNull(name, typeof(NameParts)).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length < 2 ? name : string.Join(' ', words.Reverse());
    }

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

    /// <summary>Letters that do not decompose into a base letter and an accent, with the plain letters they are written as.</summary>
    private static readonly Dictionary<char, string> Plain = new()
    {
        ['\u00df'] = "ss", ['\u00f8'] = "o", ['\u00d8'] = "O", ['\u00e6'] = "ae", ['\u00c6'] = "AE",
        ['\u0111'] = "d", ['\u0110'] = "D", ['\u0142'] = "l", ['\u0141'] = "L", ['\u0153'] = "oe", ['\u0152'] = "OE",
    };

    /// <summary>Writes a name without accents: <c>Jos\u00e9 \u00c5ngstr\u00f6m</c> becomes <c>Jose Angstrom</c>.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The name with combining accents removed and letters such as <c>\u00df</c>, <c>\u00f8</c> and <c>\u00e6</c> written as plain letters; other characters, including letters of other scripts, are kept.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static string Unaccented(string name)
    {
        var plain = new System.Text.StringBuilder();
        foreach (var character in Argument.NotNull(name, typeof(NameParts)).Normalize(System.Text.NormalizationForm.FormD))
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            plain.Append(Plain.TryGetValue(character, out var replacement) ? replacement : character);
        }

        return plain.ToString().Normalize(System.Text.NormalizationForm.FormC);
    }
}
