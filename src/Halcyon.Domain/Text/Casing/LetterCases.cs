using System.Globalization;

namespace Halcyon.Domain.Text.Casing;

/// <summary>The ways text can be rewritten in another letter case; each is a function from text to text, so callers choose one and apply it.</summary>
internal static class LetterCases
{
    /// <summary>The cases by name, in the order they are listed in messages.</summary>
    private static readonly (string Name, Func<string, string> Rule)[] Catalogue =
    [
        ("upper", Upper), ("lower", Lower), ("title", Title), ("swap", Swap), ("mocking", Mocking), ("snake", Snake),
        ("kebab", Kebab), ("camel", Camel), ("pascal", Pascal), ("reverse", Reverse), ("sentence", Sentence), ("train", Train), ("constant", Constant), ("dot", Dot), ("spaced", Spaced), ("slash", Slash), ("cobol", Cobol), ("flat", Flat), ("pascal-snake", PascalSnake), ("pipe", Pipe), ("upper-dot", UpperDot), ("colon", Colon),
    ];

    /// <summary>The names of the cases, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = Catalogue.Select(entry => entry.Name).ToArray();

    /// <summary>Finds the rewriting rule a case name stands for; this is what a template's <c>{name:upper}</c> modifier uses.</summary>
    /// <param name="name">The case name, in any case.</param>
    /// <param name="rule">The rule, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<string, string> rule)
    {
        Argument.NotNull(name, typeof(LetterCases));
        foreach (var entry in Catalogue)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                rule = entry.Rule;
                return true;
            }
        }

        rule = static text => text;
        return false;
    }

    /// <summary>Writes every letter in capitals.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text in upper case: <c>HELLO</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Upper(string text) => Argument.NotNull(text, typeof(LetterCases)).ToUpperInvariant();

    /// <summary>Writes every letter in small letters.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text in lower case: <c>hello</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Lower(string text) => Argument.NotNull(text, typeof(LetterCases)).ToLowerInvariant();

    /// <summary>Capitalises each word and lower-cases the rest.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text in title case: <c>Good Morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Title(string text) => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Lower(text));

    /// <summary>Flips the case of every letter.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text with capitals made small and small letters capitals: <c>hELLO</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Swap(string text) =>
        string.Concat(Argument.NotNull(text, typeof(LetterCases)).Select(letter => char.IsUpper(letter) ? char.ToLowerInvariant(letter) : char.ToUpperInvariant(letter)));

    /// <summary>Writes text in alternating case, lower first, counting only letters: <c>hElLo</c>.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text with its letters alternately lower and upper case; other characters are kept and not counted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Mocking(string text)
    {
        var letters = 0;
        return string.Concat(Argument.NotNull(text, typeof(LetterCases)).Select(character =>
            char.IsLetter(character)
                ? (letters++ % 2 == 0 ? char.ToLowerInvariant(character) : char.ToUpperInvariant(character))
                : character));
    }

    /// <summary>Lower-cases the words and joins them with underscores.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good_morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Snake(string text) => Join(text, '_');

    /// <summary>Upper-cases the words and joins them with underscores.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>GOOD_MORNING</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Constant(string text) =>
        string.Join('_', Words(text).Select(word => word.ToUpperInvariant()));

    /// <summary>Lower-cases the words and runs them together with nothing between them.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>goodmorning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Flat(string text) =>
        string.Concat(Words(text));

    /// <summary>Upper-cases the words and joins them with hyphens.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>GOOD-MORNING</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Cobol(string text) =>
        string.Join('-', Words(text).Select(word => word.ToUpperInvariant()));

    /// <summary>Lower-cases the words and joins them with full stops.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good.morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Dot(string text) => Join(text, '.');

    /// <summary>Lower-cases the words and joins them with slashes, like the parts of a path.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good/morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Slash(string text) => Join(text, '/');

    /// <summary>Upper-cases the words and joins them with full stops.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>GOOD.MORNING</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string UpperDot(string text) =>
        string.Join('.', Words(text).Select(word => word.ToUpperInvariant()));

    /// <summary>Lower-cases the words and joins them with vertical bars.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good|morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Pipe(string text) => Join(text, '|');

    /// <summary>Lower-cases the words and joins them with colons.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good:morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Colon(string text) => Join(text, ':');

    /// <summary>Lower-cases the words and joins them with hyphens.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>good-morning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Kebab(string text) => Join(text, '-');

    /// <summary>Capitalises the words after the first and runs them together.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>goodMorning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Camel(string text) => Capitalised(text, keepFirstLower: true);

    /// <summary>Capitalises every word and runs them together.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>GoodMorning</c> for <c>Good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Pascal(string text) => Capitalised(text, keepFirstLower: false);

    /// <summary>Capitalises every word and joins them with hyphens.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>Good-Morning</c> for <c>good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Train(string text) =>
        string.Join('-', Words(text).Select(Capital));

    /// <summary>Capitalises every word and joins them with underscores.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns><c>Good_Morning</c> for <c>good morning</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string PascalSnake(string text) =>
        string.Join('_', Words(text).Select(Capital));

    /// <summary>Writes text back to front, keeping each visible character (with its accents) whole.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text's text elements in reverse order: <c>olleH</c> for <c>Hello</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Reverse(string text)
    {
        var elements = new List<string>();
        var enumerator = StringInfo.GetTextElementEnumerator(Argument.NotNull(text, typeof(LetterCases)));
        while (enumerator.MoveNext())
        {
            elements.Add((string)enumerator.Current);
        }

        elements.Reverse();
        return string.Concat(elements);
    }

    /// <summary>Puts a space between every visible character, keeping each (with its accents) whole.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text's text elements separated by single spaces: <c>H e l l o</c> for <c>Hello</c>; a space in the text becomes three.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Spaced(string text)
    {
        var elements = new List<string>();
        var enumerator = StringInfo.GetTextElementEnumerator(Argument.NotNull(text, typeof(LetterCases)));
        while (enumerator.MoveNext())
        {
            elements.Add((string)enumerator.Current);
        }

        return string.Join(' ', elements);
    }

    /// <summary>Writes text in sentence case: everything lower case except the first letter.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text lower-cased with its first letter upper-cased: <c>Good morning</c> for <c>GOOD MORNING</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Sentence(string text)
    {
        var lower = Lower(text);
        var first = lower.IndexOf(lower.FirstOrDefault(char.IsLetter));
        return first < 0 || !char.IsLetter(lower[first]) ? lower : lower[..first] + char.ToUpperInvariant(lower[first]) + lower[(first + 1)..];
    }

    /// <summary>Splits text into its words, the pieces between spaces.</summary>
    private static string[] Words(string text) =>
        Lower(text).Split(' ', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Upper-cases the first letter of a word.</summary>
    private static string Capital(string word) => char.ToUpperInvariant(word[0]) + word[1..];

    /// <summary>Lower-cases text and joins its words with a character.</summary>
    private static string Join(string text, char joiner) => string.Join(joiner, Words(text));

    /// <summary>Capitalises words and runs them together, optionally leaving the first all lower case.</summary>
    private static string Capitalised(string text, bool keepFirstLower) =>
        string.Concat(Words(text).Select((word, index) => index == 0 && keepFirstLower ? word : Capital(word)));
}
