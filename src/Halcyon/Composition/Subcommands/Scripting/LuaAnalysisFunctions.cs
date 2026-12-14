using Halcyon.Domain.Analysis;
using Halcyon.Domain.Analysis.Learning;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Elections;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Anagrams;
using Halcyon.Domain.Text.Hashing;
using Halcyon.Domain.Text.Inspection;
using Halcyon.Domain.Text.Rewriting;
using Halcyon.Domain.Text.Similarity;
using Halcyon.Domain.Trees;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that search or measure a text a script already has: the Lua counterparts of <c>grep</c>, <c>hash</c>, <c>freq</c>, <c>inspect</c>, <c>anagram</c>, <c>tfidf</c> and the like.</summary>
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
        new("entropy", args => Guard(() => TextEntropy.Of(Text(args, 0), Choice(args, 1, EntropyUnit.Characters)).Conditional(CountOr(args, 2, 0)))),
        new("cluster", args => Guard(() => string.Join('\n', KMeansClustering.Render(PolynomialFit.ParsePoints(Text(args, 0)), KMeansClustering.Cluster(PolynomialFit.ParsePoints(Text(args, 0)), CountOr(args, 1, 3), new Random(Seed(args, 2))), 60, 20)))),
        new("density", args => Guard(() => string.Join(",", DensityClustering.Cluster(PolynomialFit.ParsePoints(Text(args, 0)), Real(args, 1), CountOr(args, 2, 4)).Sizes))),
        new("density_noise", args => Guard(() => (double)DensityClustering.Cluster(PolynomialFit.ParsePoints(Text(args, 0)), Real(args, 1), CountOr(args, 2, 4)).NoiseCount)),
        new("knn", args => Guard(() => NearestNeighbours.Parse(Text(args, 0)).Classify(Real(args, 1), Real(args, 2), CountOr(args, 3, 3)).Label)),
        new("knn_accuracy", args => Guard(() => NearestNeighbours.Parse(Text(args, 0)).LeaveOneOutAccuracy(CountOr(args, 1, 3)))),
        new("cluster_sizes", args => Guard(() => string.Join(",", KMeansClustering.Cluster(PolynomialFit.ParsePoints(Text(args, 0)), CountOr(args, 1, 3), new Random(Seed(args, 2))).Sizes.Order()))),
        new("cluster_elbow", args => Guard(() => string.Join(",", KMeansClustering.Elbow(PolynomialFit.ParsePoints(Text(args, 0)), CountOr(args, 1, 6), Seed(args, 2)).Select(sum => sum.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))))),
        new("match", args => Guard(() => string.Join('\n', StableMatching.Parse(Text(args, 0)).Solve(Flag(args, 1)).Select(pair => $"{pair.First}-{pair.Second}")))),
        new("match_stable", args => Guard(() => StableMatching.Parse(Text(args, 0)) is var problem && problem.BlockingPairs(problem.Solve(Flag(args, 1))).Count == 0)),
        new("classify", args => Guard(() => NaiveBayesClassifier.Parse(Text(args, 0)).Classifier.Classify(Text(args, 1))[0].Label)),
        new("classify_probability", args => Guard(() => NaiveBayesClassifier.Parse(Text(args, 0)).Classifier.Classify(Text(args, 1)).First(score => score.Label == Text(args, 2)).Probability)),
        new("classify_accuracy", args => Guard(() => NaiveBayesClassifier.Parse(Text(args, 0)).Classifier.LeaveOneOutAccuracy())),
        new("pca", args => Guard(() => PcaReport(args))),
        new("pca_share", args => Guard(() => PcaShare(args))),
        new("viterbi", args => Guard(() => Viterbi(args).States.Aggregate((a, b) => $"{a} {b}"))),
        new("viterbi_probability", args => Guard(() => Math.Exp(Viterbi(args).LogProbability))),
        new("viterbi_likelihood", args => Guard(() => Math.Exp(Viterbi(args).LogLikelihood))),
        new("separate", args => Guard(() => string.Join('\n', LinearClassifier.Learn(Text(args, 0), Choice(args, 1, LinearLearner.Logistic)).Render(60, 20)))),
        new("separate_accuracy", args => Guard(() => LinearClassifier.Learn(Text(args, 0), Choice(args, 1, LinearLearner.Logistic)).Accuracy)),
        new("separate_side", args => Guard(() => SeparateSide(args))),
        new("id3", args => Guard(() => string.Join('\n', DecisionTree.Parse(Text(args, 0)).Tree.Render()))),
        new("id3_predict", args => Guard(() => DecisionTree.Parse(Text(args, 0)).Tree.Predict(Text(args, 1).Split([' ', '\t', ','], StringSplitOptions.RemoveEmptyEntries)))),
        new("id3_accuracy", args => Guard(() => DecisionTree.Parse(Text(args, 0)).Tree.Accuracy)),
        new("entropy_report", args => Guard(() => string.Join('\n', TextEntropy.Of(Text(args, 0), Choice(args, 1, EntropyUnit.Characters)).Report(CountOr(args, 2, 2))))),
        new("inspect", args => string.Join('\n', CharacterInspector.Render(CharacterInspector.Describe(Text(args, 0))))),
        new("anagram", Anagram),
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

    private static object? Anagram(IReadOnlyList<object?> args)
    {
        var letters = args.Count > 1 && args[1] is not null ? Text(args, 1) : null;
        return letters is null
            ? string.Join('\n', AnagramFinder.Groups(Text(args, 0), 2).Select(group => string.Join(' ', group)))
            : string.Join('\n', AnagramFinder.Matching(Text(args, 0), letters, Flag(args, 2), 2));
    }

    private static object? PcaReport(IReadOnlyList<object?> args)
    {
        var analysis = PrincipalComponents.Analyse(Text(args, 0), Flag(args, 1));
        return string.Join('\n', analysis.Components.Select((component, i) =>
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"PC{i + 1} {component.Share * 100:0.#}% {string.Join(' ', component.Loadings.Select(value => value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)))}")));
    }

    private static object? PcaShare(IReadOnlyList<object?> args)
    {
        var analysis = PrincipalComponents.Analyse(Text(args, 0), Flag(args, 2));
        var number = CountOr(args, 1, 1);
        return number >= 1 && number <= analysis.Components.Count ? analysis.Components[number - 1].Share : throw new ArgumentException($"component must be 1 to {analysis.Components.Count}.");
    }

    private static HiddenMarkovDecoding Viterbi(IReadOnlyList<object?> args) =>
        HiddenMarkovModel.Parse(Text(args, 0)).Model.Decode(Text(args, 1).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static object? SeparateSide(IReadOnlyList<object?> args)
    {
        var classifier = LinearClassifier.Learn(Text(args, 0), Choice(args, 3, LinearLearner.Logistic));
        return classifier.Labels[classifier.Side(Real(args, 1), Real(args, 2))];
    }
}
