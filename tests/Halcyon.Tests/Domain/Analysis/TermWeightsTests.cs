using Halcyon.Domain.Analysis;

namespace Halcyon.Tests.Domain.Analysis;

public class TermWeightsTests
{
    private static TermWeights Make(params string[] documents) => TermWeights.Create([.. documents.Select(TermWeights.Tokenize)]);

    [Fact]
    public void TokenizeLowerCasesAndKeepsApostrophesAndDigits() =>
        Assert.Equal(["don't", "stop", "me", "now", "2", "times"], TermWeights.Tokenize("Don't STOP me-now, 2 times!"));

    [Fact]
    public void ARareWordOutweighsACommonOneOfEqualFrequency()
    {
        var weights = Make("apple pear", "apple plum", "apple fig");
        var top = weights.TopTerms(0, 2);

        Assert.Equal("pear", top[0].Term);
        Assert.Equal("apple", top[1].Term);
        Assert.True(top[0].Weight > top[1].Weight);
    }

    [Fact]
    public void WeightsMatchTheSmoothedFormula()
    {
        var weights = Make("a b", "a");

        Assert.Equal(0.5 * (Math.Log(3.0 / 3) + 1), weights.TopTerms(0, 5).Single(term => term.Term == "a").Weight, 10);
        Assert.Equal(0.5 * (Math.Log(3.0 / 2) + 1), weights.TopTerms(0, 5).Single(term => term.Term == "b").Weight, 10);
    }

    [Fact]
    public void TopTermsHonoursTheLimitAndBreaksTiesAlphabetically()
    {
        var top = Make("zeta alpha beta").TopTerms(0, 2);

        Assert.Equal(["alpha", "beta"], top.Select(term => term.Term));
    }

    [Fact]
    public void RankPutsTheBestMatchFirst()
    {
        var ranking = Make("cats purr", "dogs bark", "birds sing").Rank(TermWeights.Tokenize("dogs"));

        Assert.Equal(1, ranking[0].Document);
        Assert.Equal(1 / Math.Sqrt(2), ranking[0].Similarity, 10);
        Assert.Equal(0, ranking[1].Similarity);
    }

    [Fact]
    public void AQueryOfUnknownWordsMatchesNothing() =>
        Assert.All(Make("a b", "c d").Rank(["zzz"]), rank => Assert.Equal(0, rank.Similarity));

    [Fact]
    public void RankingTiesKeepDocumentOrder() =>
        Assert.Equal([0, 1], Make("x", "y").Rank(["q"]).Select(rank => rank.Document));

    [Fact]
    public void CountIsTheNumberOfDocuments() => Assert.Equal(3, Make("a", "b", "c").Count);

    [Fact]
    public void ReportListsTermsPerLineOrRanksAQuery()
    {
        var terms = TermWeights.Report("cats purr\ndogs bark", false, 1, null);
        var ranked = TermWeights.Report("cats purr\ndogs bark", false, 1, "dogs");

        Assert.Equal(["1: cats (0.703)", "2: bark (0.703)"], terms);
        Assert.Equal(["0.707  2: dogs bark"], ranked);
    }

    [Fact]
    public void ReportSplitsParagraphsAndRefusesTextWithoutWords()
    {
        Assert.Equal(2, TermWeights.Report("a b\nc\n\nd e", true, 3, null).Count);
        Assert.Throws<ArgumentException>(() => TermWeights.Report("?? !!", false, 3, null));
    }
}
