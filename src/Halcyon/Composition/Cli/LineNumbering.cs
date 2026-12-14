using System.Globalization;

namespace Halcyon.Composition.Cli;

/// <summary>How lines are numbered when a request prints several.</summary>
public enum LineNumbering
{
    /// <summary>Lines are not numbered.</summary>
    None,

    /// <summary>Lines read <c>1. Hello</c>.</summary>
    Dot,

    /// <summary>Lines read <c>1) Hello</c>.</summary>
    Paren,

    /// <summary>Lines read <c>[1] Hello</c>.</summary>
    Bracket,

    /// <summary>Lines read <c>iii. Hello</c>, in lower-case Roman numerals.</summary>
    Roman,

    /// <summary>Lines read <c>c. Hello</c>, in lower-case letters (<c>a</c> to <c>z</c>, then <c>aa</c>, <c>ab</c> and so on, like a spreadsheet's columns).</summary>
    Letter,

    /// <summary>Lines read <c>#1 Hello</c>.</summary>
    Hash,

    /// <summary>Lines read <c>1: Hello</c>.</summary>
    Colon,

    /// <summary>Lines read <c>III. Hello</c>, in upper-case Roman numerals.</summary>
    UpperRoman,

    /// <summary>Lines read <c>C. Hello</c>, in upper-case letters (<c>A</c> to <c>Z</c>, then <c>AA</c> and so on).</summary>
    UpperLetter,

    /// <summary>Lines read <c>07. Hello</c>: the number is padded with zeros to two digits so a list up to 99 lines lines up.</summary>
    Padded,

    /// <summary>Lines read <c>3 - Hello</c>.</summary>
    Dash,

    /// <summary>Lines read <c>3/ Hello</c>.</summary>
    Slash,

    /// <summary>Lines read <c>3&gt; Hello</c>.</summary>
    Arrow,

    /// <summary>Lines read <c>3| Hello</c>.</summary>
    Pipe,

    /// <summary>Lines read <c>3* Hello</c>.</summary>
    Star,

    /// <summary>Lines read <c>3+ Hello</c>.</summary>
    Plus,

    /// <summary>Lines read <c>3= Hello</c>.</summary>
    EqualsSign,

    /// <summary>Lines read <c>3~ Hello</c>.</summary>
    Tilde,

    /// <summary>Lines read <c>3^ Hello</c>.</summary>
    Caret,

    /// <summary>Lines read <c>3% Hello</c>.</summary>
    Percent,

    /// <summary>Lines read <c>3@ Hello</c>.</summary>
    At,

    /// <summary>Lines read <c>3$ Hello</c>.</summary>
    Dollar,

    /// <summary>Lines read <c>3! Hello</c>.</summary>
    Bang,
}

/// <summary>What each numbering puts in front of a line.</summary>
internal static class LineNumberings
{
    /// <summary>The numberings that are just the plain number followed by a mark, and the mark each one uses; adding such a style is one row here.</summary>
    private static readonly Dictionary<LineNumbering, string> AfterDigits = new()
    {
        [LineNumbering.Dot] = ". ",
        [LineNumbering.Paren] = ") ",
        [LineNumbering.Colon] = ": ",
        [LineNumbering.Arrow] = "> ",
        [LineNumbering.Slash] = "/ ",
        [LineNumbering.Dash] = " - ",
        [LineNumbering.Pipe] = "| ",
        [LineNumbering.Star] = "* ",
        [LineNumbering.Plus] = "+ ",
        [LineNumbering.EqualsSign] = "= ",
        [LineNumbering.Tilde] = "~ ",
        [LineNumbering.Caret] = "^ ",
        [LineNumbering.Percent] = "% ",
        [LineNumbering.At] = "@ ",
        [LineNumbering.Dollar] = "$ ",
        [LineNumbering.Bang] = "! ",
    };

    /// <summary>Words the number of a line in a numbering.</summary>
    /// <param name="numbering">How lines are numbered.</param>
    /// <param name="number">The line's number, counting from 1.</param>
    /// <param name="width">How many digits the number is padded to with leading zeros, for the styles that write the number in digits (1 means no padding); Roman numerals and letters ignore it.</param>
    /// <returns>For example <c>3. </c>, or <c>003. </c> with a width of 3; nothing when lines are not numbered.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number"/> or <paramref name="width"/> is less than 1, or <paramref name="numbering"/> is not a known numbering.</exception>
    public static string Prefix(this LineNumbering numbering, int number, int width = 1)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), number, "Lines are numbered from 1.");
        }

        if (width < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Numbers are at least one digit wide.");
        }

        var digits = number.ToString("D" + width.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        if (AfterDigits.TryGetValue(numbering, out var suffix))
        {
            return digits + suffix;
        }

        return numbering switch
        {
            LineNumbering.None => "",
            LineNumbering.Bracket => "[" + digits + "] ",
            LineNumbering.Roman => ToRoman(number) + ". ",
            LineNumbering.Letter => ToLetters(number) + ". ",
            LineNumbering.Hash => "#" + digits + " ",
            LineNumbering.UpperRoman => ToRoman(number).ToUpperInvariant() + ". ",
            LineNumbering.UpperLetter => ToLetters(number).ToUpperInvariant() + ". ",
            LineNumbering.Padded => number.ToString("D" + Math.Max(2, width).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) + ". ",
            _ => throw new ArgumentOutOfRangeException(nameof(numbering), numbering, "That is not a known way to number lines."),
        };
    }

    /// <summary>Writes a number as lower-case letters in bijective base 26.</summary>
    /// <param name="number">The number, at least 1.</param>
    /// <returns>For example <c>a</c> for 1, <c>z</c> for 26, <c>aa</c> for 27.</returns>
    private static string ToLetters(int number)
    {
        var letters = new System.Text.StringBuilder();
        while (number > 0)
        {
            number--;
            letters.Insert(0, (char)('a' + (number % 26)));
            number /= 26;
        }

        return letters.ToString();
    }

    /// <summary>The Roman numeral values, largest first, with the letters that write them.</summary>
    private static readonly (int Value, string Letters)[] RomanDigits =
        [(1000, "m"), (900, "cm"), (500, "d"), (400, "cd"), (100, "c"), (90, "xc"), (50, "l"), (40, "xl"), (10, "x"), (9, "ix"), (5, "v"), (4, "iv"), (1, "i")];

    /// <summary>Writes a number in lower-case Roman numerals.</summary>
    /// <param name="number">The number, at least 1; numbers past 3999 simply repeat <c>m</c>.</param>
    /// <returns>For example <c>xiv</c> for 14.</returns>
    private static string ToRoman(int number)
    {
        var text = new System.Text.StringBuilder();
        foreach (var (value, letters) in RomanDigits)
        {
            while (number >= value)
            {
                text.Append(letters);
                number -= value;
            }
        }

        return text.ToString();
    }
}
