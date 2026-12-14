using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon partition</c>: counts and lists the integer partitions of a number.</summary>
internal sealed class PartitionSubcommand : OperandsSubcommand<(int Largest, bool Distinct, int Limit), int>
{
    private const string Largest = "--largest";
    private const string Distinct = "--distinct";
    private const string Limit = "--limit";

    /// <inheritdoc />
    public override string Name => "partition";

    /// <inheritdoc />
    public override string Summary => "Count and list the ways to write a number as a sum of whole numbers.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon partition <n>... [{Distinct}] [{Largest} <k>] [{Limit} <m>]   (n up to {IntegerPartitions.Most}; lists 20 partitions by default, {Limit} 0 to only count)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one whole number, for example 10.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Largest, Limit];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Distinct];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Largest, bool Distinct, int Limit) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Largest, 1, IntegerPartitions.Most, IntegerPartitions.Most, out var largest, out problem)
            || !parsed.TryGetBoundedNumber(Limit, 0, 10_000, 20, out var limit, out problem))
        {
            return false;
        }

        options = (largest, parsed.Has(Distinct), limit);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (int Largest, bool Distinct, int Limit) options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out operand) && operand <= IntegerPartitions.Most)
        {
            return true;
        }

        problem = $"'{text}' is not a whole number from 0 to {IntegerPartitions.Most}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Largest, bool Distinct, int Limit) options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var n in operands)
        {
            var count = IntegerPartitions.Count(n, options.Largest, options.Distinct);
            io.Out.WriteLine($"{n}: {count} {(options.Distinct ? "distinct " : string.Empty)}{(count.IsOne ? "partition" : "partitions")}");
            var shown = 0;
            foreach (var partition in IntegerPartitions.List(n, options.Largest, options.Distinct).Take(options.Limit))
            {
                io.Out.WriteLine($"  {(n == 0 ? "(empty)" : string.Join(" + ", partition))}");
                shown++;
            }

            if (count > shown && options.Limit > 0)
            {
                io.Out.WriteLine($"  … and {count - shown} more");
            }
        }

        return ExitCode.Success;
    }
}
