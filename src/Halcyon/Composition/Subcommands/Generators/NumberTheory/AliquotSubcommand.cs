using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon aliquot</c>: follows aliquot sequences and names perfect, amicable and sociable numbers.</summary>
internal sealed class AliquotSubcommand : OperandsSubcommand<int, long>
{
    private const string Steps = "--steps";

    /// <inheritdoc />
    public override string Name => "aliquot";

    /// <inheritdoc />
    public override string Summary => "Follow aliquot sequences (sums of proper divisors): perfect, amicable and sociable numbers.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon aliquot <number>... [{Steps} <n>]   (numbers 1 to {AliquotSequence.Limit}; default 50 steps)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one whole number, for example 220.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem) =>
        parsed.TryGetBoundedNumber(Steps, 1, 1000, 50, out options, out problem);

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, int options, out long operand, out string? problem)
    {
        problem = null;
        if (long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand is >= 1 and <= AliquotSequence.Limit)
        {
            return true;
        }

        problem = $"'{text}' is not a whole number from 1 to {AliquotSequence.Limit}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(int options, IReadOnlyList<long> operands, SubcommandIo io)
    {
        foreach (var start in operands)
        {
            var (terms, ending, period) = AliquotSequence.Trace(start, options);
            io.Out.WriteLine($"{string.Join(" → ", terms)}{(period > 0 ? $" → {terms[^period]}" : string.Empty)}");
            io.Out.WriteLine($"  {Describe(start, ending, period, terms.Count - 1)}");
        }

        return ExitCode.Success;
    }

    private static string Describe(long start, AliquotEnding ending, int period, int steps) => ending switch
    {
        AliquotEnding.Terminates => $"reaches 0 after {steps} {(steps == 1 ? "step" : "steps")}",
        AliquotEnding.Perfect => $"{start} is perfect",
        AliquotEnding.Amicable => $"{start} is amicable (a cycle of 2)",
        AliquotEnding.Sociable => $"{start} is sociable (a cycle of {period})",
        AliquotEnding.JoinsCycle => $"falls into a cycle of {period} that does not include {start}",
        AliquotEnding.Escapes => $"escapes past {AliquotSequence.Limit} after {steps} steps",
        _ => $"no end found in {steps} steps",
    };
}
