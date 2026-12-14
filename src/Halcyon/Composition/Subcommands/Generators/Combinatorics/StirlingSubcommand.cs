using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon stirling</c>: rows of Stirling numbers of the first and second kind, and Bell numbers.</summary>
internal sealed class StirlingSubcommand : OperandsSubcommand<StirlingSubcommand.Kind, int>
{
    /// <summary>The number family to print.</summary>
    internal enum Kind
    {
        /// <summary>Partitions of a set into k groups.</summary>
        Second,

        /// <summary>Permutations with k cycles.</summary>
        First,

        /// <summary>The Bell number: partitions into any number of groups.</summary>
        Bell,
    }

    private static readonly NamedChoices<Kind> Kinds = new(
        "kind",
        ("second", Kind.Second),
        ("first", Kind.First),
        ("bell", Kind.Bell));

    private const string KindOption = "--kind";

    /// <inheritdoc />
    public override string Name => "stirling";

    /// <inheritdoc />
    public override string Summary => "Stirling numbers of both kinds and Bell numbers: set partitions and permutation cycles.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon stirling <n>... [{KindOption} second|first|bell]   (n up to {StirlingNumbers.MostRow}; default second)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one whole number n, for example 5.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [KindOption];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out Kind options, out string? problem) =>
        Kinds.TryResolve(parsed, KindOption, Kind.Second, out options, out problem);

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, Kind options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand <= StirlingNumbers.MostRow)
        {
            return true;
        }

        problem = $"'{text}' is not a whole number from 0 to {StirlingNumbers.MostRow}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(Kind options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var n in operands)
        {
            switch (options)
            {
                case Kind.Bell:
                    io.Out.WriteLine($"B({n}) = {StirlingNumbers.Bell(n)}");
                    break;
                case Kind.First:
                    io.Out.WriteLine($"c({n}, k) for k = 0..{n}: {string.Join(' ', StirlingNumbers.FirstKind(n))}");
                    break;
                default:
                    io.Out.WriteLine($"S({n}, k) for k = 0..{n}: {string.Join(' ', StirlingNumbers.SecondKind(n))}");
                    break;
            }
        }

        return ExitCode.Success;
    }
}
