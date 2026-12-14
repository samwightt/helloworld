using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon pell</c>: solves Pell's equation x² − n·y² = 1.</summary>
internal sealed class PellSubcommand : OperandsSubcommand<int, int>
{
    private const string Count = "--count";

    /// <inheritdoc />
    public override string Name => "pell";

    /// <inheritdoc />
    public override string Summary => "Solve Pell's equation x² − n·y² = 1 exactly, for any non-square n.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon pell <n>... [{Count} <k>]   (n from 2 to {PellEquation.MostN}, not a perfect square; default 1 solution)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one non-square whole number n, for example 61.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Count];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem) =>
        parsed.TryGetBoundedNumber(Count, 1, 50, 1, out options, out problem);

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, int options, out int operand, out string? problem)
    {
        problem = null;
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) || operand is < 2 or > PellEquation.MostN)
        {
            problem = $"'{text}' is not a whole number from 2 to {PellEquation.MostN}.";
        }
        else if (Math.Sqrt(operand) % 1 == 0)
        {
            problem = $"{operand} is a perfect square, so only the trivial solution exists.";
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(int options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var n in operands)
        {
            foreach (var (x, y) in PellEquation.Solutions(n, options))
            {
                io.Out.WriteLine($"x² − {n}y² = 1: x = {x}, y = {y}");
            }
        }

        return ExitCode.Success;
    }
}
