namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The clues of a nonogram puzzle, as printed by <c>halcyon nonogram</c>.</summary>
/// <param name="Rows">The run lengths of each row, top to bottom; an empty row is the single run 0.</param>
/// <param name="Columns">The run lengths of each column, left to right.</param>
internal sealed record NonogramClues(IReadOnlyList<IReadOnlyList<int>> Rows, IReadOnlyList<IReadOnlyList<int>> Columns)
{
    /// <summary>Reads a printed puzzle.</summary>
    /// <param name="text">The puzzle: column clues above, then a <c>+---</c> line, then one line per row with its clues, a <c>|</c> and the cells (which are ignored, so a solved grid reads as the same puzzle).</param>
    /// <returns>The clues.</returns>
    /// <exception cref="FormatException">The text is not a nonogram as <c>halcyon nonogram</c> prints it.</exception>
    public static NonogramClues Parse(string text)
    {
        var lines = text.ReplaceLineEndings("\n").Split('\n').Where(line => line.Trim().Length > 0).ToList();
        var ruler = lines.FindIndex(line => line.Contains("+-"));
        if (ruler < 0 || ruler == lines.Count - 1)
        {
            throw new FormatException("Expected column clues, a +--- line and then one line per row.");
        }

        var corner = lines[ruler].IndexOf('+');
        var width = lines[ruler].Count(character => character == '-') / 3;
        if (width < Nonogram.MinimumSide || width > Nonogram.MaximumSide)
        {
            throw new FormatException($"The grid must be {Nonogram.MinimumSide} to {Nonogram.MaximumSide} columns wide.");
        }

        var columns = Enumerable.Range(0, width).Select(column => ColumnClue(lines.Take(ruler), corner + 1 + (3 * column))).ToList();
        var rows = lines.Skip(ruler + 1).Select(RowClue).ToList();
        if (rows.Count is < Nonogram.MinimumSide or > Nonogram.MaximumSide)
        {
            throw new FormatException($"The grid must be {Nonogram.MinimumSide} to {Nonogram.MaximumSide} rows tall.");
        }

        if (rows.Sum(clue => clue.Sum()) != columns.Sum(clue => clue.Sum()))
        {
            throw new FormatException("The row clues and the column clues add up to different numbers of filled cells.");
        }

        return new NonogramClues(rows, columns);
    }

    private static IReadOnlyList<int> ColumnClue(IEnumerable<string> header, int start)
    {
        var numbers = new List<int>();
        foreach (var line in header)
        {
            var field = (line.Length > start ? line[start..Math.Min(line.Length, start + 3)] : string.Empty).Trim();
            if (field.Length == 0)
            {
                continue;
            }

            numbers.Add(int.TryParse(field, out var number) && number >= 0 ? number : throw new FormatException($"'{field}' is not a column clue."));
        }

        return Normalise(numbers);
    }

    private static IReadOnlyList<int> RowClue(string line)
    {
        var bar = line.IndexOf('|');
        if (bar < 0)
        {
            throw new FormatException($"The row '{line.Trim()}' has no | after its clues.");
        }

        var numbers = line[..bar].Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(field => int.TryParse(field, out var number) && number >= 0 ? number : throw new FormatException($"'{field}' is not a row clue."));
        return Normalise(numbers.ToList());
    }

    private static IReadOnlyList<int> Normalise(List<int> numbers) =>
        numbers.Count == 0 || numbers.All(number => number == 0) ? [0] : numbers.Where(number => number > 0).ToList();
}
