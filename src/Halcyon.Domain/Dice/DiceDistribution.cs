using System.Globalization;

namespace Halcyon.Domain.Dice;

/// <summary>How likely each total of a <see cref="DiceExpression" /> is.</summary>
/// <param name="Chances">Each possible total with its probability, in increasing order of total.</param>
/// <param name="Exact">Whether the probabilities are exact rather than estimated from a sample.</param>
internal sealed record DiceDistribution(IReadOnlyDictionary<int, double> Chances, bool Exact)
{
    /// <summary>Gets the average total.</summary>
    public double Mean => Chances.Sum(pair => pair.Key * pair.Value);

    /// <summary>Draws the distribution as a bar chart.</summary>
    /// <param name="width">How many characters the tallest bar has.</param>
    /// <param name="atLeast">Whether to chart the chance of rolling at least each total instead of exactly it.</param>
    /// <returns>A line with the average and range (marked as estimated when it is), then a line per total with its percentage and bar.</returns>
    public IReadOnlyList<string> Render(int width, bool atLeast)
    {
        var shown = atLeast
            ? Chances.Keys.ToDictionary(total => total, total => Chances.Where(pair => pair.Key >= total).Sum(pair => pair.Value))
            : Chances.ToDictionary(pair => pair.Key, pair => pair.Value);
        var tallest = shown.Values.Max();
        var labelWidth = Chances.Keys.Max(total => total.ToString(CultureInfo.InvariantCulture).Length);
        var lines = new List<string>
        {
            $"average {Mean.ToString("0.##", CultureInfo.InvariantCulture)}, range {Chances.Keys.Min()} to {Chances.Keys.Max()}{(Exact ? "" : " (estimated)")}",
        };
        foreach (var (total, chance) in shown.OrderBy(pair => pair.Key))
        {
            var bar = new string('#', (int)Math.Round(chance / tallest * width));
            lines.Add($"{(atLeast ? ">=" : "")}{total.ToString(CultureInfo.InvariantCulture).PadLeft(labelWidth)} {(chance * 100).ToString("0.0", CultureInfo.InvariantCulture).PadLeft(5)}% {bar}".TrimEnd());
        }

        return lines;
    }
}
