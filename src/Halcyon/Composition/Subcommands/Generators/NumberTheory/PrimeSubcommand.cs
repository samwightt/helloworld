using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon prime</c>: tests big numbers for primality and finds the neighbouring primes.</summary>
internal sealed class PrimeSubcommand : OperandsSubcommand<PrimeSubcommand.PrimeOptions, BigInteger>
{
    private const string Neighbours = "--neighbours";

    /// <summary>The validated options of <c>halcyon prime</c>.</summary>
    /// <param name="Neighbours">Whether to also print the previous and next prime.</param>
    internal sealed record PrimeOptions(bool Neighbours);

    /// <inheritdoc />
    public override string Name => "prime";

    /// <inheritdoc />
    public override string Summary => "Test big numbers for primality (a proof below 3.3e24) and find neighbouring primes.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon prime <number>... [{Neighbours}]   (whole numbers up to {PrimeTest.Most})";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number to test.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Neighbours];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out PrimeOptions options, out string? problem)
    {
        options = new PrimeOptions(parsed.Has(Neighbours));
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, PrimeOptions options, out BigInteger operand, out string? problem)
    {
        problem = null;
        if (BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand <= PrimeTest.Most)
        {
            return true;
        }

        problem = $"'{text}' is not a whole number up to {PrimeTest.Most}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(PrimeOptions options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        foreach (var number in operands)
        {
            io.Out.WriteLine($"{number}: {Verdict(number)}");
            if (options.Neighbours)
            {
                io.Out.WriteLine($"  previous prime {(PrimeTest.Previous(number) is { } before ? before.ToString() : "none")}");
                io.Out.WriteLine($"  next prime {(number < PrimeTest.Most ? Next(number) : "beyond the supported range")}");
            }
        }

        return ExitCode.Success;
    }

    private static string Verdict(BigInteger number)
    {
        if (PrimeTest.IsPrime(number))
        {
            return "prime";
        }

        if (number < 2)
        {
            return "neither prime nor composite";
        }

        return PrimeTest.SmallFactor(number) is { } factor ? $"composite (divisible by {factor})" : "composite";
    }

    private static string Next(BigInteger number)
    {
        try
        {
            return PrimeTest.Next(number).ToString();
        }
        catch (ArgumentOutOfRangeException)
        {
            return "beyond the supported range";
        }
    }
}
