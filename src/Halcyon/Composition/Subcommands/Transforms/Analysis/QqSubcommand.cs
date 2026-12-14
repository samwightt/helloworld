using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon qq</c>: draws a normal quantile-quantile plot of a series, to see by eye whether it is normally distributed.</summary>
internal sealed class QqSubcommand : TextInputSubcommand<(int Width, int Height)>
{
    private const string Width = "--width";
    private const string Height = "--height";

    /// <inheritdoc />
    public override string Name => "qq";

    /// <inheritdoc />
    public override string Summary => "Draw a normal Q-Q plot: points on the line mean the data is normal.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon qq [<file> | -] [{Width} <n>] [{Height} <n>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, FunctionPlot.LeastSide, FunctionPlot.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, FunctionPlot.LeastSide, FunctionPlot.MostSide, 20, out var height, out problem))
        {
            return false;
        }

        options = (width, height);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height) options, string text, SubcommandIo io)
    {
        try
        {
            var plot = QuantilePlot.Of(SeriesFilter.Parse(text));
            foreach (var line in ScatterPlot.Render(plot.Points, x => plot.Intercept + (plot.Slope * x), options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"x: normal quantile, y: your values; the line runs through the quartiles (centre {plot.Intercept:0.###}, spread {plot.Slope:0.###}); straightness r = {plot.Correlation:0.####}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
