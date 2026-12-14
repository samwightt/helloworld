using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon bootstrap</c>: estimates a statistic of a series, with a confidence interval, by resampling the series with replacement.</summary>
internal sealed class BootstrapSubcommand : TextInputSubcommand<(BootstrapStatistic Statistic, int Resamples, double Level, int Seed, bool Chart)>
{
    private const string Statistic = "--stat";
    private const string Resamples = "--resamples";
    private const string Level = "--level";
    private const string Seed = "--seed";
    private const string Chart = "--chart";

    private static readonly NamedChoices<BootstrapStatistic> Statistics = new(
        "statistic",
        ("mean", BootstrapStatistic.Mean),
        ("median", BootstrapStatistic.Median),
        ("stddev", BootstrapStatistic.StandardDeviation));

    /// <inheritdoc />
    public override string Name => "bootstrap";

    /// <inheritdoc />
    public override string Summary => "Estimate the mean, median or spread of a series with a confidence interval, by resampling it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bootstrap [<file> | -] [{Statistic} {Statistics.Usage}] [{Resamples} <n>] [{Level} <0-1>] [{Seed} <n>] [{Chart}]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Statistic, Resamples, Level, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Chart];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (BootstrapStatistic Statistic, int Resamples, double Level, int Seed, bool Chart) options, out string? problem)
    {
        options = default;
        if (!Statistics.TryResolve(parsed, Statistic, BootstrapStatistic.Mean, out var statistic, out problem)
            || !parsed.TryGetBoundedNumber(Resamples, BootstrapEstimate.LeastResamples, BootstrapEstimate.MostResamples, 5000, out var resamples, out problem)
            || !parsed.TryGetBoundedDouble(Level, 0.5, 0.999, 0.95, out var level, out problem)
            || !parsed.TryGetSeed(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (statistic, resamples, level, seed, parsed.Has(Chart));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((BootstrapStatistic Statistic, int Resamples, double Level, int Seed, bool Chart) options, string text, SubcommandIo io)
    {
        try
        {
            var estimate = BootstrapEstimate.Of(SeriesFilter.Parse(text), options.Statistic, options.Resamples, options.Level, new Random(options.Seed));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"observed {estimate.Observed:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Level * 100:0.##}% interval {estimate.Low:0.####} to {estimate.High:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"standard error {estimate.StandardError:0.####} from {options.Resamples} resamples"));
            if (options.Chart)
            {
                var bars = estimate.Histogram(10).Select(bin => new DataPoint(bin.Edge.ToString("0.###", CultureInfo.InvariantCulture), bin.Count)).ToList();
                io.Out.WriteLine(TextChart.Bars(bars, 40, '#'));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
