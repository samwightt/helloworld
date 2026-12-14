using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon trend</c>: tests a series of numbers for a rising or falling trend (Mann–Kendall) and measures its slope robustly (Sen).</summary>
internal sealed class TrendSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "trend";

    /// <inheritdoc />
    public override string Summary => "Test a series for a rising or falling trend (Mann-Kendall) and measure its slope (Sen).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon trend [<file> | -] [{Alpha} <0-0.5>]   (numbers in time order, separated by spaces, commas or lines)";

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
            var result = TrendTest.Of(SeriesFilter.Parse(text));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{result.Count} values: S = {result.S}, tau = {result.Tau:0.###}, z = {result.Z:0.###}, p = {result.PValue:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Sen's slope: {result.Slope:+0.####;-0.####;0} per step"));
            var verdict = result.PValue >= options
                ? "no significant trend"
                : result.S > 0 ? "significant rising trend" : "significant falling trend";
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{verdict} (alpha {options})"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
