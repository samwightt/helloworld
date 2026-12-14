namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The sliding-tile puzzle (the 8-puzzle and 15-puzzle): tiles 1 to n²-1 and a blank (0) to be put in reading order, solved optimally with IDA* and the Manhattan distance.</summary>
internal static class SlidingPuzzle
{
    /// <summary>The smallest board side.</summary>
    public const int LeastSize = 2;

    /// <summary>The largest board side.</summary>
    public const int MostSize = 4;

    /// <summary>The most search nodes <see cref="Solve" /> will visit before giving up.</summary>
    public const int NodeLimit = 4_000_000;

    private static readonly (char Name, int Row, int Column)[] Directions = [('U', -1, 0), ('D', 1, 0), ('L', 0, -1), ('R', 0, 1)];

    /// <summary>Makes the solved board.</summary>
    /// <param name="size">The board side.</param>
    /// <returns>The tiles in reading order, the blank (0) last.</returns>
    public static int[] Solved(int size) => [.. Enumerable.Range(1, size * size - 1), 0];

    /// <summary>Scrambles the solved board by sliding the blank about, so the result is always solvable.</summary>
    /// <param name="size"><see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="moves">How many slides to make (at least 0).</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The scrambled tiles.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static int[] Shuffle(int size, int moves, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        ArgumentOutOfRangeException.ThrowIfNegative(moves);
        var tiles = Solved(size);
        var blank = tiles.Length - 1;
        var previous = -1;
        for (var step = 0; step < moves; step++)
        {
            var options = Neighbours(blank, size).Where(cell => cell != previous).ToList();
            var next = options[random.Next(options.Count)];
            (tiles[blank], tiles[next]) = (tiles[next], tiles[blank]);
            previous = blank;
            blank = next;
        }

        return tiles;
    }

    /// <summary>Reads a board.</summary>
    /// <param name="text">Numbers separated by spaces, commas or <c>/</c>; <c>0</c> or <c>_</c> is the blank.</param>
    /// <returns>The tiles.</returns>
    /// <exception cref="FormatException">The numbers are not each of 0 to n²-1 once for a square board of a supported size.</exception>
    public static int[] Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var words = text.Split([' ', ',', '/', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries);
        var size = (int)Math.Round(Math.Sqrt(words.Length));
        if (size is < LeastSize or > MostSize || size * size != words.Length)
        {
            throw new FormatException($"A board has {LeastSize * LeastSize}, 9 or 16 tiles; got {words.Length}.");
        }

        var tiles = words.Select(word => word == "_" ? 0 : int.TryParse(word, out var number) ? number : throw new FormatException($"'{word}' is not a tile number.")).ToArray();
        if (!tiles.Order().SequenceEqual(Enumerable.Range(0, tiles.Length)))
        {
            throw new FormatException($"A board uses each of 0 (the blank) to {tiles.Length - 1} exactly once.");
        }

        return tiles;
    }

    /// <summary>Tells whether the board can reach the solved position.</summary>
    /// <param name="tiles">The tiles.</param>
    /// <returns><see langword="true" /> when a solution exists.</returns>
    public static bool IsSolvable(int[] tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        var size = SideOf(tiles);
        var flat = tiles.Where(tile => tile != 0).ToArray();
        var inversions = 0;
        for (var i = 0; i < flat.Length; i++)
        {
            for (var j = i + 1; j < flat.Length; j++)
            {
                inversions += flat[i] > flat[j] ? 1 : 0;
            }
        }

        if (size % 2 == 1)
        {
            return inversions % 2 == 0;
        }

        var blankRowFromBottom = size - Array.IndexOf(tiles, 0) / size;
        return (inversions + blankRowFromBottom) % 2 == 1;
    }

    /// <summary>Finds a shortest sequence of slides.</summary>
    /// <param name="tiles">The tiles.</param>
    /// <returns>The directions the blank moves (<c>U</c>, <c>D</c>, <c>L</c>, <c>R</c>), or <see langword="null" /> when the board is unsolvable.</returns>
    /// <exception cref="InvalidOperationException">The search exceeded <see cref="NodeLimit" /> nodes.</exception>
    public static string? Solve(int[] tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        if (!IsSolvable(tiles))
        {
            return null;
        }

        return new Search((int[])tiles.Clone(), SideOf(tiles)).Run();
    }

    /// <summary>Plays slides on a board.</summary>
    /// <param name="tiles">The tiles.</param>
    /// <param name="moves">Blank directions (<c>U</c>, <c>D</c>, <c>L</c>, <c>R</c>).</param>
    /// <returns>The resulting tiles.</returns>
    /// <exception cref="ArgumentException">A move is unknown or leaves the board.</exception>
    public static int[] Apply(int[] tiles, string moves)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        ArgumentNullException.ThrowIfNull(moves);
        var size = SideOf(tiles);
        var result = (int[])tiles.Clone();
        var blank = Array.IndexOf(result, 0);
        foreach (var move in moves)
        {
            var (_, dr, dc) = Directions.FirstOrDefault(direction => direction.Name == move);
            var row = blank / size + dr;
            var column = blank % size + dc;
            if ((dr, dc) == (0, 0) || row < 0 || column < 0 || row >= size || column >= size)
            {
                throw new ArgumentException($"Move '{move}' is not possible.", nameof(moves));
            }

            var next = row * size + column;
            (result[blank], result[next]) = (result[next], result[blank]);
            blank = next;
        }

        return result;
    }

    /// <summary>Draws a board.</summary>
    /// <param name="tiles">The tiles.</param>
    /// <returns>One line per row, tiles right-aligned and the blank as <c>_</c>.</returns>
    public static IReadOnlyList<string> Render(int[] tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        var size = SideOf(tiles);
        var width = (tiles.Length - 1).ToString().Length;
        return [.. Enumerable.Range(0, size).Select(row => string.Join(' ', tiles.Skip(row * size).Take(size).Select(tile => (tile == 0 ? "_" : tile.ToString()).PadLeft(width))))];
    }

    private static int SideOf(int[] tiles) => (int)Math.Round(Math.Sqrt(tiles.Length));

    private static IEnumerable<int> Neighbours(int cell, int size)
    {
        foreach (var (_, dr, dc) in Directions)
        {
            var row = cell / size + dr;
            var column = cell % size + dc;
            if (row >= 0 && column >= 0 && row < size && column < size)
            {
                yield return row * size + column;
            }
        }
    }

    private sealed class Search(int[] tiles, int size)
    {
        private readonly List<char> path = [];
        private int blank = Array.IndexOf(tiles, 0);
        private int nodes;

        public string Run()
        {
            var start = Heuristic();
            var bound = start;
            while (true)
            {
                var next = Visit(0, bound, -1, start);
                if (next < 0)
                {
                    return new string([.. path]);
                }

                bound = next;
            }
        }

        private int Heuristic() => tiles.Select((tile, cell) => tile == 0 ? 0 : Distance(tile, cell)).Sum();

        private int Distance(int tile, int cell) => Math.Abs((tile - 1) / size - cell / size) + Math.Abs((tile - 1) % size - cell % size);

        // Returns -1 when solved, otherwise the smallest f that exceeded the bound.
        private int Visit(int cost, int bound, int previousDirection, int estimate)
        {
            var f = cost + estimate;
            if (f > bound)
            {
                return f;
            }

            if (estimate == 0)
            {
                return -1;
            }

            if (++nodes > NodeLimit)
            {
                throw new InvalidOperationException($"No solution found within {NodeLimit} search nodes; the board is too scrambled.");
            }

            var least = int.MaxValue;
            for (var direction = 0; direction < Directions.Length; direction++)
            {
                if (previousDirection >= 0 && direction == (previousDirection ^ 1))
                {
                    continue;
                }

                var (name, dr, dc) = Directions[direction];
                var row = blank / size + dr;
                var column = blank % size + dc;
                if (row < 0 || column < 0 || row >= size || column >= size)
                {
                    continue;
                }

                var next = row * size + column;
                var tile = tiles[next];
                var change = Distance(tile, blank) - Distance(tile, next);
                var old = blank;
                tiles[old] = tile;
                tiles[next] = 0;
                blank = next;
                path.Add(name);
                var result = Visit(cost + 1, bound, direction, estimate + change);
                if (result < 0)
                {
                    return -1;
                }

                path.RemoveAt(path.Count - 1);
                blank = old;
                tiles[next] = tile;
                tiles[old] = 0;
                least = Math.Min(least, result);
            }

            return least;
        }
    }
}
