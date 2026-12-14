using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon pairwise</c>: compares every pair of groups, with p-values corrected for the number of comparisons.</summary>
internal sealed class PairwiseSubcommand : TextInputSubcommand<(CorrectionMethod Method, double Alpha)>
{
    private const string Method = "--method";
    private const string Alpha = "--alpha";

    private static readonly NamedChoices<CorrectionMethod> Methods = new(
        "method",
        ("holm", CorrectionMethod.Holm),
        ("bonferroni", CorrectionMethod.Bonferroni),
        ("bh", CorrectionMethod.BenjaminiHochberg));

    /// <inheritdoc />
    public override string Name => "pairwise";

    /// <inheritdoc />
    public override string Summary => "Find which groups differ: every pair compared, p-values corrected for multiple comparisons.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon pairwise [<file> | -] [{Method} {Methods.Usage}] [{Alpha} <0-1>]   (one group of numbers per line, at least two lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Alpha];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (CorrectionMethod Method, double Alpha) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, CorrectionMethod.Holm, out var method, out problem)
            || !parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out var alpha, out problem))
        {
            return false;
        }

        options = (method, alpha);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((CorrectionMethod Method, double Alpha) options, string text, SubcommandIo io)
    {
        try
        {
            var comparisons = PairwiseComparisons.Compare(GroupComparison.ParseGroups(text), options.Method, 1 - options.Alpha);
            io.Out.WriteLine("pair      difference   p        adjusted  interval");
            foreach (var c in comparisons)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{c.First + 1} vs {c.Second + 1}{c.Difference,12:0.###}{c.PValue,9:0.####}{c.Adjusted,10:0.####}  {c.Low:0.###} to {c.High:0.###}{(c.Adjusted < options.Alpha ? "  differ" : string.Empty)}"));
            }

            var kept = comparisons.Count(c => c.Adjusted < options.Alpha);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{kept} of {comparisons.Count} pairs differ at {options.Alpha} after correction"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
