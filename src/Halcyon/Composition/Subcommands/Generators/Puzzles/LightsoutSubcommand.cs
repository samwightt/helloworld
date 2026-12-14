using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon lightsout</c>: makes or reads a Lights Out puzzle and solves it with the fewest presses.</summary>
internal sealed class LightsoutSubcommand : OptionsSubcommand<(int Size, int Seed, string? Board, bool Solve)>
{
    private const string Size = "--size";
    private const string Seed = "--seed";
    private const string Board = "--board";
    private const string Solve = "--solve";

    /// <inheritdoc />
    public override string Name => "lightsout";

    /// <inheritdoc />
    public override string Summary => "Make a Lights Out puzzle, or solve one you give, with the fewest presses.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon lightsout [{Size} <n> [{Seed} <n>] | {Board} <rows>] [{Solve}]   (size {LightsOut.LeastSize} to {LightsOut.MostSize}, default 5; rows like '#../.#./..#' with # for a light)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Seed, Board];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solve];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Seed, string? Board, bool Solve) options, out string? problem)
    {
        options = default;
        if (parsed.TryGet(Board, out _) && (parsed.TryGet(Size, out _) || parsed.TryGet(Seed, out _)))
        {
            problem = $"{Board} cannot be combined with {Size} or {Seed}.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Size, LightsOut.LeastSize, LightsOut.MostSize, 5, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        parsed.TryGet(Board, out var board);
        options = (size, seed, board, parsed.Has(Solve));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Seed, string? Board, bool Solve) options, SubcommandIo io)
    {
        bool[,] board;
        try
        {
            board = options.Board is { } text ? LightsOut.Parse(text) : LightsOut.Random(options.Size, new Random(options.Seed));
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        foreach (var row in LightsOut.Render(board))
        {
            io.Out.WriteLine(row);
        }

        if (!options.Solve)
        {
            return ExitCode.Success;
        }

        io.Out.WriteLine();
        if (LightsOut.Solve(board) is not { } presses)
        {
            io.Out.WriteLine("no solution: this board cannot be switched off");
            return ExitCode.Of(1);
        }

        var count = presses.Cast<bool>().Count(pressed => pressed);
        io.Out.WriteLine($"{count} {(count == 1 ? "press" : "presses")} (X marks the cells to press)");
        foreach (var row in LightsOut.Render(board, presses))
        {
            io.Out.WriteLine(row);
        }

        return ExitCode.Success;
    }
}
