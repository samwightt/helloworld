using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>A random walk on the square lattice: at each step the walker moves one cell up, down, left or right at random. A plain walk wanders about √n cells from its start after n steps; a self-avoiding walk may never revisit a cell, so it spreads out faster (about n^¾) and may trap itself in a dead end.</summary>
internal sealed class RandomWalk
{
    /// <summary>The most steps in a walk.</summary>
    public const int MostSteps = 100_000;

    /// <summary>The most walks in an estimate.</summary>
    public const int MostWalks = 5000;

    /// <summary>The smallest side of the drawing.</summary>
    public const int LeastSide = 10;

    /// <summary>The largest side of the drawing.</summary>
    public const int MostSide = 200;

    private RandomWalk(IReadOnlyList<(int X, int Y)> path, bool trapped)
    {
        Path = path;
        Trapped = trapped;
    }

    /// <summary>Gets the visited cells in order, starting at the origin.</summary>
    public IReadOnlyList<(int X, int Y)> Path { get; }

    /// <summary>Gets a value indicating whether a self-avoiding walk stopped early because every neighbour had been visited.</summary>
    public bool Trapped { get; }

    /// <summary>Gets the number of steps actually taken.</summary>
    public int Steps => Path.Count - 1;

    /// <summary>Gets the straight-line distance from the start to the end.</summary>
    public double Displacement => Math.Sqrt(Math.Pow(Path[^1].X, 2) + Math.Pow(Path[^1].Y, 2));

    /// <summary>Gets how many distinct cells were visited.</summary>
    public int Distinct => Path.Distinct().Count();

    /// <summary>Walks.</summary>
    /// <param name="steps">How many steps, 1 to <see cref="MostSteps" />.</param>
    /// <param name="selfAvoiding">Never step onto a visited cell; the walk ends early if it is trapped.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The walk.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The steps are out of range.</exception>
    public static RandomWalk Take(int steps, bool selfAvoiding, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(steps, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        (int X, int Y)[] moves = [(1, 0), (-1, 0), (0, 1), (0, -1)];
        var path = new List<(int X, int Y)>(steps + 1) { (0, 0) };
        var visited = new HashSet<(int, int)> { (0, 0) };
        var here = (X: 0, Y: 0);
        for (var step = 0; step < steps; step++)
        {
            var options = selfAvoiding ? moves.Where(move => !visited.Contains((here.X + move.X, here.Y + move.Y))).ToArray() : moves;
            if (options.Length == 0)
            {
                return new RandomWalk(path, true);
            }

            var move = options[random.Next(options.Length)];
            here = (here.X + move.X, here.Y + move.Y);
            path.Add(here);
            visited.Add(here);
        }

        return new RandomWalk(path, false);
    }

    /// <summary>Walks many times and reports the root-mean-square distance from the start, which for a plain walk is √steps.</summary>
    /// <param name="steps">How many steps each walk takes.</param>
    /// <param name="walks">How many walks, 1 to <see cref="MostWalks" />.</param>
    /// <param name="selfAvoiding">Whether the walks avoid themselves.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The root-mean-square end distance, and how many walks were trapped before taking all their steps.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static (double RootMeanSquare, int Trapped) Spread(int steps, int walks, bool selfAvoiding, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(walks, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(walks, MostWalks);
        var results = Enumerable.Range(0, walks).Select(_ => Take(steps, selfAvoiding, random)).ToArray();
        return (Math.Sqrt(results.Average(walk => walk.Displacement * walk.Displacement)), results.Count(walk => walk.Trapped));
    }

    /// <summary>Draws the walk scaled to fit: the path as <c>.</c>, cells visited more than once as <c>*</c>, the start as <c>S</c> and the end as <c>E</c>.</summary>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <returns>The picture, one line per row.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        int minX = Path.Min(p => p.X), maxX = Path.Max(p => p.X), minY = Path.Min(p => p.Y), maxY = Path.Max(p => p.Y);
        // Rows per unit; a column is half as tall as a row, so columns per unit are double that. Never magnify beyond one row per unit.
        var rowsPerUnit = Math.Min(1.0, Math.Min((width - 1) / (2.0 * Math.Max(1, maxX - minX)), (height - 1) / (double)Math.Max(1, maxY - minY)));
        (double Column, double Row) Place((int X, int Y) p) => ((p.X - minX) * 2 * rowsPerUnit, (p.Y - minY) * rowsPerUnit);
        var canvas = new PlotCanvas(width, height, 0, width - 1, 0, height - 1);
        var counts = new Dictionary<(int, int), int>();
        foreach (var point in Path)
        {
            var (column, row) = Place(point);
            var cell = ((int)Math.Round(column), (int)Math.Round(row));
            counts[cell] = counts.GetValueOrDefault(cell) + 1;
        }

        foreach (var ((column, row), count) in counts)
        {
            canvas.Put(column, row, count > 1 ? '*' : '.');
        }

        var start = Place(Path[0]);
        var end = Place(Path[^1]);
        canvas.Put(start.Column, start.Row, 'S');
        canvas.Put(end.Column, end.Row, 'E');
        return canvas.Lines();
    }
}
