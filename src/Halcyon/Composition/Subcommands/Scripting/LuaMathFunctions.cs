using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for numbers and combinatorics (bases, factors, digits, coins, tours, sorting and the like): the Lua counterparts of the <c>Generators/Mathematics</c> subcommands and their puzzle-flavoured neighbours.</summary>
internal static class LuaMathFunctions
{
    private enum StirlingKind
    {
        Second,
        First,
    }

    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("factor", args => Guard(() => Factor(args))),
        new("base", args => Guard(() => NumberBases.Format(NumberBases.Parse(Text(args, 0), args.Count > 2 && args[2] is not null ? Count(args, 2) : null), CountOr(args, 1, 10)))),
        new("digits", args => Guard(() => Digits(args))),
        new("digit_find", args => Guard(() => ConstantDigits.Find(ConstantDigits.Decimals(Text(args, 0), CountOr(args, 2, 1000)), Text(args, 1))?.ToString(CultureInfo.InvariantCulture))),
        new("gcd", args => Guard(() => Euclid.Bezout(Count(args, 0), Count(args, 1)) is var found ? FormatBezout(Count(args, 0), Count(args, 1), found) : null)),
        new("lcm", args => Guard(() => (double)Euclid.Lcm(Count(args, 0), Count(args, 1)))),
        new("josephus", args => Guard(() => string.Join(' ', Josephus.Order(Count(args, 0), CountOr(args, 1, 3))))),
        new("cfrac", args => Guard(() => string.Join(' ', ContinuedFraction.Expand(Fraction.Parse(Text(args, 0)))))),
        new("egyptian", args => Guard(() => Egyptian(Text(args, 0)))),
        new("aliquot", args => Guard(() => string.Join(' ', AliquotSequence.Trace(Count(args, 0), CountOr(args, 1, 50)).Terms))),
        new("pell", args => Guard(() => string.Join('\n', PellEquation.Solutions(Count(args, 0), CountOr(args, 1, 1)).Select(s => $"{s.X} {s.Y}")))),
        new("partitions", args => Guard(() => Partitions(args))),
        new("partition_count", args => Guard(() => IntegerPartitions.Count(Count(args, 0), CountOr(args, 1, IntegerPartitions.Most), Flag(args, 2)).ToString())),
        new("gray", args => Guard(() => (Flag(args, 1) ? GrayCode.Decode(ParseBig(args, 0)) : GrayCode.Encode(ParseBig(args, 0))).ToString())),
        new("zeckendorf", args => Guard(() => string.Join(' ', Zeckendorf.Terms(ParseBig(args, 0))))),
        new("stirling", args => Guard(() => string.Join(' ', Choice(args, 1, StirlingKind.Second) == StirlingKind.First ? StirlingNumbers.FirstKind(Count(args, 0)) : StirlingNumbers.SecondKind(Count(args, 0))))),
        new("bell", args => Guard(() => StirlingNumbers.Bell(Count(args, 0)).ToString())),
        new("dyck", args => Guard(() => Dyck(args))),
        new("dyck_at", args => Guard(() => DyckPaths.At(Count(args, 0), ParseBig(args, 1)))),
        new("checkdigit", args => Guard(() => CheckDigits.Compute(Choice(args, 1, CheckScheme.Luhn), Text(args, 0)).ToString())),
        new("check_valid", args => Guard(() => CheckDigits.IsValid(Choice(args, 1, CheckScheme.Luhn), Text(args, 0)))),
        new("permute", args => Guard(() => Permute(args))),
        new("coins", args => Guard(() => Coins(args))),
        new("coin_ways", args => Guard(() => CoinChange.Ways(Count(args, 0), CoinValues(args, 1)).ToString())),
        new("sequence", args => string.Join('\n', NumberSequence.Terms(Choice(args, 0, SequenceKind.Fibonacci), CountOr(args, 1, 10), args.Count > 2 && args[2] is not null ? Count(args, 2) : 0))),
        new("magic", args => string.Join('\n', MagicSquare.Render(MagicSquare.Build(CountOr(args, 0, 3))))),
        new("knapsack", args => string.Join('\n', Knapsack.Pack(
            [.. ParsedWords(args, 0, Knapsack.Parse)], Count(args, 1)).Select(item => item.Name))),
        new("is_prime", args => Guard(() => PrimeTest.IsPrime(ParseBig(args, 0)))),
        new("next_prime", args => Guard(() => PrimeTest.Next(ParseBig(args, 0)).ToString())),
        new("prev_prime", args => Guard(() => PrimeTest.Previous(ParseBig(args, 0))?.ToString())),
        new("rsa", args => Guard(() => Rsa(args))),
        new("modpow", args => Guard(() => ModPow(args))),
        new("crt", args => Guard(() => Crt(args))),
        new("hull", args => Guard(() => Hull(args))),
        new("tsp", args => Tsp(args)),
        new("sorting", args => Sorting(args)),
        new("subset", args => Subset(args)),
    ];

    private static string FormatBezout(int a, int b, (System.Numerics.BigInteger Gcd, System.Numerics.BigInteger X, System.Numerics.BigInteger Y) found) =>
        $"{found.Gcd} ({a}*{found.X} + {b}*{found.Y})";

    private static string Partitions(IReadOnlyList<object?> args)
    {
        var limit = CountOr(args, 3, 100);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1, "limit");
        return string.Join('\n', IntegerPartitions.List(Count(args, 0), CountOr(args, 1, IntegerPartitions.Most), Flag(args, 2))
            .Take(limit).Select(parts => string.Join(' ', parts)));
    }

    private static string Dyck(IReadOnlyList<object?> args)
    {
        var limit = CountOr(args, 1, 100);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1, "limit");
        return string.Join('\n', DyckPaths.List(Count(args, 0)).Take(limit));
    }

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

    private static object? Permute(IReadOnlyList<object?> args)
    {
        var words = Words(args, 0);
        var size = CountOr(args, 1, words.Length);
        var limit = CountOr(args, 3, 100);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1, "limit");
        var lines = Flag(args, 2) ? Arrangements.Combinations(words, size) : Arrangements.Permutations(words, size);
        return string.Join('\n', lines.Take(limit).Select(line => string.Join(' ', line)));
    }

    private static IReadOnlyList<int> CoinValues(IReadOnlyList<object?> args, int index) =>
        CoinChange.Normalise(TextOr(args, index, "1,5,10,25").Split(',', StringSplitOptions.TrimEntries)
            .Select(part => int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : throw new ArgumentException($"'{part}' is not a coin value.")));

    private static object? Coins(IReadOnlyList<object?> args) =>
        CoinChange.Fewest(Count(args, 0), CoinValues(args, 1)) is { } coins ? string.Join(' ', coins) : null;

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

    private static string Subset(IReadOnlyList<object?> args)
    {
        var numbers = WholeWords(args, 0, "a positive whole number");
        var limit = CountOr(args, 2, 20);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1, "limit");
        return string.Join('\n', SubsetSum.Find(numbers, Count(args, 1)).Take(limit).Select(found => string.Join(" + ", found)));
    }

    private static string Tsp(IReadOnlyList<object?> args)
    {
        var points = ParsedWords(args, 0, TravellingSalesman.Parse);
        var tour = TravellingSalesman.Solve(points, !Flag(args, 1));
        return $"{string.Join(" -> ", tour.Order.Select(point => point.Name))}\n{tour.Length.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}";
    }

    private static string Sorting(IReadOnlyList<object?> args)
    {
        var numbers = WholeWords(args, 0, "a whole number", signed: true);
        var algorithm = TextOr(args, 1, "bubble").ToLowerInvariant() switch
        {
            "bubble" => SortTrace.Algorithm.Bubble,
            "insertion" => SortTrace.Algorithm.Insertion,
            "selection" => SortTrace.Algorithm.Selection,
            var other => throw new ArgumentException($"unknown algorithm '{other}'. Choose one of: bubble, insertion, selection."),
        };
        var result = SortTrace.Sort(algorithm, numbers);
        return string.Join('\n', result.Passes.Select(pass => string.Join(' ', pass.State)).Append($"{result.Comparisons} comparisons, {result.Swaps} swaps"));
    }

    private static object? Hull(IReadOnlyList<object?> args)
    {
        var points = ParsedWords(args, 0, ConvexHull.Parse);
        var corners = ConvexHull.Hull(points);
        var area = ConvexHull.Area(corners).ToString("0.##", CultureInfo.InvariantCulture);
        return $"{string.Join(' ', corners.Select(point => $"{point.X}:{point.Y}"))}\n{area}";
    }

    private static object? Crt(IReadOnlyList<object?> args)
    {
        var congruences = ParsedWords(args, 0, ChineseRemainder.Parse);
        return ChineseRemainder.Solve(congruences) is { } solution ? $"{solution.Remainder} {solution.Modulus}" : null;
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

    private static System.Numerics.BigInteger ParseBig(IReadOnlyList<object?> args, int index) =>
        System.Numerics.BigInteger.TryParse(args.Count > index && args[index] is double number ? number.ToString("0", CultureInfo.InvariantCulture) : Text(args, index), NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ArgumentException($"argument {index + 1} must be a non-negative whole number (as a number or a string of digits).");
}
