using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon slide</c>: scrambles or reads a sliding-tile puzzle and solves it optimally.</summary>
internal sealed class SlideSubcommand : OptionsSubcommand<(int Size, int Shuffle, int Seed, string? Board, bool Solve, bool Steps)>
{
    private const string Size = "--size";
    private const string Shuffle = "--shuffle";
    private const string Seed = "--seed";
    private const string Board = "--board";
    private const string Solve = "--solve";
    private const string Steps = "--steps";

    /// <inheritdoc />
    public override string Name => "slide";

    /// <inheritdoc />
    public override string Summary => "Scramble a sliding-tile puzzle (8- or 15-puzzle), or read one, and solve it optimally.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon slide [{Size} <2-4> [{Shuffle} <n>] [{Seed} <n>] | {Board} <tiles>] [{Solve} [{Steps}]]   (tiles like '1 2 3/4 5 6/7 0 8', 0 or _ is the blank)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Shuffle, Seed, Board];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solve, Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Shuffle, int Seed, string? Board, bool Solve, bool Steps) options, out string? problem)
    {
        options = default;
        if (parsed.TryGet(Board, out _) && (parsed.TryGet(Size, out _) || parsed.TryGet(Shuffle, out _) || parsed.TryGet(Seed, out _)))
        {
            problem = $"{Board} cannot be combined with {Size}, {Shuffle} or {Seed}.";
            return false;
        }

        if (parsed.Has(Steps) && !parsed.Has(Solve))
        {
            problem = $"{Steps} needs {Solve}.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Size, SlidingPuzzle.LeastSize, SlidingPuzzle.MostSize, 3, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Shuffle, 0, 1000, 30, out var shuffle, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        parsed.TryGet(Board, out var board);
        options = (size, shuffle, seed, board, parsed.Has(Solve), parsed.Has(Steps));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Shuffle, int Seed, string? Board, bool Solve, bool Steps) options, SubcommandIo io)
    {
        int[] tiles;
        try
        {
            tiles = options.Board is { } text ? SlidingPuzzle.Parse(text) : SlidingPuzzle.Shuffle(options.Size, options.Shuffle, new Random(options.Seed));
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        Print(io, tiles);
        if (!options.Solve)
        {
            return ExitCode.Success;
        }

        string? moves;
        try
        {
            moves = SlidingPuzzle.Solve(tiles);
        }
        catch (InvalidOperationException exception)
        {
            io.Error.WriteLine($"halcyon slide: {exception.Message}");
            return ExitCode.Of(1);
        }

        io.Out.WriteLine();
        if (moves is null)
        {
            io.Out.WriteLine("no solution: this position is unreachable (half of all arrangements are)");
            return ExitCode.Of(1);
        }

        io.Out.WriteLine(moves.Length == 0 ? "already solved" : $"{moves.Length} moves (blank direction): {moves}");
        if (options.Steps)
        {
            for (var step = 1; step <= moves.Length; step++)
            {
                io.Out.WriteLine();
                io.Out.WriteLine($"after move {step} ({moves[step - 1]}):");
                Print(io, SlidingPuzzle.Apply(tiles, moves[..step]));
            }
        }

        return ExitCode.Success;
    }

    private static void Print(SubcommandIo io, int[] tiles)
    {
        foreach (var row in SlidingPuzzle.Render(tiles))
        {
            io.Out.WriteLine(row);
        }
    }
}
