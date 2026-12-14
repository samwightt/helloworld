using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon crt</c>: solves a system of congruences with the Chinese remainder theorem.</summary>
internal sealed class CrtSubcommand : OperandsSubcommand<bool, ChineseRemainder.Congruence>
{
    /// <inheritdoc />
    public override string Name => "crt";

    /// <inheritdoc />
    public override string Summary => "Solve x ≡ r (mod m) for several congruences at once (Chinese remainder theorem).";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon crt <remainder:modulus>...   (e.g. 2:3 3:5 2:7 for x ≡ 2 mod 3, 3 mod 5, 2 mod 7)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one congruence, written remainder:modulus.";

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = false;
        problem = parsed.Positionals.Count > ChineseRemainder.MostCongruences ? $"Give at most {ChineseRemainder.MostCongruences} congruences." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out ChineseRemainder.Congruence operand, out string? problem)
    {
        problem = null;
        try
        {
            operand = ChineseRemainder.Parse(text);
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
    protected override ExitCode Execute(bool options, IReadOnlyList<ChineseRemainder.Congruence> operands, SubcommandIo io)
    {
        foreach (var congruence in operands)
        {
            io.Out.WriteLine($"x ≡ {congruence.Remainder} (mod {congruence.Modulus})");
        }

        if (ChineseRemainder.Solve(operands) is not { } solution)
        {
            io.Out.WriteLine("no solution: the congruences contradict each other");
            return ExitCode.Success;
        }

        io.Out.WriteLine($"x ≡ {solution.Remainder} (mod {solution.Modulus})");
        io.Out.WriteLine($"smallest solution {solution.Remainder}, then every {solution.Modulus} more");
        return ExitCode.Success;
    }
}
