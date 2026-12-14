using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon gcd</c>: the greatest common divisor and least common multiple of numbers, with the Euclidean steps and Bézout's identity for two.</summary>
internal sealed class GcdSubcommand : OperandsSubcommand<bool, BigInteger>
{
    private const string Steps = "--steps";

    /// <inheritdoc />
    public override string Name => "gcd";

    /// <inheritdoc />
    public override string Summary => "Greatest common divisor and least common multiple, with the Euclidean steps.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon gcd <number> <number>... [{Steps}]   ({Steps} needs exactly two numbers)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least two positive whole numbers.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Steps);
        problem = parsed.Positionals.Count < 2 ? MissingOperands : options && parsed.Positionals.Count != 2 ? $"{Steps} needs exactly two numbers." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out BigInteger operand, out string? problem)
    {
        problem = null;
        if (BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand >= 1)
        {
            return true;
        }

        problem = $"'{text}' is not a positive whole number.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        var gcd = operands.Aggregate(Euclid.Gcd);
        var lcm = operands.Aggregate(Euclid.Lcm);
        if (options)
        {
            foreach (var step in Euclid.Steps(operands[0], operands[1]))
            {
                io.Out.WriteLine($"{step.Dividend} = {step.Quotient} × {step.Divisor} + {step.Remainder}");
            }
        }

        io.Out.WriteLine($"gcd {gcd}");
        io.Out.WriteLine($"lcm {lcm}");
        if (options)
        {
            var (_, x, y) = Euclid.Bezout(operands[0], operands[1]);
            io.Out.WriteLine($"{operands[0]} × {Signed(x)} + {operands[1]} × {Signed(y)} = {gcd}");
        }

        return ExitCode.Success;
    }

    private static string Signed(BigInteger value) => value.Sign < 0 ? $"({value})" : value.ToString();
}
