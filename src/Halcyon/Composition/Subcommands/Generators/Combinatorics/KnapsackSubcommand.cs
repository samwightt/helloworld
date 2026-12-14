using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon knapsack</c>: picks the most valuable items that fit in a weight limit.</summary>
internal sealed class KnapsackSubcommand : OperandsSubcommand<int, Knapsack.Item>
{
    private const string Capacity = "--capacity";

    /// <inheritdoc />
    public override string Name => "knapsack";

    /// <inheritdoc />
    public override string Summary => "Pick the most valuable items that fit in a weight limit.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon knapsack <name:weight:value>... {Capacity} <weight>   (e.g. tent:7:30 stove:3:12)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one item, written name:weight:value.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Capacity];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem)
    {
        options = 0;
        if (!parsed.TryGet(Capacity, out _))
        {
            problem = $"{Capacity} is required.";
            return false;
        }

        if (parsed.Positionals.Count > Knapsack.MostItems)
        {
            problem = $"Give at most {Knapsack.MostItems} items.";
            return false;
        }

        return parsed.TryGetBoundedNumber(Capacity, 0, Knapsack.MostCapacity, 0, out options, out problem);
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, int options, out Knapsack.Item operand, out string? problem)
    {
        problem = null;
        try
        {
            operand = Knapsack.Parse(text);
            return true;
        }
        catch (FormatException failure)
        {
            operand = default;
            problem = failure.Message;
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute(int options, IReadOnlyList<Knapsack.Item> operands, SubcommandIo io)
    {
        var chosen = Knapsack.Pack(operands, options);
        foreach (var item in chosen)
        {
            io.Out.WriteLine($"{item.Name} (weight {item.Weight}, value {item.Value})");
        }

        io.Out.WriteLine(chosen.Count == 0
            ? $"nothing fits in {options}"
            : $"total weight {chosen.Sum(item => item.Weight)} of {options}, total value {chosen.Sum(item => (long)item.Value)}");
        return ExitCode.Success;
    }
}
