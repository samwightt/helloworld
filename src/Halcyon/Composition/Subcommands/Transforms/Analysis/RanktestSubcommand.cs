using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon ranktest</c>: compares two samples by rank (Mann-Whitney U), without assuming they are normally distributed.</summary>
internal sealed class RanktestSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "ranktest";

    /// <inheritdoc />
    public override string Summary => "Compare two samples by rank (Mann-Whitney U), with no normality assumption.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ranktest [<file> | -] [{Alpha} <0-1>]   (two samples, one per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Alpha];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out double options, out string? problem) =>
        parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out options, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(double options, string text, SubcommandIo io)
    {
        try
        {
            var samples = TTest.Parse(text);
            if (samples.Count != 2)
            {
                return SubcommandCatalog.Refuse(this, io, $"Give 2 lines of numbers, not {samples.Count}.");
            }

            var r = MannWhitney.Test(samples[0], samples[1]);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"medians {r.FirstMedian:0.###} and {r.SecondMedian:0.###}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"U = {r.U:0.###}, z = {r.Z:0.###}, p = {r.PValue:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"a value from the first sample beats one from the second {r.ProbabilityOfSuperiority * 100:0.##}% of the time (rank-biserial {r.RankBiserial:0.###})"));
            io.Out.WriteLine(r.PValue < options
                ? string.Create(CultureInfo.InvariantCulture, $"the samples differ (p < {options})")
                : string.Create(CultureInfo.InvariantCulture, $"no significant difference (p >= {options})"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
