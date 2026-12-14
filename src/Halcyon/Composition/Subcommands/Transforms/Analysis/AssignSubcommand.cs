using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon assign</c>: pairs the rows of a cost table with its columns one-to-one for the lowest (or highest) total, by the Hungarian algorithm.</summary>
internal sealed class AssignSubcommand : TextInputSubcommand<bool>
{
    private const string Max = "--max";

    /// <inheritdoc />
    public override string Name => "assign";

    /// <inheritdoc />
    public override string Summary => "Pair rows with columns of a cost table one-to-one for the lowest (or highest) total (Hungarian algorithm).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon assign [<file> | -] [{Max}]   (one table row per line, numbers separated by spaces or commas)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Max];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Max);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var table = AssignmentProblem.Parse(text);
            var result = AssignmentProblem.Solve(table, options);
            for (var row = 0; row < table.Count; row++)
            {
                io.Out.WriteLine(result.Pairs[row] is { } column
                    ? string.Create(CultureInfo.InvariantCulture, $"row {row + 1} -> column {column + 1} ({table[row][column]:0.###})")
                    : $"row {row + 1} -> unassigned");
            }

            var unmatched = Enumerable.Range(0, table[0].Count).Where(c => !result.Pairs.Contains(c)).ToList();
            if (unmatched.Count > 0)
            {
                io.Out.WriteLine($"unused columns: {string.Join(", ", unmatched.Select(c => c + 1))}");
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"total {(options ? "gain" : "cost")} {result.Total:0.###}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
