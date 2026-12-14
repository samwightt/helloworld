using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon subset</c>: finds the selections of numbers that add up to a target, and counts them.</summary>
internal sealed class SubsetSubcommand : OperandsSubcommand<SubsetSubcommand.SubsetOptions, int>
{
    private const string Target = "--target";
    private const string Limit = "--limit";

    /// <summary>The validated options of <c>halcyon subset</c>.</summary>
    /// <param name="Target">The sum to reach.</param>
    /// <param name="Limit">The most selections to print.</param>
    internal sealed record SubsetOptions(int Target, int Limit);

    /// <inheritdoc />
    public override string Name => "subset";

    /// <inheritdoc />
    public override string Summary => "Find which numbers add up to a target, and count the ways.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon subset <number>... {Target} <sum> [{Limit} <n>]   (positive whole numbers; default limit 20)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give the numbers to choose from.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Target, Limit];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out SubsetOptions options, out string? problem)
    {
        options = new SubsetOptions(0, 0);
        if (!parsed.TryGet(Target, out _))
        {
            problem = $"{Target} is required.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Target, 1, SubsetSum.MostTarget, 1, out var target, out problem)
            || !parsed.TryGetBoundedNumber(Limit, 1, 1000, 20, out var limit, out problem))
        {
            return false;
        }

        if (parsed.Positionals.Count > SubsetSum.MostNumbers)
        {
            problem = $"Give at most {SubsetSum.MostNumbers} numbers.";
            return false;
        }

        options = new SubsetOptions(target, limit);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, SubsetOptions options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand >= 1)
        {
            return true;
        }

        problem = $"'{text}' is not a positive whole number.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(SubsetOptions options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var selection in SubsetSum.Find(operands, options.Target).Take(options.Limit))
        {
            io.Out.WriteLine($"{string.Join(" + ", selection)} = {options.Target}");
        }

        var total = SubsetSum.Count(operands, options.Target);
        io.Out.WriteLine(total.IsZero ? "no selection adds up to the target" : total > options.Limit ? $"({options.Limit} of {total} selections shown)" : $"({total} {(total.IsOne ? "selection" : "selections")})");
        return ExitCode.Success;
    }
}
