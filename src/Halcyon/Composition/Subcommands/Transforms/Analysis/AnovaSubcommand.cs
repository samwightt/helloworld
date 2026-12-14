using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon anova</c>: tests whether groups of numbers (one group per line) share the same mean.</summary>
internal sealed class AnovaSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "anova";

    /// <inheritdoc />
    public override string Summary => "Test whether groups of numbers, one group per line, share the same mean.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon anova [<file> | -] [{Alpha} <0-1>]   (one group of numbers per line, at least two lines)";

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
            var groups = text.Split('\n').Where(line => line.Trim().Length > 0 && !line.TrimStart().StartsWith('#')).Select(SeriesFilter.Parse).ToList();
            var result = GroupComparison.Compare(groups);
            for (var i = 0; i < result.Groups.Count; i++)
            {
                var g = result.Groups[i];
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"group {i + 1}: n={g.Count} mean {g.Mean:0.###} sd {g.StandardDeviation:0.###}"));
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"ANOVA: F({result.FDegrees.Between}, {result.FDegrees.Within}) = {result.F:0.###}, p = {result.FPValue:0.####}, {result.EtaSquared:P1} of the variance explained"));
            if (result.Welch is var (t, degrees, welchP))
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Welch t-test: t({degrees:0.##}) = {t:0.###}, p = {welchP:0.####}"));
            }

            var p = result.Welch?.PValue ?? result.FPValue;
            io.Out.WriteLine(p < options
                ? string.Create(CultureInfo.InvariantCulture, $"the means differ (p < {options})")
                : string.Create(CultureInfo.InvariantCulture, $"no significant difference (p >= {options})"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
