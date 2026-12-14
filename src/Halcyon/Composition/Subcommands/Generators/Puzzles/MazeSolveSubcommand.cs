using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon maze-solve</c>: finds the shortest way through a text maze, such as one drawn by <c>halcyon maze</c>, and marks it.</summary>
internal sealed class MazeSolveSubcommand : PlainTextSubcommand
{
    /// <inheritdoc />
    public override string Name => "maze-solve";

    /// <inheritdoc />
    public override string Summary => "Mark the shortest route through a text maze.";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon maze-solve [<file> | -]   (# is wall; the way in and out are gaps in the outer wall)";

    /// <inheritdoc />
    protected override ExitCode Execute(string text, SubcommandIo io)
    {
        string? solved;
        try
        {
            solved = MazeSolver.Solve(text);
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        if (solved is null)
        {
            io.Error.WriteLine("halcyon maze-solve: there is no way from the way in to the way out.");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(solved);
        return ExitCode.Success;
    }
}
