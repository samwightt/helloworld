namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>
/// A perfect maze (exactly one route between any two cells), carved with a randomised depth-first search and drawn in text.
/// The entrance is a gap in the top wall above the first cell, the exit a gap in the bottom wall below the last.
/// </summary>
internal sealed class Maze
{
    /// <summary>The smallest and largest number of cells along a side.</summary>
    public const int LeastSide = 2, MostSide = 60;

    private readonly bool[,] _open;

    private Maze(bool[,] open, int width, int height)
    {
        _open = open;
        Width = width;
        Height = height;
    }

    /// <summary>Gets the number of cells across.</summary>
    public int Width { get; }

    /// <summary>Gets the number of cells down.</summary>
    public int Height { get; }

    /// <summary>
    /// Carves a maze.
    /// </summary>
    /// <param name="width">Cells across, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">Cells down, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="random">The source of randomness; the same sequence gives the same maze.</param>
    /// <returns>The maze.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A side is out of range.</exception>
    public static Maze Create(int width, int height, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);

        var open = new bool[(2 * height) + 1, (2 * width) + 1];
        var visited = new bool[height, width];
        var stack = new Stack<(int Row, int Column)>();
        visited[0, 0] = true;
        open[1, 1] = true;
        stack.Push((0, 0));
        (int Row, int Column)[] steps = [(-1, 0), (1, 0), (0, -1), (0, 1)];
        while (stack.Count > 0)
        {
            var (row, column) = stack.Peek();
            var options = steps
                .Select(step => (Row: row + step.Row, Column: column + step.Column))
                .Where(cell => cell.Row >= 0 && cell.Row < height && cell.Column >= 0 && cell.Column < width && !visited[cell.Row, cell.Column])
                .ToList();
            if (options.Count == 0)
            {
                stack.Pop();
                continue;
            }

            var next = options[random.Next(options.Count)];
            visited[next.Row, next.Column] = true;
            open[(2 * next.Row) + 1, (2 * next.Column) + 1] = true;
            open[row + next.Row + 1, column + next.Column + 1] = true;
            stack.Push(next);
        }

        open[0, 1] = true;
        open[2 * height, (2 * width) - 1] = true;
        return new Maze(open, width, height);
    }

    /// <summary>
    /// Draws the maze.
    /// </summary>
    /// <param name="solution">Whether to mark the route from entrance to exit with dots.</param>
    /// <returns>Lines joined by <c>\n</c>: <c>#</c> for wall, space for passage, <c>.</c> for the route.</returns>
    public string Render(bool solution)
    {
        var route = solution ? Solve() : [];
        var lines = new List<string>();
        for (var row = 0; row < _open.GetLength(0); row++)
        {
            var line = new char[_open.GetLength(1)];
            for (var column = 0; column < line.Length; column++)
            {
                line[column] = route.Contains((row, column)) ? '.' : _open[row, column] ? ' ' : '#';
            }

            lines.Add(new string(line).TrimEnd());
        }

        return string.Join('\n', lines);
    }

    private HashSet<(int Row, int Column)> Solve()
    {
        var rows = _open.GetLength(0);
        var columns = _open.GetLength(1);
        var from = new Dictionary<(int Row, int Column), (int Row, int Column)>();
        var queue = new Queue<(int Row, int Column)>();
        queue.Enqueue((0, 1));
        from[(0, 1)] = (0, 1);
        var goal = (Row: rows - 1, Column: columns - 2);
        (int Row, int Column)[] steps = [(-1, 0), (1, 0), (0, -1), (0, 1)];
        while (queue.Count > 0 && !from.ContainsKey(goal))
        {
            var (row, column) = queue.Dequeue();
            foreach (var step in steps)
            {
                var cell = (Row: row + step.Row, Column: column + step.Column);
                if (cell.Row >= 0 && cell.Row < rows && cell.Column >= 0 && cell.Column < columns && _open[cell.Row, cell.Column] && from.TryAdd(cell, (row, column)))
                {
                    queue.Enqueue(cell);
                }
            }
        }

        var route = new HashSet<(int Row, int Column)>();
        for (var cell = goal; ; cell = from[cell])
        {
            route.Add(cell);
            if (cell == (0, 1))
            {
                break;
            }
        }

        return route;
    }
}
