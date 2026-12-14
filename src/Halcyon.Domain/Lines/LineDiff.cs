namespace Halcyon.Domain.Lines;

/// <summary>How a line figures in a diff.</summary>
internal enum DiffKind
{
    /// <summary>The line is in both texts.</summary>
    Same,

    /// <summary>The line is only in the first text.</summary>
    Removed,

    /// <summary>The line is only in the second text.</summary>
    Added,
}

/// <summary>One line of a diff.</summary>
/// <param name="Kind">How the line figures in the diff.</param>
/// <param name="Text">The line's text.</param>
internal sealed record DiffLine(DiffKind Kind, string Text);

/// <summary>
/// A line-by-line difference between two texts, built on their longest common subsequence.
/// </summary>
internal static class LineDiff
{
    /// <summary>The most lines either text may have.</summary>
    public const int MostLines = 3000;

    /// <summary>
    /// Compares two lists of lines.
    /// </summary>
    /// <param name="before">The first text's lines.</param>
    /// <param name="after">The second text's lines.</param>
    /// <returns>Every line of both texts in order, each marked as shared, removed or added.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">A text has more than <see cref="MostLines" /> lines.</exception>
    public static IReadOnlyList<DiffLine> Compute(IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        if (before.Count > MostLines || after.Count > MostLines)
        {
            throw new ArgumentException($"Each text may have at most {MostLines} lines.");
        }

        var prefix = 0;
        while (prefix < before.Count && prefix < after.Count && before[prefix] == after[prefix])
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < before.Count - prefix && suffix < after.Count - prefix && before[^(suffix + 1)] == after[^(suffix + 1)])
        {
            suffix++;
        }

        var n = before.Count - prefix - suffix;
        var m = after.Count - prefix - suffix;
        var common = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
        {
            for (var j = m - 1; j >= 0; j--)
            {
                common[i, j] = before[prefix + i] == after[prefix + j] ? common[i + 1, j + 1] + 1 : Math.Max(common[i + 1, j], common[i, j + 1]);
            }
        }

        var result = new List<DiffLine>();
        result.AddRange(before.Take(prefix).Select(line => new DiffLine(DiffKind.Same, line)));
        int a = 0, b = 0;
        while (a < n || b < m)
        {
            if (a < n && b < m && before[prefix + a] == after[prefix + b])
            {
                result.Add(new DiffLine(DiffKind.Same, before[prefix + a]));
                a++;
                b++;
            }
            else if (a < n && (b == m || common[a + 1, b] >= common[a, b + 1]))
            {
                result.Add(new DiffLine(DiffKind.Removed, before[prefix + a++]));
            }
            else
            {
                result.Add(new DiffLine(DiffKind.Added, after[prefix + b++]));
            }
        }

        result.AddRange(before.Skip(before.Count - suffix).Select(line => new DiffLine(DiffKind.Same, line)));
        return result;
    }
}
