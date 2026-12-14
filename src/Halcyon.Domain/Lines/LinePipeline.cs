namespace Halcyon.Domain.Lines;

/// <summary>
/// A fixed-order pipeline of line operations: drop duplicates, sort, reverse, shuffle, keep the first few, and number.
/// </summary>
internal sealed class LinePipeline
{
    /// <summary>Gets or sets whether repeated lines are dropped (the first of each is kept).</summary>
    public bool Unique { get; init; }

    /// <summary>Gets or sets whether lines are sorted (ordinal, case-insensitive, then ordinal to break ties).</summary>
    public bool Sort { get; init; }

    /// <summary>Gets or sets whether the order is reversed (after sorting).</summary>
    public bool Reverse { get; init; }

    /// <summary>Gets or sets the seed of a shuffle, or <see langword="null" /> for no shuffle.</summary>
    public int? ShuffleSeed { get; init; }

    /// <summary>Gets or sets how many lines to keep from the start, or <see langword="null" /> for all.</summary>
    public int? Take { get; init; }

    /// <summary>Gets or sets whether each line is prefixed with its right-aligned 1-based number.</summary>
    public bool Number { get; init; }

    /// <summary>
    /// Splits <paramref name="text" /> into lines and runs the pipeline over them.
    /// </summary>
    /// <param name="text">The text; <c>\n</c> and <c>\r\n</c> end lines, and a final line break does not add an empty line.</param>
    /// <returns>The resulting lines.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Take" /> is negative.</exception>
    public IReadOnlyList<string> Apply(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (Take is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Take), Take, "Take cannot be negative.");
        }

        var lines = text.Split('\n').Select(line => line.TrimEnd('\r')).ToList();
        if (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        if (Unique)
        {
            lines = lines.Distinct(StringComparer.Ordinal).ToList();
        }

        if (Sort)
        {
            lines = lines.OrderBy(line => line, StringComparer.OrdinalIgnoreCase).ThenBy(line => line, StringComparer.Ordinal).ToList();
        }

        if (Reverse)
        {
            lines.Reverse();
        }

        if (ShuffleSeed is { } seed)
        {
            var random = new Random(seed);
            for (var index = lines.Count - 1; index > 0; index--)
            {
                var other = random.Next(index + 1);
                (lines[index], lines[other]) = (lines[other], lines[index]);
            }
        }

        if (Take is { } take && take < lines.Count)
        {
            lines.RemoveRange(take, lines.Count - take);
        }

        if (Number)
        {
            var width = lines.Count.ToString(System.Globalization.CultureInfo.InvariantCulture).Length;
            lines = lines.Select((line, index) => (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(width) + "  " + line).ToList();
        }

        return lines;
    }
}
