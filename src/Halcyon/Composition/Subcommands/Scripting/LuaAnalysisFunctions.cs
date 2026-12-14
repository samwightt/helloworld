using Halcyon.Domain.Analysis;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Logic;
using Halcyon.Domain.Text.Anagrams;
using Halcyon.Domain.Text.Hashing;
using Halcyon.Domain.Text.Inspection;
using Halcyon.Domain.Text.Rewriting;
using Halcyon.Domain.Text.Similarity;
using Halcyon.Domain.Trees;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that search or measure a text a script already has: the Lua counterparts of <c>grep</c>, <c>hash</c>, <c>freq</c>, <c>inspect</c>, <c>anagram</c> and <c>calc</c>.</summary>
internal static class LuaAnalysisFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("grep", Grep),
        new("crc", args => Guard(() => CrcModel.Named(TextOr(args, 1, "crc32")) is var model ? model.Format(model.Compute(System.Text.Encoding.UTF8.GetBytes(Text(args, 0))), Flag(args, 2)) : null)),
        new("soundex", args => Guard(() => PhoneticCode.Encode(Text(args, 0), Choice(args, 1, PhoneticAlgorithm.Soundex)))),
        new("soundex_groups", args => Guard(() => string.Join('\n', PhoneticCode.Group(Words(args, 0), Choice(args, 1, PhoneticAlgorithm.Soundex)).Select(group => $"{group.Code}: {string.Join(' ', group.Words)}")))),
        new("tfidf", args => Guard(() => string.Join('\n', TermWeights.Report(Text(args, 0), TextOr(args, 1, "lines") == "paragraphs", CountOr(args, 2, 5), args.Count > 3 && args[3] is not null ? Text(args, 3) : null)))),
        new("trie", args => Guard(() => Trie(args))),
        new("bloom", args => Guard(() => Bloom(args))),
        new("hash", args => TextHasher.Hash(Text(args, 0), Choice(args, 1, HashKind.Sha256))),
        new("freq", Freq),
        new("inspect", args => string.Join('\n', CharacterInspector.Render(CharacterInspector.Describe(Text(args, 0))))),
        new("anagram", Anagram),
        new("calc", Calc),
        new("plot", args => Guard(() => string.Join('\n', FunctionPlot.Render(Text(args, 0).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), RealOr(args, 1, -10), RealOr(args, 2, 10), CountOr(args, 3, 61), CountOr(args, 4, 21), args.Count > 5 && args[5] is not null ? Real(args, 5) : null, args.Count > 6 && args[6] is not null ? Real(args, 6) : null)))),
        new("roots", args => Guard(() => string.Join('\n', NumericalAnalysis.Roots(NumericalAnalysis.FunctionOf(Text(args, 0)), RealOr(args, 1, -10), RealOr(args, 2, 10)).Select(root => root.ToString("G10", System.Globalization.CultureInfo.InvariantCulture))))),
        new("integral", args => Guard(() => NumericalAnalysis.Integral(NumericalAnalysis.FunctionOf(Text(args, 0)), Real(args, 1), Real(args, 2)))),
        new("derivative", args => Guard(() => NumericalAnalysis.Derivative(NumericalAnalysis.FunctionOf(Text(args, 0)), Real(args, 1)))),
        new("extremum", args => Guard(() => Extremum(args))),
        new("fit", args => Guard(() => string.Join('\n', PolynomialFit.Fit(PolynomialFit.ParsePoints(Text(args, 0)), CountOr(args, 1, 1)).Describe(CountOr(args, 2, 6))))),
        new("scatter", args => Guard(() => Scatter(args))),
        new("truth", args => Guard(() => string.Join('\n', BooleanExpression.Parse(Text(args, 0)).RenderTable()))),
        new("equivalent", args => Guard(() => BooleanExpression.Parse(Text(args, 0)).DescribeComparison(BooleanExpression.Parse(Text(args, 1))))),
    ];

    private static string Trie(IReadOnlyList<object?> args)
    {
        var trie = new Halcyon.Domain.Trees.Trie();
        foreach (var word in Words(args, 0))
        {
            trie.Insert(word.ToLowerInvariant());
        }

        var limit = CountOr(args, 2, 100);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1, "limit");
        return string.Join('\n', trie.Complete(TextOr(args, 1, string.Empty).ToLowerInvariant()).Take(limit));
    }

    private static bool Bloom(IReadOnlyList<object?> args)
    {
        var filter = new BloomFilter(CountOr(args, 2, 256), CountOr(args, 3, 3));
        foreach (var word in Words(args, 0))
        {
            filter.Add(word.ToLowerInvariant());
        }

        return filter.MightContain(Text(args, 1).ToLowerInvariant());
    }

    private static object? Grep(IReadOnlyList<object?> args)
    {
        var matcher = new PatternRewriter(Text(args, 1), false);
        var context = args.Count > 3 && args[3] is not null ? Count(args, 3) : 0;
        try
        {
            var found = LineSearch.Find(LineSplitter.Split(Text(args, 0)), matcher.IsMatch, Flag(args, 2), context);
            return string.Join('\n', LineSearch.Format(found, false, context > 0));
        }
        catch (InvalidOperationException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Freq(IReadOnlyList<object?> args)
    {
        var top = args.Count > 2 && args[2] is not null ? Count(args, 2) : 10;
        return string.Join('\n', FrequencyCounter.Count(Text(args, 0), Choice(args, 1, FrequencyUnit.Words), Flag(args, 3)).Take(Math.Max(0, top)).Select(entry => $"{entry.Item} {entry.Count}"));
    }

    private static object? Scatter(IReadOnlyList<object?> args)
    {
        var points = PolynomialFit.ParsePoints(Text(args, 0));
        var curve = args.Count > 1 && args[1] is not null ? PolynomialFit.Fit(points, Count(args, 1)).Predict : (Func<double, double>?)null;
        return string.Join('\n', ScatterPlot.Render(points, curve, CountOr(args, 2, 61), CountOr(args, 3, 21)));
    }

    private static object? Extremum(IReadOnlyList<object?> args)
    {
        var (x, value) = NumericalAnalysis.Extremum(NumericalAnalysis.FunctionOf(Text(args, 0)), RealOr(args, 1, -10), RealOr(args, 2, 10), Flag(args, 3));
        return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{x:G10} {value:G10}");
    }

    private static object? Calc(IReadOnlyList<object?> args)
    {
        try
        {
            return ExpressionEvaluator.Evaluate(Text(args, 0));
        }
        catch (FormatException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Anagram(IReadOnlyList<object?> args)
    {
        var letters = args.Count > 1 && args[1] is not null ? Text(args, 1) : null;
        return letters is null
            ? string.Join('\n', AnagramFinder.Groups(Text(args, 0), 2).Select(group => string.Join(' ', group)))
            : string.Join('\n', AnagramFinder.Matching(Text(args, 0), letters, Flag(args, 2), 2));
    }
}
