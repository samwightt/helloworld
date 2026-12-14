using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon voronoi</c>: draws a Voronoi diagram, the plane split into the regions nearest each of some random sites.</summary>
internal sealed class VoronoiSubcommand : OptionsSubcommand<(int Width, int Height, int Sites, int Seed, VoronoiMetric Metric, bool Borders, bool Areas)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Sites = "--sites";
    private const string Seed = "--seed";
    private const string Metric = "--metric";
    private const string Borders = "--borders";
    private const string Areas = "--areas";

    private static readonly NamedChoices<VoronoiMetric> Metrics = new("metric", ("euclidean", VoronoiMetric.Euclidean), ("manhattan", VoronoiMetric.Manhattan), ("chebyshev", VoronoiMetric.Chebyshev));

    /// <inheritdoc />
    public override string Name => "voronoi";

    /// <inheritdoc />
    public override string Summary => "Draw a Voronoi diagram: regions nearest each of some random sites.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon voronoi [{Width} <n>] [{Height} <n>] [{Sites} <1-{VoronoiDiagram.MostSites}>] [{Seed} <n>] [{Metric} {Metrics.Usage}] [{Borders}] [{Areas}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Sites, Seed, Metric];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Borders, Areas];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Sites, int Seed, VoronoiMetric Metric, bool Borders, bool Areas) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, VoronoiDiagram.LeastSide, VoronoiDiagram.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, VoronoiDiagram.LeastSide, VoronoiDiagram.MostSide, 20, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Sites, VoronoiDiagram.LeastSites, VoronoiDiagram.MostSites, 8, out var sites, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !Metrics.TryResolve(parsed, Metric, VoronoiMetric.Euclidean, out var metric, out problem))
        {
            return false;
        }

        options = (width, height, sites, seed, metric, parsed.Has(Borders), parsed.Has(Areas));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Sites, int Seed, VoronoiMetric Metric, bool Borders, bool Areas) options, SubcommandIo io)
    {
        if (options.Sites > options.Width * options.Height)
        {
            return SubcommandCatalog.Refuse(this, io, "There are more sites than cells.");
        }

        var diagram = VoronoiDiagram.Create(options.Width, options.Height, options.Sites, options.Metric, new Random(options.Seed));
        foreach (var line in diagram.Render(options.Borders))
        {
            io.Out.WriteLine(line);
        }

        if (options.Areas)
        {
            io.Out.WriteLine();
            io.Out.WriteLine(string.Join(", ", diagram.Areas().Select((area, site) => $"{VoronoiDiagram.Label(site)}: {area}")));
        }

        return ExitCode.Success;
    }
}
