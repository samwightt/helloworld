using System.Numerics;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The shapes of peg-solitaire board.</summary>
internal enum PegBoardKind
{
    /// <summary>The 33-hole cross-shaped English board.</summary>
    English,

    /// <summary>The 15-hole triangular board.</summary>
    Triangle,
}

/// <summary>
/// Peg solitaire: pegs fill every hole but one, and a peg may jump over a neighbour into an empty hole,
/// removing the jumped peg; the aim is to leave a single peg. Solved by depth-first search that remembers dead-end positions.
/// </summary>
internal sealed class PegSolitaire
{
    private readonly (int Row, int Column)[] cells;
    private readonly (int From, int Over, int To)[] jumps;
    private readonly PegBoardKind kind;
    private readonly int rows;

    private PegSolitaire(PegBoardKind kind)
    {
        this.kind = kind;
        rows = kind == PegBoardKind.English ? 7 : 5;
        cells = [.. Enumerable.Range(0, rows).SelectMany(row => Enumerable.Range(0, rows).Select(column => (row, column))).Where(cell => Exists(kind, cell.row, cell.column))];
        var directions = kind == PegBoardKind.English
            ? new[] { (0, 1), (0, -1), (1, 0), (-1, 0) }
            : [(0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, -1)];
        jumps = [.. cells.SelectMany((cell, from) => directions
            .Select(step => (From: from, Over: IndexOf(cell.Row + step.Item1, cell.Column + step.Item2), To: IndexOf(cell.Row + 2 * step.Item1, cell.Column + 2 * step.Item2)))
            .Where(jump => jump.Over >= 0 && jump.To >= 0))];
    }

    /// <summary>Gets how many holes the board has.</summary>
    public int Size => cells.Length;

    /// <summary>Makes a board.</summary>
    /// <param name="kind">The board shape.</param>
    /// <returns>The board.</returns>
    public static PegSolitaire Create(PegBoardKind kind) => new(kind);

    /// <summary>Gets the hole that starts empty by default (the centre, or the top of the triangle).</summary>
    /// <returns>A cell index.</returns>
    public int DefaultHole() => kind == PegBoardKind.English ? IndexOf(3, 3) : 0;

    /// <summary>Names a cell as a column letter and a row number, such as <c>D4</c>.</summary>
    /// <param name="cell">The cell index.</param>
    /// <returns>The name.</returns>
    public string Name(int cell) => $"{(char)('A' + cells[cell].Column)}{cells[cell].Row + 1}";

    /// <summary>Finds a cell from its name.</summary>
    /// <param name="name">A name such as <c>D4</c>, in any case.</param>
    /// <returns>The cell index, or -1 when the board has no such cell.</returns>
    public int Find(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (name.Length < 2 || !int.TryParse(name[1..], out var row))
        {
            return -1;
        }

        return IndexOf(row - 1, char.ToUpperInvariant(name[0]) - 'A');
    }

    /// <summary>Makes the starting position: a peg in every hole but one.</summary>
    /// <param name="hole">The empty cell.</param>
    /// <returns>The pegs as a bit set.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="hole" /> is not a cell.</exception>
    public ulong Start(int hole)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(hole);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(hole, Size);
        return ((1UL << Size) - 1) & ~(1UL << hole);
    }

    /// <summary>Lists the jumps open in a position.</summary>
    /// <param name="pegs">The pegs.</param>
    /// <returns>Each legal jump.</returns>
    public IEnumerable<(int From, int Over, int To)> Moves(ulong pegs) =>
        jumps.Where(jump => Has(pegs, jump.From) && Has(pegs, jump.Over) && !Has(pegs, jump.To));

    /// <summary>Plays a jump.</summary>
    /// <param name="pegs">The pegs.</param>
    /// <param name="jump">A jump from <see cref="Moves" />.</param>
    /// <returns>The pegs after it.</returns>
    public static ulong Apply(ulong pegs, (int From, int Over, int To) jump) =>
        (pegs & ~(1UL << jump.From) & ~(1UL << jump.Over)) | (1UL << jump.To);

    /// <summary>Counts the pegs in a position.</summary>
    /// <param name="pegs">The pegs.</param>
    /// <returns>The count.</returns>
    public static int Count(ulong pegs) => BitOperations.PopCount(pegs);

    /// <summary>Finds a sequence of jumps that leaves one peg.</summary>
    /// <param name="start">The starting pegs.</param>
    /// <returns>The jumps in order (empty if already one peg), or <see langword="null" /> when none exists.</returns>
    public IReadOnlyList<(int From, int Over, int To)>? Solve(ulong start)
    {
        var dead = new HashSet<ulong>();
        var path = new List<(int From, int Over, int To)>();
        return Search(start, dead, path) ? path : null;
    }

    /// <summary>Draws a position.</summary>
    /// <param name="pegs">The pegs.</param>
    /// <returns>One line per row: <c>o</c> for a peg, <c>.</c> for an empty hole.</returns>
    public IReadOnlyList<string> Render(ulong pegs)
    {
        var width = 2 * rows + 1;
        var lines = Enumerable.Range(0, rows).Select(_ => new char[width]).ToArray();
        foreach (var line in lines)
        {
            Array.Fill(line, ' ');
        }

        for (var cell = 0; cell < cells.Length; cell++)
        {
            var (row, column) = cells[cell];
            var x = kind == PegBoardKind.English ? 2 * column : rows - 1 - row + 2 * column;
            lines[row][x] = Has(pegs, cell) ? 'o' : '.';
        }

        return [.. lines.Select(line => new string(line).TrimEnd())];
    }

    private static bool Exists(PegBoardKind kind, int row, int column) =>
        kind == PegBoardKind.English ? row is >= 2 and <= 4 || column is >= 2 and <= 4 : column <= row;

    private static bool Has(ulong pegs, int cell) => (pegs >> cell & 1) == 1;

    private int IndexOf(int row, int column) =>
        row < 0 || column < 0 || row >= rows || column >= rows || !Exists(kind, row, column) ? -1 : Array.IndexOf(cells, (row, column));

    private bool Search(ulong pegs, HashSet<ulong> dead, List<(int From, int Over, int To)> path)
    {
        if (Count(pegs) == 1)
        {
            return true;
        }

        if (dead.Contains(pegs))
        {
            return false;
        }

        foreach (var jump in Moves(pegs))
        {
            path.Add(jump);
            if (Search(Apply(pegs, jump), dead, path))
            {
                return true;
            }

            path.RemoveAt(path.Count - 1);
        }

        dead.Add(pegs);
        return false;
    }
}
