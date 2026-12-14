using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon factor</c>: splits whole numbers into prime factors, optionally listing their divisors and totient.</summary>
internal sealed class FactorSubcommand : OperandsSubcommand<SubcommandArguments, long>
{
    private const string Divisors = "--divisors";
    private const string Totient = "--totient";
    private const string Ascii = "--ascii";

    /// <inheritdoc />
    public override string Name => "factor";

    /// <inheritdoc />
    public override string Summary => "Split numbers into prime factors; optionally list divisors and the totient.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon factor <number>... [{Divisors}] [{Totient}] [{Ascii}]";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number to factor.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Divisors, Totient, Ascii];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out SubcommandArguments options, out string? problem)
    {
        options = parsed;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, SubcommandArguments options, out long operand, out string? problem)
    {
        problem = null;
        if (!long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) || operand < Factorization.Least || operand > Factorization.Most)
        {
            problem = $"'{text}' is not a whole number from {Factorization.Least} to {Factorization.Most}.";
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(SubcommandArguments options, IReadOnlyList<long> operands, SubcommandIo io)
    {
        foreach (var number in operands)
        {
            Print(number, options, io);
        }

        return ExitCode.Success;
    }

    private static void Print(long number, SubcommandArguments parsed, SubcommandIo io)
    {
        var factors = Factorization.Factor(number);
        var isPrime = factors is [{ Exponent: 1 }];
        io.Out.WriteLine($"{number}: {(isPrime ? "prime" : Factorization.Format(factors, parsed.Has(Ascii)))}");
        if (parsed.Has(Divisors))
        {
            io.Out.WriteLine($"  divisors: {string.Join(' ', Factorization.Divisors(factors))}");
        }

        if (parsed.Has(Totient))
        {
            io.Out.WriteLine($"  totient: {Factorization.Totient(factors)}");
        }
    }
}
