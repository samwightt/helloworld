namespace Halcyon.Domain.Generation.Simulations;

/// <summary>Langton's ant and its generalisations: an ant walks a wrapped grid, and on each step turns according to the colour of its cell (a rule string such as <c>RL</c>), advances the cell to the next colour and steps forward. The classic <c>RL</c> rule builds a chaotic mess and then, after about ten thousand steps, a diagonal "highway".</summary>
internal sealed class LangtonAnt
{
    /// <summary>The longest rule, one letter per colour.</summary>
    public const int MostColours = 12;

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 5;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    /// <summary>The most steps in one run.</summary>
    public const int MostSteps = 5_000_000;

    private static readonly (int Row, int Column)[] Headings = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    private readonly string rule;
    private readonly int[,] cells;
    private int row;
    private int column;
    private int heading;

    private LangtonAnt(string rule, int width, int height)
    {
        this.rule = rule;
        cells = new int[height, width];
        row = height / 2;
        column = width / 2;
    }

    /// <summary>Gets the number of steps taken so far.</summary>
    public int Steps { get; private set; }

    /// <summary>Gets the ant's row.</summary>
    public int Row => row;

    /// <summary>Gets the ant's column.</summary>
    public int Column => column;

    /// <summary>Creates an ant in the middle of an empty grid, facing up.</summary>
    /// <param name="rule">One letter per colour: <c>L</c> and <c>R</c> turn a quarter left or right, <c>U</c> turns round and <c>N</c> goes straight on. Case is ignored.</param>
    /// <param name="width">The grid width, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">The grid height, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <returns>The ant, before any steps.</returns>
    /// <exception cref="ArgumentException">The rule is empty, longer than <see cref="MostColours" /> or has a letter other than L, R, U and N.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A side is out of range.</exception>
    public static LangtonAnt Create(string rule, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        var normal = rule.ToUpperInvariant();
        if (normal.Length is 0 or > MostColours || normal.Any(letter => !"LRUN".Contains(letter)))
        {
            throw new ArgumentException($"A rule is 1 to {MostColours} letters from L, R, U and N, such as RL.", nameof(rule));
        }

        return new LangtonAnt(normal, width, height);
    }

    /// <summary>Walks the ant.</summary>
    /// <param name="steps">How many steps to take, up to <see cref="MostSteps" />.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps" /> is out of range.</exception>
    public void Run(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        var height = cells.GetLength(0);
        var width = cells.GetLength(1);
        for (var i = 0; i < steps; i++)
        {
            var colour = cells[row, column];
            heading = (heading + rule[colour] switch { 'R' => 1, 'L' => 3, 'U' => 2, _ => 0 }) % 4;
            cells[row, column] = (colour + 1) % rule.Length;
            row = (row + Headings[heading].Row + height) % height;
            column = (column + Headings[heading].Column + width) % width;
        }

        Steps += steps;
    }

    /// <summary>Counts the cells of each colour.</summary>
    /// <returns>One count per colour in the rule; colour 0 is the untouched background.</returns>
    public int[] ColourCounts()
    {
        var counts = new int[rule.Length];
        foreach (var colour in cells)
        {
            counts[colour]++;
        }

        return counts;
    }

    /// <summary>Draws the grid.</summary>
    /// <param name="glyphs">One character per colour, at least as many as the rule has letters.</param>
    /// <returns>One line per row, with the ant drawn as <c>@</c>.</returns>
    /// <exception cref="ArgumentException">There are fewer glyphs than colours.</exception>
    public IReadOnlyList<string> Render(string glyphs)
    {
        ArgumentNullException.ThrowIfNull(glyphs);
        if (glyphs.Length < rule.Length)
        {
            throw new ArgumentException($"The rule has {rule.Length} colours, so it needs at least that many glyphs.", nameof(glyphs));
        }

        var lines = new List<string>();
        for (var r = 0; r < cells.GetLength(0); r++)
        {
            var line = new char[cells.GetLength(1)];
            for (var c = 0; c < line.Length; c++)
            {
                line[c] = r == row && c == column ? '@' : glyphs[cells[r, c]];
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }
}
