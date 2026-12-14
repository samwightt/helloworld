using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon nonogram-solve</c>: solves a nonogram printed by <c>halcyon nonogram</c>, filling in the picture.</summary>
internal sealed class NonogramSolveSubcommand : FlagTextSubcommand
{
    private const string Quiet = "--quiet";

    /// <inheritdoc />
    public override string Name => "nonogram-solve";

    /// <inheritdoc />
    public override string Summary => "Solve a nonogram read from a file or standard input.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon nonogram-solve [<file> | -] [{Quiet}]";

    /// <inheritdoc />
    protected override string Flag => Quiet;

    /// <inheritdoc />
    protected override ExitCode Execute(string text, bool quiet, SubcommandIo io)
    {
        NonogramSolver.Outcome outcome;
        try
        {
            outcome = NonogramSolver.Solve(NonogramClues.Parse(text));
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        if (outcome.Picture is null)
        {
            io.Error.WriteLine("halcyon nonogram-solve: this puzzle has no solution.");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(Nonogram.FromPicture(outcome.Picture).Render(true));
        if (!outcome.Unique && !quiet)
        {
            io.Error.WriteLine("halcyon nonogram-solve: the puzzle has more than one solution; this is the first found.");
        }

        return ExitCode.Success;
    }
}
