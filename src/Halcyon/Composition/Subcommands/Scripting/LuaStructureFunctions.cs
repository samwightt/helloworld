using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Dice;
using Halcyon.Domain.Elections;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Domain.Graphs;
using Halcyon.Domain.Ranking;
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
        new("critical", args => Guard(() => string.Join(" -> ", CriticalPath.Plan(CriticalPath.Parse(Text(args, 0))).Tasks.Where(t => t.Critical).Select(t => t.Name)))),
        new("critical_length", args => Guard(() => CriticalPath.Plan(CriticalPath.Parse(Text(args, 0))).Length)),
        new("critical_slack", args => Guard(() => CriticalPath.Plan(CriticalPath.Parse(Text(args, 0))).Tasks.FirstOrDefault(t => t.Name == Text(args, 1))?.Slack ?? throw new ArgumentException($"There is no task called {Text(args, 1)}."))),
        new("chain", args => Guard(() => ChainShares(args))),
        new("chain_walk", args => Guard(() => string.Join(" ", TransitionModel.From(TextGraph.Parse(Text(args, 0))).Walk(Text(args, 1), CountOr(args, 2, 10), new Random(Seed(args, 3)))))),
        new("elect", args => Guard(() => Elect(args))),
        new("rate", args => Guard(() => string.Join('\n', PairwiseRatings.Rate(PairwiseRatings.Parse(Text(args, 0)), Choice(args, 1, RatingMethod.Elo), RealOr(args, 2, 32)).Select(r => string.Create(CultureInfo.InvariantCulture, $"{r.Name} {r.Score:0.##}"))))),
        new("rate_odds", args => Guard(() => PairwiseRatings.ExpectedScore(Real(args, 0), Real(args, 1)))),
        new("matrix", args => Guard(() => Matrix(args))),
        new("huffman", args => Guard(() => Huffman(args))),
        new("kwic", args => Guard(() => string.Join('\n', KeywordInContext.Find(Text(args, 0), Text(args, 1), CountOr(args, 2, 30), Flag(args, 3))))),
        new("lcs", args => Guard(() => LongestCommonSubsequence.Find(Text(args, 0), Text(args, 1), Flag(args, 2)).Text)),
        new("align", args => Guard(() => Align(args))),
        new("palindrome", args => Guard(() => string.Join('\n', PalindromeFinder.Find(Text(args, 0), CountOr(args, 1, 5), CountOr(args, 2, 5)).Select(found => $"{found.Letters} {found.Text.ReplaceLineEndings(" ")}")))),
        new("odds", args => Guard(() => string.Join('\n', DiceExpression.Parse(Text(args, 0)).Distribution().Render(CountOr(args, 1, 40), Flag(args, 2))))),
        new("readability", args => Guard(() => string.Join('\n', ReadabilityReport.Measure(Text(args, 0)).Describe()))),
        new("life_fate", args => Guard(() => LifeFateFinder.Find(Life.Parse(Text(args, 0)), CountOr(args, 1, 500)).Describe())),
    ];

    private static object? Graph(IReadOnlyList<object?> args)
    {
        var graph = TextGraph.Parse(Text(args, 0));
        switch (TextOr(args, 1, "sort").ToLowerInvariant())
        {
            case "sort":
                return string.Join('\n', graph.TopologicalOrder());
            case "components":
                return string.Join('\n', graph.Components().Select(group => string.Join(' ', group)));
            case "color":
                var colors = graph.Coloring();
                return string.Join('\n', colors.Select((group, color) => $"{color + 1}: {string.Join(' ', group)}").Prepend($"{colors.Count} {(colors.Count == 1 ? "color" : "colors")}"));
            case "path":
                var found = graph.ShortestPath(Text(args, 2), Text(args, 3), Flag(args, 4))
                    ?? throw new ArgumentException($"there is no route from '{Text(args, 2)}' to '{Text(args, 3)}'.");
                return string.Create(CultureInfo.InvariantCulture, $"{string.Join(" -> ", found.Route)} (cost {found.Cost:0.##})");
            case "rank":
                return string.Join('\n', graph.RankReport(RealOr(args, 2, 0.85)));
            case "mst":
                return string.Join('\n', graph.SpanningReport());
            case "flow":
                return string.Join('\n', graph.FlowReport(Text(args, 2), Text(args, 3)));
            case var other:
                throw new ArgumentException($"unknown mode '{other}'. Choose one of: sort, path, components, color, rank, mst, flow.");
        }
    }

    private static object? ChainShares(IReadOnlyList<object?> args)
    {
        var chain = TransitionModel.From(TextGraph.Parse(Text(args, 0)));
        var shares = args.Count > 1 && args[1] is not null ? chain.After(Text(args, 1), CountOr(args, 2, 1)) : chain.Stationary();
        return string.Join('\n', chain.Nodes.Select((node, i) => string.Create(CultureInfo.InvariantCulture, $"{node} {shares[i]:0.####}")));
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
}
