using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon density</c>: groups the <c>x y</c> points of a file or standard input by how tightly packed they are (DBSCAN), leaving the lonely ones as noise.</summary>
internal sealed class DensitySubcommand : TextInputSubcommand<(double Radius, int Minimum, int Width, int Height)>
{
    private const string Radius = "--radius";
    private const string Minimum = "--min";
    private const string Width = "--width";
    private const string Height = "--height";

    /// <inheritdoc />
    public override string Name => "density";

    /// <inheritdoc />
    public override string Summary => "Group x,y points by how tightly packed they are (DBSCAN), with no cluster count and lonely points left as noise.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon density [<file> | -] {Radius} <distance> [{Minimum} <n>] [{Width} <n>] [{Height} <n>]   (one 'x y' pair per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Radius, Minimum, Width, Height];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Radius, int Minimum, int Width, int Height) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Radius, out _))
        {
            problem = $"{Radius} is required: how close two points must be to count as neighbours.";
            return false;
        }

        if (!parsed.TryGetBoundedDouble(Radius, 1e-9, 1e12, 1, out var radius, out problem)
            || !parsed.TryGetBoundedNumber(Minimum, 1, 1000, 4, out var minimum, out problem)
            || !parsed.TryGetBoundedNumber(Width, FunctionPlot.LeastSide, FunctionPlot.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, FunctionPlot.LeastSide, FunctionPlot.MostSide, 20, out var height, out problem))
        {
            return false;
        }

        options = (radius, minimum, width, height);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Radius, int Minimum, int Width, int Height) options, string text, SubcommandIo io)
    {
        try
        {
            var points = PolynomialFit.ParsePoints(text);
            if (points.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, "There are no points to cluster.");
            }

            var result = DensityClustering.Cluster(points, options.Radius, options.Minimum);
            foreach (var line in DensityClustering.Render(points, result, options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
