using System.Text;

namespace Halcyon.Domain.Generation.Prose;

/// <summary>Draws text as big block letters, five rows tall, from a built-in font of letters, digits and a few marks.</summary>
internal static class BlockLetters
{
    /// <summary>The height of every letter, in rows.</summary>
    public const int Height = 5;

    /// <summary>The most blank columns between letters.</summary>
    public const int MostSpacing = 10;

    private const int Width = 5;
    private const int SpaceWidth = 3;

    private static readonly Dictionary<char, string[]> Font = new()
    {
        ['A'] = [" ### ", "#   #", "#####", "#   #", "#   #"],
        ['B'] = ["#### ", "#   #", "#### ", "#   #", "#### "],
        ['C'] = [" ####", "#    ", "#    ", "#    ", " ####"],
        ['D'] = ["#### ", "#   #", "#   #", "#   #", "#### "],
        ['E'] = ["#####", "#    ", "#### ", "#    ", "#####"],
        ['F'] = ["#####", "#    ", "#### ", "#    ", "#    "],
        ['G'] = [" ####", "#    ", "#  ##", "#   #", " ####"],
        ['H'] = ["#   #", "#   #", "#####", "#   #", "#   #"],
        ['I'] = ["#####", "  #  ", "  #  ", "  #  ", "#####"],
        ['J'] = ["  ###", "   # ", "   # ", "#  # ", " ##  "],
        ['K'] = ["#   #", "#  # ", "###  ", "#  # ", "#   #"],
        ['L'] = ["#    ", "#    ", "#    ", "#    ", "#####"],
        ['M'] = ["#   #", "## ##", "# # #", "#   #", "#   #"],
        ['N'] = ["#   #", "##  #", "# # #", "#  ##", "#   #"],
        ['O'] = [" ### ", "#   #", "#   #", "#   #", " ### "],
        ['P'] = ["#### ", "#   #", "#### ", "#    ", "#    "],
        ['Q'] = [" ### ", "#   #", "# # #", "#  # ", " ## #"],
        ['R'] = ["#### ", "#   #", "#### ", "#  # ", "#   #"],
        ['S'] = [" ####", "#    ", " ### ", "    #", "#### "],
        ['T'] = ["#####", "  #  ", "  #  ", "  #  ", "  #  "],
        ['U'] = ["#   #", "#   #", "#   #", "#   #", " ### "],
        ['V'] = ["#   #", "#   #", "#   #", " # # ", "  #  "],
        ['W'] = ["#   #", "#   #", "# # #", "## ##", "#   #"],
        ['X'] = ["#   #", " # # ", "  #  ", " # # ", "#   #"],
        ['Y'] = ["#   #", " # # ", "  #  ", "  #  ", "  #  "],
        ['Z'] = ["#####", "   # ", "  #  ", " #   ", "#####"],
        ['0'] = [" ### ", "#  ##", "# # #", "##  #", " ### "],
        ['1'] = ["  #  ", " ##  ", "  #  ", "  #  ", " ### "],
        ['2'] = [" ### ", "#   #", "  ## ", " #   ", "#####"],
        ['3'] = ["#### ", "    #", " ### ", "    #", "#### "],
        ['4'] = ["#  # ", "#  # ", "#####", "   # ", "   # "],
        ['5'] = ["#####", "#    ", "#### ", "    #", "#### "],
        ['6'] = [" ### ", "#    ", "#### ", "#   #", " ### "],
        ['7'] = ["#####", "    #", "   # ", "  #  ", "  #  "],
        ['8'] = [" ### ", "#   #", " ### ", "#   #", " ### "],
        ['9'] = [" ### ", "#   #", " ####", "    #", " ### "],
        ['!'] = ["  #  ", "  #  ", "  #  ", "     ", "  #  "],
        ['?'] = [" ### ", "#   #", "  ## ", "     ", "  #  "],
        ['.'] = ["     ", "     ", "     ", "     ", "  #  "],
        ['-'] = ["     ", "     ", " ### ", "     ", "     "],
    };

    /// <summary>The characters the font can draw besides the space, in a stable order.</summary>
    public static string Characters { get; } = new(Font.Keys.OrderBy(key => key).ToArray());

    /// <summary>Draws one line of text; letters may be in either case.</summary>
    /// <param name="text">The text; it may contain spaces, which draw as a gap.</param>
    /// <param name="fill">The character each filled cell is drawn with.</param>
    /// <param name="spacing">Blank columns between letters, from 0 to <see cref="MostSpacing"/>.</param>
    /// <param name="maxWidth">When greater than 0, the widest a row of letters may be: words move to a new row (separated by a blank line) when they would not fit. A single word wider than this is not split.</param>
    /// <returns>The rows of the drawing joined by <c>\n</c>, with no trailing spaces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="spacing"/> is out of range, or <paramref name="maxWidth"/> is negative.</exception>
    /// <exception cref="ArgumentException">The text has a character the font cannot draw, or <paramref name="fill"/> is a space or control character.</exception>
    public static string Draw(string text, char fill, int spacing, int maxWidth)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (spacing is < 0 or > MostSpacing)
        {
            throw new ArgumentOutOfRangeException(nameof(spacing), spacing, $"Use between 0 and {MostSpacing} blank columns.");
        }

        if (maxWidth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxWidth), maxWidth, "The width cannot be negative.");
        }

        if (char.IsWhiteSpace(fill) || char.IsControl(fill))
        {
            throw new ArgumentException("The fill character must be visible.", nameof(fill));
        }

        var upper = text.ToUpperInvariant();
        foreach (var c in upper)
        {
            if (c != ' ' && !Font.ContainsKey(c))
            {
                throw new ArgumentException($"Cannot draw '{c}'. The font has letters, digits, space and {string.Join(' ', "!?.-".ToCharArray())}.", nameof(text));
            }
        }

        var groups = new List<List<string>> { new() };
        var rowWidth = 0;
        foreach (var word in upper.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var wordWidth = WidthOf(word, spacing);
            var needed = groups[^1].Count == 0 ? wordWidth : rowWidth + SpaceWidth + spacing + wordWidth;
            if (maxWidth > 0 && groups[^1].Count > 0 && needed > maxWidth)
            {
                groups.Add([]);
                needed = wordWidth;
            }

            groups[^1].Add(word);
            rowWidth = needed;
        }

        return string.Join("\n\n", groups.Where(group => group.Count > 0).Select(group => DrawRow(group, fill, spacing)));
    }

    private static int WidthOf(string word, int spacing) => (word.Length * Width) + ((word.Length - 1) * spacing);

    private static string DrawRow(List<string> words, char fill, int spacing)
    {
        var rows = new StringBuilder[Height];
        for (var row = 0; row < Height; row++)
        {
            rows[row] = new StringBuilder();
        }

        for (var index = 0; index < words.Count; index++)
        {
            if (index > 0)
            {
                foreach (var row in rows)
                {
                    row.Append(' ', SpaceWidth + spacing);
                }
            }

            var word = words[index];
            for (var letter = 0; letter < word.Length; letter++)
            {
                for (var row = 0; row < Height; row++)
                {
                    if (letter > 0)
                    {
                        rows[row].Append(' ', spacing);
                    }

                    rows[row].Append(Font[word[letter]][row].Replace('#', fill));
                }
            }
        }

        return string.Join('\n', rows.Select(row => row.ToString().TrimEnd()));
    }
}
