namespace Halcyon.Domain.Text.Barcodes;

/// <summary>Reads a Code 39 barcode back from its drawing.</summary>
internal static class Code39Reader
{
    private const char Delimiter = '*';

    /// <summary>Decodes a drawn barcode.</summary>
    /// <param name="drawing">The drawing, one or more identical lines of bars: any character that is not a space is a bar. Only the first non-blank line is read.</param>
    /// <returns>The text between the start and stop marks.</returns>
    /// <exception cref="FormatException">The drawing is empty or is not a well-formed Code 39 barcode; the message says what is wrong.</exception>
    public static string Read(string drawing)
    {
        var line = drawing.ReplaceLineEndings("\n").Split('\n').FirstOrDefault(candidate => candidate.Trim().Length > 0)
            ?? throw new FormatException("The drawing has no bars.");
        var runs = Runs(line.Trim());
        var narrow = runs.Min(run => run.Length);
        var elements = runs.Select(run => run.Length >= narrow * 2 ? '1' : '0').ToList();
        var bars = runs.Select(run => run.IsBar).ToList();

        var text = new List<char>();
        var position = 0;
        while (position < elements.Count)
        {
            if (position + 9 > elements.Count || !bars[position])
            {
                throw new FormatException("The bars do not divide into whole Code 39 characters.");
            }

            var pattern = new string(elements.Skip(position).Take(9).ToArray());
            text.Add(Lookup(pattern));
            position += 9;
            if (position < elements.Count)
            {
                if (bars[position] || elements[position] == '1')
                {
                    throw new FormatException("Characters must be separated by a narrow space.");
                }

                position++;
            }
        }

        if (text.Count < 2 || text[0] != Delimiter || text[^1] != Delimiter)
        {
            throw new FormatException("A Code 39 barcode starts and ends with the * mark.");
        }

        return string.Concat(text.Skip(1).Take(text.Count - 2));
    }

    private static char Lookup(string pattern)
    {
        foreach (var character in Code39.Characters + Delimiter)
        {
            if (Code39.PatternOf(character) == pattern)
            {
                return character;
            }
        }

        throw new FormatException($"The bars {pattern} are not a Code 39 character.");
    }

    private static List<(bool IsBar, int Length)> Runs(string line)
    {
        var runs = new List<(bool, int)>();
        foreach (var isBar in line.Select(character => character != ' '))
        {
            if (runs.Count > 0 && runs[^1].Item1 == isBar)
            {
                runs[^1] = (isBar, runs[^1].Item2 + 1);
            }
            else
            {
                runs.Add((isBar, 1));
            }
        }

        return runs;
    }
}
