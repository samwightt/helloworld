using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon cluster</c>: groups the <c>x y</c> points of a file or standard input into k clusters with k-means, or charts the "elbow" to help choose k.</summary>
internal sealed class ClusterSubcommand : TextInputSubcommand<(int K, bool Elbow, int Width, int Height, int Seed)>
{
    private const string K = "-k";
    private const string Elbow = "--elbow";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "cluster";

    /// <inheritdoc />
    public override string Summary => "Group x,y points into clusters with k-means, or chart the elbow to choose how many.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon cluster [<file> | -] [{K} <1-{KMeansClustering.MostClusters}>] [{Elbow}] [{Width} <n>] [{Height} <n>] [{Seed} <n>]   (one 'x y' pair per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [K, Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Elbow];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int K, bool Elbow, int Width, int Height, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(K, 1, KMeansClustering.MostClusters, 3, out var k, out problem)
            || !parsed.TryGetBoundedNumber(Width, FunctionPlot.LeastSide, FunctionPlot.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, FunctionPlot.LeastSide, FunctionPlot.MostSide, 20, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, 1, out var seed, out problem))
        {
            return false;
        }

        options = (k, parsed.Has(Elbow), width, height, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int K, bool Elbow, int Width, int Height, int Seed) options, string text, SubcommandIo io)
    {
        try
        {
            var points = PolynomialFit.ParsePoints(text);
            if (points.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, "There are no points to cluster.");
            }

            if (options.Elbow)
            {
                var sums = KMeansClustering.Elbow(points, Math.Min(KMeansClustering.MostClusters, points.Count), options.Seed);
                var chart = sums.Select((sum, i) => new DataPoint($"k={i + 1}", Math.Round(sum, 2))).ToList();
                io.Out.WriteLine(TextChart.Bars(chart, 40, '#'));
                io.Out.WriteLine("sum of squared distances from each cluster centre; pick k where the bars stop shrinking quickly");
                return ExitCode.Success;
            }

            var result = KMeansClustering.Cluster(points, options.K, new Random(options.Seed));
            foreach (var line in KMeansClustering.Render(points, result, options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"k = {options.K}, sum of squares {result.SumOfSquares:0.###}, settled in {result.Iterations} rounds"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
