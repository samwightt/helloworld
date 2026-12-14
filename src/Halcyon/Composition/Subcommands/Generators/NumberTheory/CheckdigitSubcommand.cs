using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon checkdigit</c>: appends or verifies check digits (Luhn, ISBN, Verhoeff, Damm).</summary>
internal sealed class CheckdigitSubcommand : OperandsSubcommand<(CheckScheme Scheme, bool Validate), string>
{
    private static readonly NamedChoices<CheckScheme> Schemes = new(
        "scheme",
        ("luhn", CheckScheme.Luhn),
        ("isbn13", CheckScheme.Isbn13),
        ("isbn10", CheckScheme.Isbn10),
        ("verhoeff", CheckScheme.Verhoeff),
        ("damm", CheckScheme.Damm));

    private const string Scheme = "--scheme";
    private const string Validate = "--validate";

    /// <inheritdoc />
    public override string Name => "checkdigit";

    /// <inheritdoc />
    public override string Summary => "Add or verify check digits: Luhn, ISBN-13, ISBN-10, Verhoeff and Damm.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon checkdigit <digits>... [{Scheme} {Schemes.Usage}] [{Validate}]   (default luhn; {Validate} exits 1 if any number is wrong)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number, for example 7992739871.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Scheme];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Validate];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (CheckScheme Scheme, bool Validate) options, out string? problem)
    {
        options = default;
        if (!Schemes.TryResolve(parsed, Scheme, CheckScheme.Luhn, out var scheme, out problem))
        {
            return false;
        }

        options = (scheme, parsed.Has(Validate));
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (CheckScheme Scheme, bool Validate) options, out string operand, out string? problem)
    {
        operand = text.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal);
        problem = null;
        try
        {
            if (options.Validate)
            {
                CheckDigits.IsValid(options.Scheme, operand);
            }
            else
            {
                CheckDigits.Compute(options.Scheme, operand);
            }
        }
        catch (ArgumentException exception)
        {
            problem = $"'{text}': {exception.Message.Split('(')[0].Trim()}";
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((CheckScheme Scheme, bool Validate) options, IReadOnlyList<string> operands, SubcommandIo io)
    {
        var allValid = true;
        foreach (var number in operands)
        {
            if (options.Validate)
            {
                var valid = CheckDigits.IsValid(options.Scheme, number);
                allValid &= valid;
                io.Out.WriteLine($"{number}: {(valid ? "valid" : $"invalid (the check digit should be {CheckDigits.Compute(options.Scheme, number[..^1])})")}");
            }
            else
            {
                io.Out.WriteLine($"{number} → {number}{CheckDigits.Compute(options.Scheme, number)}");
            }
        }

        return allValid ? ExitCode.Success : ExitCode.Of(1);
    }
}
