using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Dice;
using Halcyon.Domain.Elections;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Domain.Graphs;
using Halcyon.Domain.Text.Alignment;
using Halcyon.Domain.Text.Concordance;
using Halcyon.Domain.Text.Huffman;
using Halcyon.Domain.Text.Readability;
using Halcyon.Domain.Text.Similarity;
using Halcyon.Domain.Text.Symmetry;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that analyse structured text (graphs, ballots, matrices, codes): the Lua counterparts of <c>graph</c>, <c>elect</c>, <c>matrix</c> and <c>huffman</c>.</summary>
internal static class LuaStructureFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("graph", args => Guard(() => Graph(args))),
        new("elect", args => Guard(() => Elect(args))),
        new("matrix", args => Guard(() => Matrix(args))),
        new("huffman", args => Guard(() => Huffman(args))),
        new("kwic", args => Guard(() => string.Join('\n', KeywordInContext.Find(Text(args, 0), Text(args, 1), CountOr(args, 2, 30), Flag(args, 3))))),
        new("lcs", args => Guard(() => LongestCommonSubsequence.Find(Text(args, 0), Text(args, 1), Flag(args, 2)).Text)),
        new("align", args => Guard(() => Align(args))),
        new("factor", args => Guard(() => Factor(args))),
        new("palindrome", args => Guard(() => string.Join('\n', PalindromeFinder.Find(Text(args, 0), CountOr(args, 1, 5), CountOr(args, 2, 5)).Select(found => $"{found.Letters} {found.Text.ReplaceLineEndings(" ")}")))),
        new("odds", args => Guard(() => string.Join('\n', DiceExpression.Parse(Text(args, 0)).Distribution().Render(CountOr(args, 1, 40), Flag(args, 2))))),
        new("base", args => Guard(() => NumberBases.Format(NumberBases.Parse(Text(args, 0), args.Count > 2 && args[2] is not null ? Count(args, 2) : null), CountOr(args, 1, 10)))),
        new("digits", args => Guard(() => Digits(args))),
        new("digit_find", args => Guard(() => ConstantDigits.Find(ConstantDigits.Decimals(Text(args, 0), CountOr(args, 2, 1000)), Text(args, 1))?.ToString(CultureInfo.InvariantCulture))),
        new("gcd", args => Guard(() => Euclid.Bezout(Count(args, 0), Count(args, 1)) is var found ? FormatBezout(Count(args, 0), Count(args, 1), found) : null)),
        new("lcm", args => Guard(() => (double)Euclid.Lcm(Count(args, 0), Count(args, 1)))),
        new("permute", args => Guard(() => Permute(args))),
        new("coins", args => Guard(() => Coins(args))),
        new("coin_ways", args => Guard(() => CoinChange.Ways(Count(args, 0), CoinValues(args, 1)).ToString())),
        new("readability", args => Guard(() => string.Join('\n', ReadabilityReport.Measure(Text(args, 0)).Describe()))),
        new("life_fate", args => Guard(() => LifeFateFinder.Find(Life.Parse(Text(args, 0)), CountOr(args, 1, 500)).Describe())),
    ];

    private static string FormatBezout(int a, int b, (System.Numerics.BigInteger Gcd, System.Numerics.BigInteger X, System.Numerics.BigInteger Y) found) =>
        $"{found.Gcd} ({a}*{found.X} + {b}*{found.Y})";

    private static object? Permute(IReadOnlyList<object?> args)
    {
        var words = Text(args, 0).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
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

    private static object? Graph(IReadOnlyList<object?> args)
    {
        var graph = TextGraph.Parse(Text(args, 0));
        switch (TextOr(args, 1, "sort").ToLowerInvariant())
        {
            case "sort":
                return string.Join('\n', graph.TopologicalOrder());
            case "components":
                return string.Join('\n', graph.Components().Select(group => string.Join(' ', group)));
            case "path":
                var found = graph.ShortestPath(Text(args, 2), Text(args, 3), Flag(args, 4))
                    ?? throw new ArgumentException($"there is no route from '{Text(args, 2)}' to '{Text(args, 3)}'.");
                return string.Create(CultureInfo.InvariantCulture, $"{string.Join(" -> ", found.Route)} (cost {found.Cost:0.##})");
            case var other:
                throw new ArgumentException($"unknown mode '{other}'. Choose one of: sort, path, components.");
        }
    }

    private static object? Elect(IReadOnlyList<object?> args)
    {
        var box = BallotBox.Parse(Text(args, 0));
        var result = TextOr(args, 1, "irv").ToLowerInvariant() switch
        {
            "irv" => box.InstantRunoff(),
            "plurality" => box.Plurality(),
            "borda" => box.Borda(),
            "condorcet" => box.Condorcet(),
            var other => throw new ArgumentException($"unknown method '{other}'. Choose one of: irv, plurality, borda, condorcet."),
        };
        return string.Join('\n', result.Report);
    }

    private static object? Matrix(IReadOnlyList<object?> args)
    {
        var matrix = Halcyon.Domain.Calculation.Matrix.Parse(Text(args, 0));
        var power = args.Count > 2 && args[2] is not null ? Count(args, 2) : 2;
        return TextOr(args, 1, "show").ToLowerInvariant() switch
        {
            "show" => string.Join('\n', matrix.Render()),
            "det" => matrix.Determinant().ToString(),
            "rank" => matrix.ReducedRowEchelon().Rank.ToString(CultureInfo.InvariantCulture),
            "rref" => string.Join('\n', matrix.ReducedRowEchelon().Reduced.Render()),
            "inverse" => string.Join('\n', matrix.Inverse().Render()),
            "transpose" => string.Join('\n', matrix.Transpose().Render()),
            "power" => string.Join('\n', matrix.Power(power).Render()),
            var other => throw new ArgumentException($"unknown operation '{other}'. Choose one of: show, det, inverse, transpose, rank, rref, power."),
        };
    }

    private static object? Huffman(IReadOnlyList<object?> args) =>
        string.Join('\n', HuffmanCode.For(Text(args, 0)).Table.Select(entry => $"{entry.Symbol} {entry.Count} {entry.Bits}"));

    private static object? Align(IReadOnlyList<object?> args)
    {
        var result = SequenceAligner.Align(Text(args, 0), Text(args, 1), CountOr(args, 2, 1), CountOr(args, 3, -1), CountOr(args, 4, -1), Flag(args, 5));
        return $"{result.Top}\n{result.Marks.TrimEnd()}\n{result.Bottom}\nscore {result.Score}";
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

    private static object? Guard(Func<object?> action)
    {
        try
        {
            return action();
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException or DivideByZeroException)
        {
            throw new ArgumentException(failure.Message);
        }
    }
}
