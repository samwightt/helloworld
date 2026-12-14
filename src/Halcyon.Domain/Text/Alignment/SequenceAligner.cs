namespace Halcyon.Domain.Text.Alignment;

/// <summary>The result of aligning two sequences: both written out with gaps, the match line between them, and the score.</summary>
/// <param name="Top">The first sequence with <c>-</c> for each gap.</param>
/// <param name="Marks">Between the two: <c>|</c> where the letters match, <c>.</c> where they differ and a space opposite a gap.</param>
/// <param name="Bottom">The second sequence with <c>-</c> for each gap.</param>
/// <param name="Score">The total score of the alignment.</param>
internal sealed record SequenceAlignment(string Top, string Marks, string Bottom, int Score);

/// <summary>Global sequence alignment by the Needleman-Wunsch algorithm, the dynamic programme behind diff-like comparison in bioinformatics.</summary>
internal static class SequenceAligner
{
    /// <summary>The longest sequence accepted, keeping the score table small.</summary>
    public const int MaximumLength = 2000;

    /// <summary>Aligns two sequences end to end for the best total score.</summary>
    /// <param name="first">The first sequence.</param>
    /// <param name="second">The second sequence.</param>
    /// <param name="match">The score for equal letters.</param>
    /// <param name="mismatch">The score for different letters.</param>
    /// <param name="gap">The score for a letter facing a gap (normally negative).</param>
    /// <param name="ignoreCase">Whether letters that differ only in case count as equal.</param>
    /// <returns>An optimal alignment; when several tie, diagonal steps are preferred, then gaps in the second sequence, then gaps in the first.</returns>
    /// <exception cref="ArgumentException">A sequence is longer than <see cref="MaximumLength" />.</exception>
    public static SequenceAlignment Align(string first, string second, int match, int mismatch, int gap, bool ignoreCase)
    {
        if (first.Length > MaximumLength || second.Length > MaximumLength)
        {
            throw new ArgumentException($"Sequences can be at most {MaximumLength} characters long.");
        }

        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        bool Same(int i, int j) => string.Equals(first[i].ToString(), second[j].ToString(), comparison);
        var score = new int[first.Length + 1, second.Length + 1];
        for (var i = 1; i <= first.Length; i++)
        {
            score[i, 0] = i * gap;
        }

        for (var j = 1; j <= second.Length; j++)
        {
            score[0, j] = j * gap;
        }

        for (var i = 1; i <= first.Length; i++)
        {
            for (var j = 1; j <= second.Length; j++)
            {
                score[i, j] = Math.Max(score[i - 1, j - 1] + (Same(i - 1, j - 1) ? match : mismatch), Math.Max(score[i - 1, j] + gap, score[i, j - 1] + gap));
            }
        }

        return Trace(first, second, score, gap, Same, match, mismatch);
    }

    private static SequenceAlignment Trace(string first, string second, int[,] score, int gap, Func<int, int, bool> same, int match, int mismatch)
    {
        var (top, marks, bottom) = (new List<char>(), new List<char>(), new List<char>());
        var (row, column) = (first.Length, second.Length);
        while (row > 0 || column > 0)
        {
            if (row > 0 && column > 0 && score[row, column] == score[row - 1, column - 1] + (same(row - 1, column - 1) ? match : mismatch))
            {
                (top, marks, bottom) = (Add(top, first[row - 1]), Add(marks, same(row - 1, column - 1) ? '|' : '.'), Add(bottom, second[column - 1]));
                (row, column) = (row - 1, column - 1);
            }
            else if (row > 0 && score[row, column] == score[row - 1, column] + gap)
            {
                (top, marks, bottom) = (Add(top, first[row - 1]), Add(marks, ' '), Add(bottom, '-'));
                row--;
            }
            else
            {
                (top, marks, bottom) = (Add(top, '-'), Add(marks, ' '), Add(bottom, second[column - 1]));
                column--;
            }
        }

        static string Text(List<char> reversed) => new(Enumerable.Reverse(reversed).ToArray());
        return new SequenceAlignment(Text(top), Text(marks), Text(bottom), score[first.Length, second.Length]);
    }

    private static List<char> Add(List<char> list, char value)
    {
        list.Add(value);
        return list;
    }
}
