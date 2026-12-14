using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon normtest</c>: tests whether a series of numbers could have come from a normal distribution.</summary>
internal sealed class NormtestSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "normtest";

    /// <inheritdoc />
    public override string Summary => "Test whether a series of numbers looks normally distributed (Jarque-Bera).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon normtest [<file> | -] [{Alpha} <0-1>]   (at least {NormalityTest.LeastValues} numbers separated by spaces, commas or lines)";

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
            var r = NormalityTest.Jarque(SeriesFilter.Parse(text));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{r.Count} values: skewness {r.Skewness:0.###}, excess kurtosis {r.ExcessKurtosis:0.###}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Jarque-Bera = {r.Statistic:0.###}, p = {r.PValue:0.####}"));
            io.Out.WriteLine(r.PValue < options
                ? string.Create(CultureInfo.InvariantCulture, $"not normal (p < {options}): {Describe(r)}")
                : string.Create(CultureInfo.InvariantCulture, $"consistent with a normal distribution (p >= {options})"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static string Describe(NormalityResult r)
    {
        var skewed = Math.Abs(r.Skewness) > 0.5 ? (r.Skewness > 0 ? "a long right tail" : "a long left tail") : null;
        var tails = Math.Abs(r.ExcessKurtosis) > 1 ? (r.ExcessKurtosis > 0 ? "heavy tails" : "light tails") : null;
        return string.Join(" and ", new[] { skewed, tails }.Where(x => x is not null)) is { Length: > 0 } text ? text : "mild skew and tail differences";
    }
}
