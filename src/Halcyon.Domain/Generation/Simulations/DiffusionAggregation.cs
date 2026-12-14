namespace Halcyon.Domain.Generation.Simulations;

/// <summary>Diffusion-limited aggregation: random walkers wander in from the edge of a grid and stick to a growing cluster, which branches into coral-like fractals.</summary>
internal sealed class DiffusionAggregation
{
    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 5;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    /// <summary>The most walkers that may be released.</summary>
    public const int MostParticles = 20_000;

    private const string Shades = "@#*+:.";

    private static readonly (int Dx, int Dy)[] Steps = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private DiffusionAggregation(int[,] order, int placed)
    {
        Order = order;
        Placed = placed;
    }

    /// <summary>Gets the cluster: 0 where empty, otherwise the arrival number of the particle that stuck there (1 is the seed in the middle).</summary>
    public int[,] Order { get; }

    /// <summary>Gets how many particles are in the cluster, the seed included.</summary>
    public int Placed { get; }

    /// <summary>Grows a cluster.</summary>
    /// <param name="width">The grid width.</param>
    /// <param name="height">The grid height.</param>
    /// <param name="particles">How many walkers to release after the seed.</param>
    /// <param name="stickiness">The percentage chance (1 to 100) that a walker touching the cluster sticks; lower values give denser, rounder clusters.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The grown cluster; walkers that wander too long are abandoned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static DiffusionAggregation Grow(int width, int height, int particles, int stickiness, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfNegative(particles);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(particles, MostParticles);
        ArgumentOutOfRangeException.ThrowIfLessThan(stickiness, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(stickiness, 100);
        var order = new int[height, width];
        order[height / 2, width / 2] = 1;
        var placed = 1;
        var wanderLimit = width * height * 40;
        for (var released = 0; released < particles; released++)
        {
            var (x, y) = EdgeCell(width, height, random);
            if (order[y, x] != 0)
            {
                continue;
            }

            for (var walk = 0; walk < wanderLimit; walk++)
            {
                if (Touches(order, x, y) && random.Next(100) < stickiness)
                {
                    order[y, x] = ++placed;
                    break;
                }

                var (dx, dy) = Steps[random.Next(Steps.Length)];
                var (nx, ny) = (x + dx, y + dy);
                if (nx >= 0 && ny >= 0 && nx < width && ny < height && order[ny, nx] == 0)
                {
                    (x, y) = (nx, ny);
                }
            }
        }

        return new DiffusionAggregation(order, placed);
    }

    /// <summary>Draws the cluster, the oldest particles darkest.</summary>
    /// <param name="shaded">Shade by arrival order; otherwise every particle is <c>#</c>.</param>
    /// <returns>One line per row; empty cells are spaces.</returns>
    public IReadOnlyList<string> Render(bool shaded)
    {
        var lines = new List<string>();
        for (var y = 0; y < Order.GetLength(0); y++)
        {
            var line = new char[Order.GetLength(1)];
            for (var x = 0; x < line.Length; x++)
            {
                var arrival = Order[y, x];
                line[x] = arrival == 0 ? ' ' : shaded ? Shades[Math.Min(Shades.Length - 1, (arrival - 1) * Shades.Length / Placed)] : '#';
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }

    private static (int X, int Y) EdgeCell(int width, int height, Random random)
    {
        var along = random.Next(2 * (width + height));
        return along switch
        {
            _ when along < width => (along, 0),
            _ when along < 2 * width => (along - width, height - 1),
            _ when along < 2 * width + height => (0, along - 2 * width),
            _ => (width - 1, along - 2 * width - height),
        };
    }

    private static bool Touches(int[,] order, int x, int y)
    {
        foreach (var (dx, dy) in Steps)
        {
            var (nx, ny) = (x + dx, y + dy);
            if (nx >= 0 && ny >= 0 && nx < order.GetLength(1) && ny < order.GetLength(0) && order[ny, nx] != 0)
            {
                return true;
            }
        }

        return false;
    }
}
