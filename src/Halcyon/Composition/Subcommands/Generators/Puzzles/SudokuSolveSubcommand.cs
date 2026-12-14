using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon sudoku-solve</c>: solves a Sudoku read from a file or standard input, such as one printed by <c>halcyon sudoku</c>.</summary>
internal sealed class SudokuSolveSubcommand : FlagTextSubcommand
{
    private const string Quiet = "--quiet";

    /// <inheritdoc />
    public override string Name => "sudoku-solve";

    /// <inheritdoc />
    public override string Summary => "Solve a Sudoku read from a file or standard input.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon sudoku-solve [<file> | -] [{Quiet}]";

    /// <inheritdoc />
    protected override string Flag => Quiet;

    /// <inheritdoc />
    protected override ExitCode Execute(string text, bool quiet, SubcommandIo io)
    {
        SudokuSolver.Outcome outcome;
        try
        {
            outcome = SudokuSolver.Solve(SudokuSolver.Parse(text));
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        if (outcome.Solution is null)
        {
            io.Error.WriteLine("halcyon sudoku-solve: this puzzle has no solution.");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(Sudoku.Render(outcome.Solution));
        if (!outcome.Unique && !quiet)
        {
            io.Error.WriteLine("halcyon sudoku-solve: the puzzle has more than one solution; this is the first found.");
        }

        return ExitCode.Success;
    }
}
