namespace Halcyon.Domain.Generation.Simulations;

/// <summary>How the distance between a cell and a site is measured.</summary>
internal enum VoronoiMetric
{
    /// <summary>Straight-line distance.</summary>
    Euclidean,

    /// <summary>Distance along the grid (diamond-shaped regions).</summary>
    Manhattan,

    /// <summary>The larger of the two axis distances (square-shaped regions).</summary>
    Chebyshev,
}

/// <summary>A Voronoi diagram on a character grid: every cell belongs to the nearest of some random sites.</summary>
internal sealed class VoronoiDiagram
{
    /// <summary>The fewest sites.</summary>
    public const int LeastSites = 1;

    /// <summary>The most sites (one label each).</summary>
    public const int MostSites = 52;

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 4;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    private const string Labels = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private readonly int[,] owner;

    private VoronoiDiagram(int[,] owner, IReadOnlyList<(int X, int Y)> sites)
    {
        this.owner = owner;
        Sites = sites;
    }

    /// <summary>Gets the sites' positions, in label order.</summary>
    public IReadOnlyList<(int X, int Y)> Sites { get; }

    /// <summary>Gets the grid width.</summary>
    public int Width => owner.GetLength(1);

    /// <summary>Gets the grid height.</summary>
    public int Height => owner.GetLength(0);

    /// <summary>Scatters sites and assigns every cell to the nearest one. Terminal cells are about twice as tall as wide, so horizontal distances count for half.</summary>
    /// <param name="width">The grid width.</param>
    /// <param name="height">The grid height.</param>
    /// <param name="sites">How many sites.</param>
    /// <param name="metric">How distance is measured.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The diagram.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A size or the site count is out of range, or there are more sites than cells.</exception>
    public static VoronoiDiagram Create(int width, int height, int sites, VoronoiMetric metric, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(sites, LeastSites);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sites, MostSites);
        var chosen = new List<(int X, int Y)>();
        while (chosen.Count < sites)
        {
            var site = (random.Next(width), random.Next(height));
            if (!chosen.Contains(site))
            {
                chosen.Add(site);
            }
        }

        var owner = new int[height, width];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var best = 0;
                for (var site = 1; site < chosen.Count; site++)
                {
                    if (Distance(metric, x - chosen[site].X, y - chosen[site].Y) < Distance(metric, x - chosen[best].X, y - chosen[best].Y))
                    {
                        best = site;
                    }
                }

                owner[y, x] = best;
            }
        }

        return new VoronoiDiagram(owner, chosen);
    }

    /// <summary>Gets the letter that stands for a site.</summary>
    /// <param name="site">The site's index.</param>
    /// <returns>A letter, <c>a</c> to <c>z</c> then <c>A</c> to <c>Z</c>.</returns>
    public static char Label(int site) => Labels[site];

    /// <summary>Tells which site owns a cell.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The site's index.</returns>
    public int OwnerOf(int x, int y) => owner[y, x];

    /// <summary>Counts the cells of each site.</summary>
    /// <returns>The area of every site, in label order.</returns>
    public IReadOnlyList<int> Areas()
    {
        var areas = new int[Sites.Count];
        foreach (var site in owner)
        {
            areas[site]++;
        }

        return areas;
    }

    /// <summary>Draws the diagram.</summary>
    /// <param name="bordersOnly">Draw only region borders (<c>.</c>) instead of filling regions with their label.</param>
    /// <returns>One line per row; sites are shown as upper-case <c>#</c> in border mode and as the label in capitals otherwise.</returns>
    public IReadOnlyList<string> Render(bool bordersOnly)
    {
        var lines = new List<string>();
        for (var y = 0; y < Height; y++)
        {
            var line = new char[Width];
            for (var x = 0; x < Width; x++)
            {
                var site = owner[y, x];
                var isSite = Sites[site] == (x, y);
                var border = (x + 1 < Width && owner[y, x + 1] != site) || (y + 1 < Height && owner[y + 1, x] != site);
                line[x] = (bordersOnly, isSite, border) switch
                {
                    (true, true, _) => '#',
                    (true, _, true) => '.',
                    (true, _, _) => ' ',
                    (false, true, _) => char.IsUpper(Labels[site]) ? '*' : char.ToUpperInvariant(Labels[site]),
                    _ => Labels[site],
                };
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }

    private static double Distance(VoronoiMetric metric, int dx, int dy)
    {
        double horizontal = Math.Abs(dx) / 2.0;
        double vertical = Math.Abs(dy);
        return metric switch
        {
            VoronoiMetric.Manhattan => horizontal + vertical,
            VoronoiMetric.Chebyshev => Math.Max(horizontal, vertical),
            _ => Math.Sqrt(horizontal * horizontal + vertical * vertical),
        };
    }
}
