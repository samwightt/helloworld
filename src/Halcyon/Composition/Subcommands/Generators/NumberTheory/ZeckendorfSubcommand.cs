using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon zeckendorf</c>: writes numbers as sums of non-consecutive Fibonacci numbers.</summary>
internal sealed class ZeckendorfSubcommand : OperandsSubcommand<bool, BigInteger>
{
    private const string Code = "--code";

    /// <inheritdoc />
    public override string Name => "zeckendorf";

    /// <inheritdoc />
    public override string Summary => "Write numbers as sums of non-consecutive Fibonacci numbers (Zeckendorf representation).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon zeckendorf <number>... [{Code}]   (numbers of up to {Zeckendorf.MostDigits} digits; {Code} shows only the 0/1 digits)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one positive whole number, for example 100.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Code];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Code);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out BigInteger operand, out string? problem)
    {
        problem = null;
        if (text.Length <= Zeckendorf.MostDigits && BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand >= 1)
        {
            return true;
        }

        operand = default;
        problem = $"'{text}' is not a positive whole number of at most {Zeckendorf.MostDigits} digits.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        foreach (var number in operands)
        {
            io.Out.WriteLine(options
                ? $"{number}: {Zeckendorf.Digits(number)}"
                : $"{number} = {string.Join(" + ", Zeckendorf.Terms(number))}");
        }

        return ExitCode.Success;
    }
}
