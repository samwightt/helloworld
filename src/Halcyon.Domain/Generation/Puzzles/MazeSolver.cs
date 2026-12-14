namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Solves a maze drawn in text: <c>#</c> is wall, anything else is open floor, and the way in and out are the gaps in the outer wall.</summary>
internal static class MazeSolver
{
    /// <summary>The character that marks the route in the solved drawing.</summary>
    public const char RouteMark = '.';

    /// <summary>Finds the shortest route between the first and last gaps in the outer wall (reading top to bottom, left to right).</summary>
    /// <param name="drawing">The maze, one row per line; short lines are padded with walls.</param>
    /// <returns>The drawing with the route marked, or <see langword="null" /> when the two gaps are not connected.</returns>
    /// <exception cref="FormatException">The drawing is empty, or its outer wall has fewer than two gaps.</exception>
    public static string? Solve(string drawing)
    {
        var lines = drawing.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
        var width = lines.Max(line => line.Length);
        if (string.IsNullOrWhiteSpace(drawing) || width == 0)
        {
            throw new FormatException("The maze is empty.");
        }

        var grid = lines.Select(line => line.PadRight(width, '#').ToCharArray()).ToArray();
        var gaps = Gaps(grid);
        if (gaps.Count < 2)
        {
            throw new FormatException("A maze needs a way in and a way out: at least two gaps in its outer wall.");
        }

        var route = ShortestRoute(grid, gaps[0], gaps[^1]);
        if (route is null)
        {
            return null;
        }

        foreach (var (row, column) in route)
        {
            grid[row][column] = RouteMark;
        }

        return string.Join('\n', grid.Select(row => new string(row).TrimEnd()));
    }

    private static List<(int Row, int Column)> Gaps(char[][] grid)
    {
        var (rows, columns) = (grid.Length, grid[0].Length);
        var gaps = new List<(int, int)>();
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var onBorder = row == 0 || column == 0 || row == rows - 1 || column == columns - 1;
                if (onBorder && grid[row][column] != '#')
                {
                    gaps.Add((row, column));
                }
            }
        }

        return gaps;
    }

    private static List<(int Row, int Column)>? ShortestRoute(char[][] grid, (int Row, int Column) start, (int Row, int Column) goal)
    {
        var came = new Dictionary<(int, int), (int, int)> { [start] = start };
        var queue = new Queue<(int Row, int Column)>([start]);
        while (queue.Count > 0)
        {
            var here = queue.Dequeue();
            if (here == goal)
            {
                var route = new List<(int Row, int Column)> { here };
                while (route[^1] != start)
                {
                    route.Add(came[route[^1]]);
                }

                return route;
            }

            foreach (var (dRow, dColumn) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                var next = (Row: here.Row + dRow, Column: here.Column + dColumn);
                if (next.Row >= 0 && next.Row < grid.Length && next.Column >= 0 && next.Column < grid[0].Length && grid[next.Row][next.Column] != '#' && !came.ContainsKey(next))
                {
                    came[next] = here;
                    queue.Enqueue(next);
                }
            }
        }

        return null;
    }
}
