namespace Halcyon.Domain.Text.BurrowsWheeler;

/// <summary>The Burrows–Wheeler transform: sorts every rotation of a text and keeps the last column, which clusters equal letters together.</summary>
internal static class BurrowsWheelerTransform
{
    /// <summary>The longest text accepted.</summary>
    public const int MostLength = 2000;

    /// <summary>Transforms a text.</summary>
    /// <param name="text">1 to <see cref="MostLength" /> characters.</param>
    /// <returns>The last column of the sorted rotations, and the row (counted from 0) that holds the original text.</returns>
    /// <exception cref="ArgumentException">The text is empty or too long.</exception>
    public static (string Last, int Row) Encode(string text)
    {
        var rotations = SortedRotations(text);
        var last = new string([.. rotations.Select(start => text[(start + text.Length - 1) % text.Length])]);
        return (last, Array.IndexOf(rotations, 0));
    }

    /// <summary>Lists the sorted rotations as text, one per row, for showing how the transform works.</summary>
    /// <param name="text">1 to <see cref="MostLength" /> characters.</param>
    /// <returns>Each rotation, in sorted order.</returns>
    /// <exception cref="ArgumentException">The text is empty or too long.</exception>
    public static IReadOnlyList<string> Matrix(string text) =>
        [.. SortedRotations(text).Select(start => string.Concat(text.AsSpan(start), text.AsSpan(0, start)))];

    /// <summary>Reverses the transform.</summary>
    /// <param name="last">The last column produced by <see cref="Encode" />.</param>
    /// <param name="row">The row holding the original text.</param>
    /// <returns>The original text.</returns>
    /// <exception cref="ArgumentException">The column is empty or too long.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="row" /> is not a row of the matrix.</exception>
    public static string Decode(string last, int row)
    {
        CheckLength(last);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, last.Length);
        var order = Enumerable.Range(0, last.Length).OrderBy(index => last[index]).ThenBy(index => index).ToArray();
        var result = new char[last.Length];
        var first = last.OrderBy(c => c).ToArray();
        var position = row;
        for (var index = 0; index < result.Length; index++)
        {
            result[index] = first[position];
            position = order[position];
        }

        return new string(result);
    }

    private static int[] SortedRotations(string text)
    {
        CheckLength(text);
        var starts = Enumerable.Range(0, text.Length).ToArray();
        Array.Sort(starts, (a, b) => Compare(text, a, b));
        return starts;
    }

    private static int Compare(string text, int a, int b)
    {
        for (var offset = 0; offset < text.Length; offset++)
        {
            var difference = text[(a + offset) % text.Length].CompareTo(text[(b + offset) % text.Length]);
            if (difference != 0)
            {
                return difference;
            }
        }

        return a.CompareTo(b);
    }

    private static void CheckLength(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length is 0 or > MostLength)
        {
            throw new ArgumentException($"The text must have 1 to {MostLength} characters.", nameof(text));
        }
    }
}
