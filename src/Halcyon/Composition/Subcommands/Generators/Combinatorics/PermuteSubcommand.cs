using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon permute</c>: lists the orderings or the selections of the words given, with their total count.</summary>
internal sealed class PermuteSubcommand : OperandsSubcommand<PermuteSubcommand.PermuteOptions, string>
{
    private const string Choose = "--choose";
    private const string Combinations = "--combinations";
    private const string Limit = "--limit";
    private const string Join = "--join";

    /// <summary>The validated options of <c>halcyon permute</c>.</summary>
    /// <param name="Choose">How many items each line holds, or <see langword="null" /> for all of them.</param>
    /// <param name="Combinations">Whether to list unordered selections instead of orderings.</param>
    /// <param name="Limit">The most lines to print.</param>
    /// <param name="Join">The text between the items of a line.</param>
    internal sealed record PermuteOptions(int? Choose, bool Combinations, int Limit, string Join);

    /// <inheritdoc />
    public override string Name => "permute";

    /// <inheritdoc />
    public override string Summary => "List the orderings or selections of some words, with the total count.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon permute <word>... [{Choose} <k>] [{Combinations}] [{Limit} <n>] [{Join} <text>]   (default: every ordering, up to 100 lines)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one word.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Choose, Limit, Join];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Combinations];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out PermuteOptions options, out string? problem)
    {
        options = new PermuteOptions(null, false, 100, " ");
        var items = parsed.Positionals.Count;
        if (!parsed.TryGetBoundedNumber(Choose, 0, items, items, out var choose, out problem)
            || !parsed.TryGetBoundedNumber(Limit, 1, 10_000, 100, out var limit, out problem))
        {
            return false;
        }

        options = new PermuteOptions(choose, parsed.Has(Combinations), limit, parsed.TryGet(Join, out var join) ? join : " ");
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, PermuteOptions options, out string operand, out string? problem)
    {
        operand = text;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(PermuteOptions options, IReadOnlyList<string> operands, SubcommandIo io)
    {
        var size = options.Choose ?? operands.Count;
        var lines = options.Combinations ? Arrangements.Combinations(operands, size) : Arrangements.Permutations(operands, size);
        foreach (var line in lines.Take(options.Limit))
        {
            io.Out.WriteLine(string.Join(options.Join, line));
        }

        var total = options.Combinations ? Arrangements.CountCombinations(operands.Count, size) : Arrangements.CountPermutations(operands.Count, size);
        io.Out.WriteLine(total > options.Limit ? $"({options.Limit} of {total} shown)" : $"({total} in all)");
        return ExitCode.Success;
    }
}
