using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon histogram</c>: counts a series of numbers into equal-width bins and draws the counts as bars.</summary>
internal sealed class HistogramSubcommand : TextInputSubcommand<(int? Bins, int Width)>
{
    private const string Bins = "--bins";
    private const string Width = "--width";

    /// <inheritdoc />
    public override string Name => "histogram";

    /// <inheritdoc />
    public override string Summary => "Count a series of numbers into bins and draw the counts as bars.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon histogram [<file> | -] [{Bins} <1-{Histogram.MostBins}>] [{Width} <n>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Bins, Width];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int? Bins, int Width) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Bins, 0, Histogram.MostBins, 0, out var bins, out problem)
            || !parsed.TryGetBoundedNumber(Width, TextChart.LeastWidth, TextChart.MostWidth, 40, out var width, out problem))
        {
            return false;
        }

        options = (bins == 0 ? null : bins, width);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int? Bins, int Width) options, string text, SubcommandIo io)
    {
        try
        {
            var values = SeriesFilter.Parse(text);
            var bins = Histogram.Of(values, options.Bins);
            var points = bins.Select((bin, i) => new DataPoint(
                string.Create(CultureInfo.InvariantCulture, $"{bin.Low:0.###}{(i == bins.Count - 1 ? " to " : " up to ")}{bin.High:0.###}"),
                bin.Count)).ToList();
            io.Out.WriteLine(TextChart.Bars(points, options.Width, '#'));
            io.Out.WriteLine($"{values.Count} values in {bins.Count} bins");
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
