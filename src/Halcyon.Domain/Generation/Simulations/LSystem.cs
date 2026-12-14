using System.Text;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// A Lindenmayer system: an axiom (starting string) and rewriting rules that replace every symbol, all at once, in each generation
/// (<c>A=AB, B=A</c> turns <c>A</c> into <c>AB</c>, <c>ABA</c>, <c>ABAAB</c> ...). Symbols without a rule stay as they are.
/// The result can be drawn with turtle graphics on a grid of cells.
/// </summary>
internal sealed class LSystem
{
    /// <summary>The most generations that can be expanded.</summary>
    public const int MostGenerations = 20;

    /// <summary>The most symbols an expansion may reach before it is refused.</summary>
    public const int MostSymbols = 200_000;

    /// <summary>The largest width and height, in cells, of a drawing.</summary>
    public const int MostDrawingWidth = 300, MostDrawingHeight = 150;

    private readonly string _axiom;
    private readonly IReadOnlyDictionary<char, string> _rules;

    private LSystem(string axiom, IReadOnlyDictionary<char, string> rules)
    {
        _axiom = axiom;
        _rules = rules;
    }

    /// <summary>Creates a system.</summary>
    /// <param name="axiom">The starting string: at least one symbol, none of them whitespace.</param>
    /// <param name="rules">The rewriting rules: each key is one symbol (not whitespace) and each value what it becomes (not empty, no whitespace).</param>
    /// <returns>The system.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The axiom or a rule is empty, has whitespace, or a rule's name is not a single symbol.</exception>
    public static LSystem Create(string axiom, IReadOnlyDictionary<string, string> rules)
    {
        ArgumentNullException.ThrowIfNull(axiom);
        ArgumentNullException.ThrowIfNull(rules);
        if (axiom.Length == 0 || axiom.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("The axiom needs at least one symbol and no spaces.", nameof(axiom));
        }

        var parsed = new Dictionary<char, string>();
        foreach (var (name, replacement) in rules)
        {
            if (name.Length != 1 || char.IsWhiteSpace(name[0]))
            {
                throw new ArgumentException($"A rule is named by one symbol, not '{name}'.", nameof(rules));
            }

            if (replacement.Length == 0 || replacement.Any(char.IsWhiteSpace))
            {
                throw new ArgumentException($"The rule for '{name}' needs a replacement with no spaces.", nameof(rules));
            }

            parsed[name[0]] = replacement;
        }

        return new LSystem(axiom, parsed);
    }

    /// <summary>Rewrites the axiom.</summary>
    /// <param name="generations">How many times to apply the rules, from 0 (the axiom itself) to <see cref="MostGenerations" />.</param>
    /// <returns>The resulting string.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="generations" /> is outside its range.</exception>
    /// <exception cref="InvalidOperationException">The string would exceed <see cref="MostSymbols" /> symbols.</exception>
    public string Expand(int generations)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(generations);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(generations, MostGenerations);
        var current = _axiom;
        for (var generation = 1; generation <= generations; generation++)
        {
            var next = new StringBuilder();
            foreach (var symbol in current)
            {
                next.Append(_rules.TryGetValue(symbol, out var replacement) ? replacement : symbol);
                if (next.Length > MostSymbols)
                {
                    throw new InvalidOperationException($"Generation {generation} grows beyond {MostSymbols} symbols; use fewer generations or a slower-growing rule.");
                }
            }

            current = next.ToString();
        }

        return current;
    }

    /// <summary>Draws a string with turtle graphics, one cell per step.</summary>
    /// <param name="symbols">The commands: <c>F</c> or <c>G</c> step forward and mark the cell, <c>f</c> steps without marking, <c>+</c> turns right and <c>-</c> left by 90 degrees, <c>[</c> remembers the position and heading and <c>]</c> returns to them. Other symbols are ignored. The turtle starts at the top-left heading east.</param>
    /// <returns>The rows of the smallest rectangle holding the marked cells, <c>#</c> for a marked cell, with trailing spaces removed; empty when nothing was marked.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="symbols" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">The drawing would be wider than <see cref="MostDrawingWidth" /> or taller than <see cref="MostDrawingHeight" /> cells.</exception>
    public static IReadOnlyList<string> Draw(string symbols)
    {
        ArgumentNullException.ThrowIfNull(symbols);
        (int X, int Y)[] headings = [(1, 0), (0, 1), (-1, 0), (0, -1)];
        var marked = new HashSet<(int, int)>();
        var saved = new Stack<(int X, int Y, int Heading)>();
        int x = 0, y = 0, heading = 0;
        foreach (var symbol in symbols)
        {
            switch (symbol)
            {
                case 'F' or 'G' or 'f':
                    (x, y) = (x + headings[heading].X, y + headings[heading].Y);
                    if (symbol != 'f')
                    {
                        marked.Add((x, y));
                    }

                    break;
                case '+':
                    heading = (heading + 1) % 4;
                    break;
                case '-':
                    heading = (heading + 3) % 4;
                    break;
                case '[':
                    saved.Push((x, y, heading));
                    break;
                case ']' when saved.Count > 0:
                    (x, y, heading) = saved.Pop();
                    break;
            }
        }

        if (marked.Count == 0)
        {
            return [];
        }

        var (left, right) = (marked.Min(cell => cell.Item1), marked.Max(cell => cell.Item1));
        var (top, bottom) = (marked.Min(cell => cell.Item2), marked.Max(cell => cell.Item2));
        if (right - left + 1 > MostDrawingWidth || bottom - top + 1 > MostDrawingHeight)
        {
            throw new InvalidOperationException($"The drawing would be {right - left + 1} by {bottom - top + 1} cells; the most is {MostDrawingWidth} by {MostDrawingHeight}. Use fewer generations.");
        }

        return Enumerable.Range(top, bottom - top + 1)
            .Select(row => new string(Enumerable.Range(left, right - left + 1).Select(column => marked.Contains((column, row)) ? '#' : ' ').ToArray()).TrimEnd())
            .ToList();
    }
}
