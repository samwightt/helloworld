using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Text.Inspection;

/// <summary>Takes text apart one Unicode character at a time, so that look-alikes, invisible characters and encodings can be told apart.</summary>
internal static class CharacterInspector
{
    /// <summary>Describes every character (Unicode scalar value) of <paramref name="text" />.</summary>
    /// <param name="text">The text; a lone surrogate is reported as U+FFFD, as the runtime reads it.</param>
    /// <returns>One entry per character, in order; empty for empty text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<CharacterInfo> Describe(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.EnumerateRunes().Select(Describe).ToList();
    }

    /// <summary>Lays the descriptions out as aligned lines: code point, character, category and UTF-8 bytes.</summary>
    /// <param name="characters">The descriptions to lay out.</param>
    /// <returns>One line per character, with columns padded to line up and no trailing spaces.</returns>
    public static IReadOnlyList<string> Render(IReadOnlyList<CharacterInfo> characters)
    {
        var display = characters.Select(info => info.Display.Length).DefaultIfEmpty(0).Max();
        var category = characters.Select(info => info.Category.Length).DefaultIfEmpty(0).Max();
        return characters
            .Select(info => $"{info.CodePoint,-8} {info.Display.PadRight(display)} {info.Category.PadRight(category)} {info.Utf8}".TrimEnd())
            .ToList();
    }

    private static CharacterInfo Describe(Rune rune)
    {
        var category = Rune.GetUnicodeCategory(rune);
        Span<byte> bytes = stackalloc byte[4];
        var length = rune.EncodeToUtf8(bytes);
        return new CharacterInfo(
            $"U+{rune.Value:X4}",
            Display(rune, category),
            category.ToString(),
            string.Join(' ', bytes[..length].ToArray().Select(value => value.ToString("x2", CultureInfo.InvariantCulture))));
    }

    private static string Display(Rune rune, UnicodeCategory category) => rune.Value switch
    {
        '\n' => "\\n",
        '\r' => "\\r",
        '\t' => "\\t",
        ' ' => "␣",
        _ when category is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator
            or UnicodeCategory.ParagraphSeparator or UnicodeCategory.SpaceSeparator or UnicodeCategory.OtherNotAssigned
            or UnicodeCategory.PrivateUse or UnicodeCategory.Surrogate => $"\\u{{{rune.Value:x}}}",
        _ => rune.ToString(),
    };
}
