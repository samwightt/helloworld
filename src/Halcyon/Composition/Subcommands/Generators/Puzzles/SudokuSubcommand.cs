using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary>
/// <c>halcyon sudoku</c>: prints a Sudoku puzzle with exactly one solution, and with <c>--solution</c> the solved grid too.
/// </summary>
internal sealed class SudokuSubcommand : ISubcommand
{
    private const string Clues = "--clues";
    private const string Seed = "--seed";
    private const string Solution = "--solution";
    private const int DefaultClues = 30;

    /// <inheritdoc />
    public string Name => "sudoku";

    /// <inheritdoc />
    public string Summary => "Print a Sudoku puzzle with a single solution (and optionally the solution).";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon sudoku [{Clues} <n>] [{Seed} <n>] [{Solution}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Clues, Seed], [Solution], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Clues, Sudoku.LeastClues, Sudoku.MostClues, DefaultClues, out var clues, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var sudoku = Sudoku.Create(clues, new Random(seed));
        io.Out.WriteLine(Sudoku.Render(sudoku.Puzzle));
        if (parsed.Has(Solution))
        {
            io.Out.WriteLine();
            io.Out.WriteLine(Sudoku.Render(sudoku.Solution));
        }

        return ExitCode.Success;
    }
}
