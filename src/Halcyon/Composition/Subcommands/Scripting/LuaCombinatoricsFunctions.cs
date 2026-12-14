using System.Globalization;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for counting, arranging and optimising (permutations, partitions, Stirling and Catalan structures, coins, tours, sorting): the Lua counterparts of the <c>Generators/Combinatorics</c> subcommands.</summary>
internal static class LuaCombinatoricsFunctions
{
    private enum StirlingKind
    {
        Second,
        First,
    }

    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("sat", args => Guard(() => Sat(args))),
        new("josephus", args => Guard(() => string.Join(' ', Josephus.Order(Count(args, 0), CountOr(args, 1, 3))))),
        new("partitions", args => Guard(() => Partitions(args))),
        new("partition_count", args => Guard(() => IntegerPartitions.Count(Count(args, 0), CountOr(args, 1, IntegerPartitions.Most), Flag(args, 2)).ToString())),
        new("stirling", args => Guard(() => string.Join(' ', Choice(args, 1, StirlingKind.Second) == StirlingKind.First ? StirlingNumbers.FirstKind(Count(args, 0)) : StirlingNumbers.SecondKind(Count(args, 0))))),
        new("bell", args => Guard(() => StirlingNumbers.Bell(Count(args, 0)).ToString())),
        new("dyck", args => Guard(() => Dyck(args))),
        new("dyck_at", args => Guard(() => DyckPaths.At(Count(args, 0), ParseBig(args, 1)))),
        new("permute", args => Guard(() => Permute(args))),
        new("coins", args => Guard(() => Coins(args))),
        new("coin_ways", args => Guard(() => CoinChange.Ways(Count(args, 0), CoinValues(args, 1)).ToString())),
        new("assign", args => Guard(() => string.Join(' ', AssignmentProblem.Solve(AssignmentProblem.Parse(Text(args, 0)), Flag(args, 1)).Pairs.Select(c => c is { } column ? (column + 1).ToString(CultureInfo.InvariantCulture) : "0")))),
        new("assign_total", args => Guard(() => AssignmentProblem.Solve(AssignmentProblem.Parse(Text(args, 0)), Flag(args, 1)).Total)),
        new("knapsack", args => string.Join('\n', Knapsack.Pack(
            [.. ParsedWords(args, 0, Knapsack.Parse)], Count(args, 1)).Select(item => item.Name))),
        new("hull", args => Guard(() => Hull(args))),
        new("tsp", args => Tsp(args)),
        new("sorting", args => Sorting(args)),
        new("subset", args => Subset(args)),
    ];

    private static object? Sat(IReadOnlyList<object?> args)
    {
        var formula = CnfFormula.Parse(Text(args, 0));
        switch (TextOr(args, 1, "solve").ToLowerInvariant())
        {
            case "solve":
                return formula.Solve() is { } model ? formula.Format(model) : null;
            case "all":
                return string.Join('\n', formula.Enumerate(CountOr(args, 2, 20)).Select(formula.Format));
            case "count":
                return formula.CountModels().ToString();
            case var other:
                throw new ArgumentException($"unknown mode '{other}'. Choose one of: solve, all, count.");
        }
    }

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
}
