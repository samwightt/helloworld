namespace Halcyon.Domain.Text.Barcodes;

/// <summary>The Code 39 barcode: each character is nine bars and spaces, three of them wide.</summary>
internal static class Code39
{
    /// <summary>The characters that can be encoded (the start and stop mark <c>*</c> is added automatically).</summary>
    public const string Characters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%";

    private const char Delimiter = '*';

    // Nine elements per character, bar first then alternating space and bar; 1 is wide and 0 is narrow.
    private static readonly Dictionary<char, string> Patterns = new()
    {
        ['0'] = "000110100", ['1'] = "100100001", ['2'] = "001100001", ['3'] = "101100000", ['4'] = "000110001",
        ['5'] = "100110000", ['6'] = "001110000", ['7'] = "000100101", ['8'] = "100100100", ['9'] = "001100100",
        ['A'] = "100001001", ['B'] = "001001001", ['C'] = "101001000", ['D'] = "000011001", ['E'] = "100011000",
        ['F'] = "001011000", ['G'] = "000001101", ['H'] = "100001100", ['I'] = "001001100", ['J'] = "000011100",
        ['K'] = "100000011", ['L'] = "001000011", ['M'] = "101000010", ['N'] = "000010011", ['O'] = "100010010",
        ['P'] = "001010010", ['Q'] = "000000111", ['R'] = "100000110", ['S'] = "001000110", ['T'] = "000010110",
        ['U'] = "110000001", ['V'] = "011000001", ['W'] = "111000000", ['X'] = "010010001", ['Y'] = "110010000",
        ['Z'] = "011010000", ['-'] = "010000101", ['.'] = "110000100", [' '] = "011000100", ['$'] = "010101000",
        ['/'] = "010100010", ['+'] = "010001010", ['%'] = "000101010", [Delimiter] = "010010100",
    };

    /// <summary>Gets the nine-element pattern for a character.</summary>
    /// <param name="character">A character from <see cref="Characters" /> or the <c>*</c> delimiter.</param>
    /// <returns>Nine digits, 1 for a wide element and 0 for a narrow one, starting with a bar.</returns>
    /// <exception cref="ArgumentException">The character cannot be encoded.</exception>
    public static string PatternOf(char character) =>
        Patterns.TryGetValue(character, out var pattern) ? pattern : throw new ArgumentException($"'{character}' cannot be written in Code 39.");

    /// <summary>Encodes text as a row of bars and spaces.</summary>
    /// <param name="text">The text; letters may be any case.</param>
    /// <param name="scale">How many columns a narrow element takes (a wide one takes three times as many).</param>
    /// <returns>The row, <see langword="true" /> for a bar column and <see langword="false" /> for a space, from the start mark to the stop mark with a narrow space between characters.</returns>
    /// <exception cref="ArgumentException">The text is empty or has a character that cannot be encoded.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scale" /> is less than 1.</exception>
    public static IReadOnlyList<bool> Encode(string text, int scale)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(scale, 1);
        if (string.IsNullOrEmpty(text))
        {
            throw new ArgumentException("There is nothing to encode.", nameof(text));
        }

        var columns = new List<bool>();
        foreach (var character in Delimiter + text.ToUpperInvariant() + Delimiter)
        {
            if (columns.Count > 0)
            {
                columns.AddRange(Enumerable.Repeat(false, scale));
            }

            var pattern = PatternOf(character);
            for (var element = 0; element < pattern.Length; element++)
            {
                columns.AddRange(Enumerable.Repeat(element % 2 == 0, (pattern[element] == '1' ? 3 : 1) * scale));
            }
        }

        return columns;
    }

    /// <summary>Draws a barcode.</summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="scale">The width of a narrow element in columns.</param>
    /// <param name="height">How many lines tall the bars are.</param>
    /// <param name="bar">The character a bar is drawn with.</param>
    /// <returns>The lines of the drawing, with a two-column blank margin either side.</returns>
    /// <exception cref="ArgumentException">The text is empty or has a character that cannot be encoded.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scale" /> or <paramref name="height" /> is less than 1.</exception>
    public static IReadOnlyList<string> Render(string text, int scale, int height, char bar)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        var line = "  " + new string(Encode(text, scale).Select(isBar => isBar ? bar : ' ').ToArray());
        return Enumerable.Repeat(line, height).ToList();
    }
}
