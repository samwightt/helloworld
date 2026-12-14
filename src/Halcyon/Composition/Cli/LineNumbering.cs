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
}

/// <summary>What each numbering puts in front of a line.</summary>
internal static class LineNumberings
{
    /// <summary>Words the number of a line in a numbering.</summary>
    /// <param name="numbering">How lines are numbered.</param>
    /// <param name="number">The line's number, counting from 1.</param>
    /// <returns>For example <c>3. </c>; nothing when lines are not numbered.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number"/> is less than 1, or <paramref name="numbering"/> is not a known numbering.</exception>
    public static string Prefix(this LineNumbering numbering, int number)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), number, "Lines are numbered from 1.");
        }

        var digits = number.ToString(CultureInfo.InvariantCulture);
        return numbering switch
        {
            LineNumbering.None => "",
            LineNumbering.Dot => digits + ". ",
            LineNumbering.Paren => digits + ") ",
            _ => throw new ArgumentOutOfRangeException(nameof(numbering), numbering, "That is not a known way to number lines."),
        };
    }
}
