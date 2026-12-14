using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon queens</c>: solves the n-queens puzzle, drawing a solution (the first, or a chosen one) or counting them all.</summary>
internal sealed class QueensSubcommand : OptionsSubcommand<(int Size, int Solution, bool Count)>
{
    private const string Size = "--size";
    private const string Solution = "--solution";
    private const string Count = "--count";

    /// <inheritdoc />
    public override string Name => "queens";

    /// <inheritdoc />
    public override string Summary => "Solve the n-queens puzzle: draw a solution, or count them all.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon queens [{Size} <n>] [{Solution} <k>] [{Count}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Solution];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Count];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Solution, bool Count) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, NQueens.MinimumSize, NQueens.MaximumSize, 8, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Solution, 1, 1_000_000, 1, out var solution, out problem))
        {
            return false;
        }

        if (parsed.Has(Count) && parsed.TryGet(Solution, out _))
        {
            problem = $"{Count} and {Solution} cannot be used together.";
            return false;
        }

        options = (size, solution, parsed.Has(Count));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Solution, bool Count) options, SubcommandIo io)
    {
        if (options.Count)
        {
            io.Out.WriteLine($"{NQueens.Count(options.Size)} solutions for {options.Size} queens");
            return ExitCode.Success;
        }

        if (NQueens.Solution(options.Size, options.Solution - 1) is not { } solution)
        {
            io.Error.WriteLine($"halcyon queens: there is no solution number {options.Solution} for {options.Size} queens ({NQueens.Count(options.Size)} exist).");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(NQueens.Render(solution, 'Q', '.'));
        return ExitCode.Success;
    }
}
