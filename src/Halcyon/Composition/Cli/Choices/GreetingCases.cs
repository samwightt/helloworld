using Halcyon.Composition.Cli;
using System.Globalization;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The named letter cases a user may pick with <c>--case</c>, each a rule for rewriting a word.</summary>
internal static class GreetingCases
{
    /// <summary>The cases, in the order they are listed in messages.</summary>
    private static readonly NamedTable<Func<string, string>> Table = new(
        ("upper", text => text.ToUpperInvariant()),
        ("lower", text => text.ToLowerInvariant()),
        ("title", text => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant())),
        ("swap", text => string.Concat(text.Select(letter => char.IsUpper(letter) ? char.ToLowerInvariant(letter) : char.ToUpperInvariant(letter)))),
        ("mocking", Mock),
        ("snake", text => Join(text, '_')),
        ("kebab", text => Join(text, '-')),
        ("camel", text => Capitalised(text, keepFirstLower: true)),
        ("pascal", text => Capitalised(text, keepFirstLower: false)),
        ("reverse", Reverse),
        ("sentence", Sentence));

    /// <summary>Writes text in sentence case: everything lower case except the first letter.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text lower-cased with its first letter upper-cased: <c>Good morning</c> for <c>GOOD MORNING</c>.</returns>
    private static string Sentence(string text)
    {
        var lower = text.ToLowerInvariant();
        var first = lower.IndexOf(lower.FirstOrDefault(char.IsLetter));
        return first < 0 || !char.IsLetter(lower[first]) ? lower : lower[..first] + char.ToUpperInvariant(lower[first]) + lower[(first + 1)..];
    }

    /// <summary>Writes text back to front, keeping each visible character (with its accents) whole.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text's text elements in reverse order: <c>olleH</c> for <c>Hello</c>.</returns>
    private static string Reverse(string text)
    {
        var elements = new List<string>();
        var enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(text);
        while (enumerator.MoveNext())
        {
            elements.Add((string)enumerator.Current);
        }

        elements.Reverse();
        return string.Concat(elements);
    }

    /// <summary>Writes text in alternating case, lower first, counting only letters: <c>hElLo</c>.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <returns>The text with its letters alternately lower and upper case; other characters are kept and not counted.</returns>
    private static string Mock(string text)
    {
        var letters = 0;
        return string.Concat(text.Select(character =>
            char.IsLetter(character)
                ? (letters++ % 2 == 0 ? char.ToLowerInvariant(character) : char.ToUpperInvariant(character))
                : character));
    }

    /// <summary>Lower-cases text and joins its words with a character.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <param name="joiner">What goes between the words.</param>
    /// <returns>The words (the pieces between spaces), lower-cased and joined: <c>good_morning</c> for <c>Good morning</c>.</returns>
    private static string Join(string text, char joiner) =>
        string.Join(joiner, text.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Lower-cases text, capitalises its words and runs them together: <c>goodMorning</c> or <c>GoodMorning</c>.</summary>
    /// <param name="text">The text to rewrite.</param>
    /// <param name="keepFirstLower">Whether the first word stays all lower case (camel) or is capitalised too (Pascal).</param>
    /// <returns>The words (the pieces between spaces) joined without a separator; empty when there are no words.</returns>
    private static string Capitalised(string text, bool keepFirstLower)
    {
        var words = text.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(words.Select((word, index) =>
            index == 0 && keepFirstLower ? word : char.ToUpperInvariant(word[0]) + word[1..]));
    }

    /// <summary>The case names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the rewriting rule a case name stands for.</summary>
    /// <param name="name">The case name, in any case.</param>
    /// <param name="rule">The rule, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<string, string> rule) => Table.TryFind(name, out rule);
}
