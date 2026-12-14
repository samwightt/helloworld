using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary><c>halcyon factor</c>: splits whole numbers into prime factors, optionally listing their divisors and totient.</summary>
internal sealed class FactorSubcommand : ISubcommand
{
    private const string Divisors = "--divisors";
    private const string Totient = "--totient";
    private const string Ascii = "--ascii";

    /// <inheritdoc />
    public string Name => "factor";

    /// <inheritdoc />
    public string Summary => "Split numbers into prime factors; optionally list divisors and the totient.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon factor <number>... [{Divisors}] [{Totient}] [{Ascii}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [Divisors, Totient, Ascii], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give at least one number to factor.");
        }

        var numbers = new List<long>();
        foreach (var text in parsed.Positionals)
        {
            if (!long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number < Factorization.Least || number > Factorization.Most)
            {
                return SubcommandCatalog.Refuse(this, io, $"'{text}' is not a whole number from {Factorization.Least} to {Factorization.Most}.");
            }

            numbers.Add(number);
        }

        foreach (var number in numbers)
        {
            Print(number, parsed, io);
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
