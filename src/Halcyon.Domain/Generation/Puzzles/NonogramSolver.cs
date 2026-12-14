namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Solves nonograms by repeatedly working out, for each row and column, which cells every valid arrangement agrees on, guessing only when that stalls.</summary>
internal static class NonogramSolver
{
    private const int Unknown = -1, Empty = 0, Filled = 1;

    /// <summary>The result of solving a puzzle.</summary>
    /// <param name="Picture">The first solution found, one string per row with <c>#</c> for filled cells; <see langword="null" /> when there is none.</param>
    /// <param name="Unique">Whether it is the only solution.</param>
    public sealed record Outcome(IReadOnlyList<string>? Picture, bool Unique);

    /// <summary>Solves a puzzle.</summary>
    /// <param name="clues">The puzzle's clues.</param>
    /// <returns>The first solution found and whether it is the only one.</returns>
    public static Outcome Solve(NonogramClues clues)
    {
        var solutions = new List<int[][]>();
        var grid = Enumerable.Range(0, clues.Rows.Count).Select(_ => Enumerable.Repeat(Unknown, clues.Columns.Count).ToArray()).ToArray();
        Search(clues, grid, solutions);
        return solutions.Count == 0
            ? new Outcome(null, false)
            : new Outcome(solutions[0].Select(row => new string(row.Select(cell => cell == Filled ? '#' : '.').ToArray())).ToList(), solutions.Count == 1);
    }

    private static void Search(NonogramClues clues, int[][] grid, List<int[][]> solutions)
    {
        if (!Propagate(clues, grid))
        {
            return;
        }

        var (row, column) = FirstUnknown(grid);
        if (row < 0)
        {
            solutions.Add(grid);
            return;
        }

        foreach (var guess in new[] { Filled, Empty })
        {
            var copy = grid.Select(line => (int[])line.Clone()).ToArray();
            copy[row][column] = guess;
            Search(clues, copy, solutions);
            if (solutions.Count > 1)
            {
                return;
            }
        }
    }

    private static (int Row, int Column) FirstUnknown(int[][] grid)
    {
        for (var row = 0; row < grid.Length; row++)
        {
            var column = Array.IndexOf(grid[row], Unknown);
            if (column >= 0)
            {
                return (row, column);
            }
        }

        return (-1, -1);
    }

    private static bool Propagate(NonogramClues clues, int[][] grid)
    {
        var changed = true;
        while (changed)
        {
            changed = false;
            for (var row = 0; row < grid.Length; row++)
            {
                var line = grid[row];
                if (!Tighten(clues.Rows[row], line, out var moved))
                {
                    return false;
                }

                changed |= moved;
            }

            for (var column = 0; column < clues.Columns.Count; column++)
            {
                var line = grid.Select(row => row[column]).ToArray();
                if (!Tighten(clues.Columns[column], line, out var moved))
                {
                    return false;
                }

                for (var row = 0; row < grid.Length; row++)
                {
                    grid[row][column] = line[row];
                }

                changed |= moved;
            }
        }

        return true;
    }

    private static bool Tighten(IReadOnlyList<int> clue, int[] line, out bool changed)
    {
        changed = false;
        var (canFill, canEmpty) = Possibilities(clue.Where(run => run > 0).ToArray(), line);
        for (var cell = 0; cell < line.Length; cell++)
        {
            if (!canFill[cell] && !canEmpty[cell])
            {
                return false;
            }

            var settled = canFill[cell] ? (canEmpty[cell] ? Unknown : Filled) : Empty;
            if (line[cell] != settled && settled != Unknown)
            {
                line[cell] = settled;
                changed = true;
            }
        }

        return true;
    }

    // Which cells can be filled, and which can be empty, in some arrangement of the runs that agrees with what is already known.
    private static (bool[] CanFill, bool[] CanEmpty) Possibilities(int[] runs, int[] line)
    {
        var (length, count) = (line.Length, runs.Length);
        bool MayBeEmpty(int cell) => line[cell] != Filled;
        bool MayFill(int start, int size) => Enumerable.Range(start, size).All(cell => line[cell] != Empty);

        // before[i, j]: cells 0..i-1 can hold runs 0..j-1, the last followed by a gap, so a run may start at i.
        var before = new bool[length + 2, count + 1];
        before[0, 0] = true;
        for (var cell = 0; cell < length; cell++)
        {
            for (var done = 0; done <= count; done++)
            {
                if (!before[cell, done])
                {
                    continue;
                }

                before[cell + 1, done] |= MayBeEmpty(cell);
                if (done < count && cell + runs[done] <= length && MayFill(cell, runs[done]))
                {
                    var end = cell + runs[done];
                    if (end == length)
                    {
                        before[length + 1, done + 1] = true;
                    }
                    else if (MayBeEmpty(end))
                    {
                        before[end + 1, done + 1] |= true;
                    }
                }
            }
        }

        // after[i, j]: cells i..length-1 can hold runs j..count-1, a run allowed to start at i.
        var after = new bool[length + 2, count + 1];
        after[length, count] = true;
        after[length + 1, count] = true;
        for (var cell = length - 1; cell >= 0; cell--)
        {
            for (var done = count; done >= 0; done--)
            {
                var ok = MayBeEmpty(cell) && after[cell + 1, done];
                if (!ok && done < count && cell + runs[done] <= length && MayFill(cell, runs[done]))
                {
                    var end = cell + runs[done];
                    ok = end == length ? done == count - 1 : MayBeEmpty(end) && after[end + 1, done + 1];
                }

                after[cell, done] = ok;
            }
        }

        var (canFill, canEmpty) = (new bool[length], new bool[length]);
        for (var cell = 0; cell < length; cell++)
        {
            for (var done = 0; done <= count; done++)
            {
                if (!before[cell, done])
                {
                    continue;
                }

                canEmpty[cell] |= MayBeEmpty(cell) && after[cell + 1, done];
                if (done < count && cell + runs[done] <= length && MayFill(cell, runs[done]))
                {
                    var end = cell + runs[done];
                    var fits = end == length ? done == count - 1 : MayBeEmpty(end) && after[end + 1, done + 1];
                    for (var covered = cell; fits && covered < end; covered++)
                    {
                        canFill[covered] = true;
                    }

                    if (fits && end < length)
                    {
                        canEmpty[end] = true;
                    }
                }
            }
        }

        return (canFill, canEmpty);
    }
}
