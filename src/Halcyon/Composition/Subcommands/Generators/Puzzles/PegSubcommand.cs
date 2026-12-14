using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon peg</c>: draws a peg-solitaire board and solves it down to a single peg.</summary>
internal sealed class PegSubcommand : OptionsSubcommand<(PegBoardKind Board, string? Hole, bool Solve, bool Steps)>
{
    private const string BoardOption = "--board";
    private const string Hole = "--hole";
    private const string Solve = "--solve";
    private const string Steps = "--steps";

    private static readonly NamedChoices<PegBoardKind> Boards = new("board", ("english", PegBoardKind.English), ("triangle", PegBoardKind.Triangle));

    /// <inheritdoc />
    public override string Name => "peg";

    /// <inheritdoc />
    public override string Summary => "Draw a peg-solitaire board (English cross or triangle) and solve it down to one peg.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon peg [{BoardOption} {Boards.Usage}] [{Hole} <cell>] [{Solve} [{Steps}]]   (cells like D4; the hole starts empty, default the centre or top)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [BoardOption, Hole];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solve, Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (PegBoardKind Board, string? Hole, bool Solve, bool Steps) options, out string? problem)
    {
        options = default;
        if (parsed.Has(Steps) && !parsed.Has(Solve))
        {
            problem = $"{Steps} needs {Solve}.";
            return false;
        }

        if (!Boards.TryResolve(parsed, BoardOption, PegBoardKind.English, out var board, out problem))
        {
            return false;
        }

        parsed.TryGet(Hole, out var hole);
        options = (board, hole, parsed.Has(Solve), parsed.Has(Steps));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((PegBoardKind Board, string? Hole, bool Solve, bool Steps) options, SubcommandIo io)
    {
        var board = PegSolitaire.Create(options.Board);
        var hole = options.Hole is null ? board.DefaultHole() : board.Find(options.Hole);
        if (hole < 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"'{options.Hole}' is not a cell of the {options.Board.ToString().ToLowerInvariant()} board.");
        }

        var pegs = board.Start(hole);
        Print(io, board, pegs);
        if (!options.Solve)
        {
            return ExitCode.Success;
        }

        io.Out.WriteLine();
        if (board.Solve(pegs) is not { } jumps)
        {
            io.Out.WriteLine("no solution: this start cannot be reduced to one peg");
            return ExitCode.Of(1);
        }

        io.Out.WriteLine($"{jumps.Count} jumps: {string.Join(", ", jumps.Select(jump => $"{board.Name(jump.From)}-{board.Name(jump.To)}"))}");
        if (options.Steps)
        {
            for (var step = 0; step < jumps.Count; step++)
            {
                pegs = PegSolitaire.Apply(pegs, jumps[step]);
                io.Out.WriteLine();
                io.Out.WriteLine($"after jump {step + 1} ({board.Name(jumps[step].From)} over {board.Name(jumps[step].Over)} to {board.Name(jumps[step].To)}):");
                Print(io, board, pegs);
            }
        }

        return ExitCode.Success;
    }

    private static void Print(SubcommandIo io, PegSolitaire board, ulong pegs)
    {
        foreach (var line in board.Render(pegs))
        {
            io.Out.WriteLine(line);
        }
    }
}
