using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Painting;

/// <summary>Colours text with ANSI 24-bit escape codes, sweeping smoothly through a range of hues from its start to its end, or removes such codes again.</summary>
internal static partial class TextPainter
{
    private const string Reset = "\u001b[0m";

    /// <summary>Colours <paramref name="text" />.</summary>
    /// <param name="text">The text; whitespace and line breaks are left uncoloured and in place.</param>
    /// <param name="scheme">The hues to sweep through.</param>
    /// <param name="unit">How much text shares a colour.</param>
    /// <returns>The text with each unit wrapped in a foreground colour code and a reset; the text unchanged when it has nothing visible.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static string Paint(string text, PaintScheme scheme, PaintUnit unit)
    {
        ArgumentNullException.ThrowIfNull(text);
        var pieces = Pieces(text, unit).ToList();
        var coloured = pieces.Count(piece => piece.Visible);
        var (from, to) = Hues(scheme);
        var result = new StringBuilder(text.Length * 8);
        var index = 0;
        foreach (var (piece, visible) in pieces)
        {
            if (!visible)
            {
                result.Append(piece);
                continue;
            }

            var position = coloured == 1 ? 0 : (double)index / (coloured - 1);
            var (red, green, blue) = FromHue(from + (to - from) * position);
            result.Append(CultureInfo.InvariantCulture, $"\u001b[38;2;{red};{green};{blue}m{piece}{Reset}");
            index++;
        }

        return result.ToString();
    }

    /// <summary>Removes ANSI colour and style codes.</summary>
    /// <param name="text">Text that may contain codes of the form <c>ESC [ ... m</c>.</param>
    /// <returns>The text without them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static string Strip(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return AnsiCode().Replace(text, string.Empty);
    }

    private static IEnumerable<(string Text, bool Visible)> Pieces(string text, PaintUnit unit)
    {
        var pattern = unit switch
        {
            PaintUnit.Words => WordRuns(),
            PaintUnit.Lines => LineRuns(),
            _ => CharacterRuns(),
        };
        var position = 0;
        foreach (Match match in pattern.Matches(text))
        {
            if (match.Index > position)
            {
                yield return (text[position..match.Index], false);
            }

            yield return (match.Value, true);
            position = match.Index + match.Length;
        }

        if (position < text.Length)
        {
            yield return (text[position..], false);
        }
    }

    private static (double From, double To) Hues(PaintScheme scheme) => scheme switch
    {
        PaintScheme.Fire => (0, 60),
        PaintScheme.Ocean => (180, 240),
        PaintScheme.Forest => (70, 160),
        _ => (0, 300),
    };

    private static (int Red, int Green, int Blue) FromHue(double hue)
    {
        var sector = hue / 60 % 6;
        var fraction = sector - Math.Floor(sector);
        var (red, green, blue) = (int)Math.Floor(sector) switch
        {
            0 => (1.0, fraction, 0.0),
            1 => (1 - fraction, 1.0, 0.0),
            2 => (0.0, 1.0, fraction),
            3 => (0.0, 1 - fraction, 1.0),
            4 => (fraction, 0.0, 1.0),
            _ => (1.0, 0.0, 1 - fraction),
        };
        return ((int)Math.Round(red * 255), (int)Math.Round(green * 255), (int)Math.Round(blue * 255));
    }

    [GeneratedRegex(@"\P{Z}(?<!\s)[\p{M}‍️]*", RegexOptions.None)]
    private static partial Regex CharacterRuns();

    [GeneratedRegex(@"\S+")]
    private static partial Regex WordRuns();

    [GeneratedRegex(@"[^\r\n]+")]
    private static partial Regex LineRuns();

    [GeneratedRegex("\u001b\\[[0-9;]*m")]
    private static partial Regex AnsiCode();
}
