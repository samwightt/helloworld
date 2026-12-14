using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;
using Halcyon.Domain.Calculation.NumberTheory;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for integers, primes, modular arithmetic and number representations: the Lua counterparts of the <c>Generators/NumberTheory</c> subcommands.</summary>
internal static class LuaNumberTheoryFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("factor", args => Guard(() => Factor(args))),
        new("base", args => Guard(() => NumberBases.Format(NumberBases.Parse(Text(args, 0), args.Count > 2 && args[2] is not null ? Count(args, 2) : null), CountOr(args, 1, 10)))),
        new("digits", args => Guard(() => Digits(args))),
        new("digit_find", args => Guard(() => ConstantDigits.Find(ConstantDigits.Decimals(Text(args, 0), CountOr(args, 2, 1000)), Text(args, 1))?.ToString(CultureInfo.InvariantCulture))),
        new("gcd", args => Guard(() => Euclid.Bezout(Count(args, 0), Count(args, 1)) is var found ? FormatBezout(Count(args, 0), Count(args, 1), found) : null)),
        new("lcm", args => Guard(() => (double)Euclid.Lcm(Count(args, 0), Count(args, 1)))),
        new("cfrac", args => Guard(() => string.Join(' ', ContinuedFraction.Expand(Fraction.Parse(Text(args, 0)))))),
        new("egyptian", args => Guard(() => Egyptian(Text(args, 0)))),
        new("aliquot", args => Guard(() => string.Join(' ', AliquotSequence.Trace(Count(args, 0), CountOr(args, 1, 50)).Terms))),
        new("pell", args => Guard(() => string.Join('\n', PellEquation.Solutions(Count(args, 0), CountOr(args, 1, 1)).Select(s => $"{s.X} {s.Y}")))),
        new("gray", args => Guard(() => (Flag(args, 1) ? GrayCode.Decode(ParseBig(args, 0)) : GrayCode.Encode(ParseBig(args, 0))).ToString())),
        new("zeckendorf", args => Guard(() => string.Join(' ', Zeckendorf.Terms(ParseBig(args, 0))))),
        new("prng", args => Guard(() => string.Join('\n', PseudoRandom.Draw(Choice(args, 0, GeneratorKind.SplitMix64), (ulong)CountOr(args, 1, 1), CountOr(args, 2, 10))))),
        new("checkdigit", args => Guard(() => CheckDigits.Compute(Choice(args, 1, CheckScheme.Luhn), Text(args, 0)).ToString())),
        new("check_valid", args => Guard(() => CheckDigits.IsValid(Choice(args, 1, CheckScheme.Luhn), Text(args, 0)))),
        new("is_prime", args => Guard(() => PrimeTest.IsPrime(ParseBig(args, 0)))),
        new("next_prime", args => Guard(() => PrimeTest.Next(ParseBig(args, 0)).ToString())),
        new("prev_prime", args => Guard(() => PrimeTest.Previous(ParseBig(args, 0))?.ToString())),
        new("rsa", args => Guard(() => Rsa(args))),
        new("modpow", args => Guard(() => ModPow(args))),
        new("crt", args => Guard(() => Crt(args))),
    ];

    private static string FormatBezout(int a, int b, (System.Numerics.BigInteger Gcd, System.Numerics.BigInteger X, System.Numerics.BigInteger Y) found) =>
        $"{found.Gcd} ({a}*{found.X} + {b}*{found.Y})";

    private static string Egyptian(string text)
    {
        var (whole, denominators, truncated) = EgyptianFraction.Decompose(Fraction.Parse(text));
        var parts = new List<string>();
        if (!whole.IsZero)
        {
            parts.Add(whole.ToString());
        }

        parts.AddRange(denominators.Select(denominator => $"1/{denominator}"));
        return string.Join(" + ", parts) + (truncated ? " + ..." : string.Empty);
    }

    private static object? Digits(IReadOnlyList<object?> args)
    {
        var name = Text(args, 0);
        return $"{ConstantDigits.IntegerPart(name)}.{ConstantDigits.Decimals(name, CountOr(args, 1, 50))}";
    }

    private static object? Factor(IReadOnlyList<object?> args)
    {
        if (args.Count == 0 || args[0] is not double number || number != Math.Floor(number))
        {
            throw new ArgumentException("argument 1 must be a whole number.");
        }

        var factors = Factorization.Factor((long)number);
        var product = factors is [{ Exponent: 1 }] ? "prime" : Factorization.Format(factors, ascii: true);
        return Flag(args, 1) ? $"{product}\ndivisors: {string.Join(' ', Factorization.Divisors(factors))}" : product;
    }

    private static object? ModPow(IReadOnlyList<object?> args)
    {
        System.Numerics.BigInteger Number(int index) =>
            System.Numerics.BigInteger.TryParse(args[index] is double number ? number.ToString("0", CultureInfo.InvariantCulture) : Text(args, index), NumberStyles.None, CultureInfo.InvariantCulture, out var value)
                ? value
                : throw new ArgumentException($"argument {index + 1} must be a non-negative whole number.");
        if (args.Count < 3)
        {
            throw new ArgumentException("modpow needs a base, an exponent and a modulus.");
        }

        return ModularPower.Compute(Number(0), Number(1), Number(2)).Result.ToString();
    }

    private static object? Rsa(IReadOnlyList<object?> args)
    {
        var keys = ToyRsa.CreateKeys(Count(args, 0), Count(args, 1), args.Count > 2 && args[2] is not null ? Count(args, 2) : null);
        var lines = new List<string> { $"{keys.PublicExponent} {keys.PrivateExponent} {keys.Modulus}" };
        if (args.Count > 3 && args[3] is not null)
        {
            lines.Add(ToyRsa.Encrypt(keys, Count(args, 3)).ToString());
        }

        return string.Join('\n', lines);
    }

    private static object? Crt(IReadOnlyList<object?> args)
    {
        var congruences = ParsedWords(args, 0, ChineseRemainder.Parse);
        return ChineseRemainder.Solve(congruences) is { } solution ? $"{solution.Remainder} {solution.Modulus}" : null;
    }
}
