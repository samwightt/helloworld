using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon kde</c>: estimates the smooth distribution a series of numbers came from and draws it as bars.</summary>
internal sealed class KdeSubcommand : TextInputSubcommand<(double Bandwidth, int Rows, int Width)>
{
    private const string Bandwidth = "--bandwidth";
    private const string Rows = "--rows";
    private const string Width = "--width";

    /// <inheritdoc />
    public override string Name => "kde";

    /// <inheritdoc />
    public override string Summary => "Draw a smooth kernel density estimate of a series of numbers.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon kde [<file> | -] [{Bandwidth} <h>] [{Rows} <2-{KernelDensity.MostPoints}>] [{Width} <n>]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Bandwidth, Rows, Width];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Bandwidth, int Rows, int Width) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Bandwidth, 0, 1e12, 0, out var bandwidth, out problem)
            || !parsed.TryGetBoundedNumber(Rows, 2, KernelDensity.MostPoints, 20, out var rows, out problem)
            || !parsed.TryGetBoundedNumber(Width, TextChart.LeastWidth, TextChart.MostWidth, 40, out var width, out problem))
        {
            return false;
        }

        options = (bandwidth, rows, width);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Bandwidth, int Rows, int Width) options, string text, SubcommandIo io)
    {
        try
        {
            var estimate = KernelDensity.Of(SeriesFilter.Parse(text), options.Bandwidth);
            var grid = estimate.Grid(options.Rows);
            var points = grid.Select(p => new DataPoint(p.X.ToString("0.###", CultureInfo.InvariantCulture), p.Density)).ToList();
            io.Out.WriteLine(TextChart.Bars(points, options.Width, '#'));
            var mode = grid.MaxBy(p => p.Density)!;
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"bandwidth {estimate.Bandwidth:0.####}; the density peaks near {mode.X:0.###}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
