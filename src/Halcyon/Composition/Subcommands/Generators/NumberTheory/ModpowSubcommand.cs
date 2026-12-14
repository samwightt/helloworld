using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon modpow</c>: computes a power modulo a number, optionally showing the square-and-multiply working.</summary>
internal sealed class ModpowSubcommand : OperandsSubcommand<bool, BigInteger>
{
    private const string Steps = "--steps";

    /// <inheritdoc />
    public override string Name => "modpow";

    /// <inheritdoc />
    public override string Summary => "Compute base^exponent mod modulus for huge numbers, optionally showing the working.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon modpow <base> <exponent> <modulus> [{Steps}]   (whole numbers of any size; the modulus is at least 1)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give a base, an exponent and a modulus.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Steps);
        problem = parsed.Positionals.Count == 3 ? null : MissingOperands;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out BigInteger operand, out string? problem)
    {
        problem = null;
        if (BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand))
        {
            return true;
        }

        problem = $"'{text}' is not a whole number.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        var (value, exponent, modulus) = (operands[0], operands[1], operands[2]);
        if (modulus < 1)
        {
            return SubcommandCatalog.Refuse(this, io, "The modulus must be at least 1.");
        }

        if (exponent.GetBitLength() > ModularPower.MostExponentBits)
        {
            return SubcommandCatalog.Refuse(this, io, $"The exponent may have at most {ModularPower.MostExponentBits} bits.");
        }

        var (result, steps) = ModularPower.Compute(value, exponent, modulus);
        if (options)
        {
            io.Out.WriteLine($"exponent in binary: {(exponent.IsZero ? "0" : string.Concat(steps.Select(step => step.Bit)))}");
            foreach (var step in steps)
            {
                io.Out.WriteLine($"bit {step.Bit}: square -> {step.Squared}{(step.Bit == 1 ? $", multiply by {value % modulus} -> {step.Result}" : string.Empty)}");
            }
        }

        io.Out.WriteLine($"{value}^{exponent} mod {modulus} = {result}");
        return ExitCode.Success;
    }
}
