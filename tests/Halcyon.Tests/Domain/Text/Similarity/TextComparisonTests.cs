using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Tests.Domain.Text.Similarity;

public class TextComparisonTests
{
    [Fact]
    public void IdenticalTextsAreCompletelyAlike()
    {
        var result = TextComparison.Compare("the quick fox", "the quick fox");

        Assert.Equal(1.0, result.EditSimilarity);
        Assert.Equal(1.0, result.WordOverlap);
        Assert.Equal(1.0, result.Cosine, 9);
        Assert.Equal("the quick fox", result.CommonRun);
        Assert.Equal(3, result.SharedWords);
    }

    [Fact]
    public void SimilarTextsGetIntermediateScores()
    {
        var result = TextComparison.Compare("the quick brown fox jumps", "the quick red fox leaps");

        Assert.Equal(0.72, result.EditSimilarity!.Value, 6);
        Assert.Equal(3.0 / 7, result.WordOverlap, 9);
        Assert.Equal(0.6, result.Cosine, 9);
        Assert.Equal("the quick ", result.CommonRun);
        Assert.Equal(3, result.SharedWords);
    }

    [Fact]
    public void DifferentTextsShareNothing()
    {
        var result = TextComparison.Compare("aaa", "bbb");

        Assert.Equal(0, result.WordOverlap);
        Assert.Equal(0, result.Cosine);
        Assert.Equal(0, result.SharedWords);
        Assert.Equal("", result.CommonRun);
    }

    [Fact]
    public void WordMeasuresIgnoreCaseAndPunctuation()
    {
        var result = TextComparison.Compare("Hello, World!", "world hello");

        Assert.Equal(1.0, result.WordOverlap);
        Assert.Equal(1.0, result.Cosine, 9);
    }

    [Fact]
    public void RepeatedWordsWeighTheCosine() =>
        Assert.Equal(2 / Math.Sqrt(5), TextComparison.Compare("a a b", "a").Cosine, 9);

    [Fact]
    public void TwoEmptyTextsAreAlike()
    {
        var result = TextComparison.Compare("", "");

        Assert.Equal(1.0, result.EditSimilarity);
        Assert.Equal(1.0, result.WordOverlap);
        Assert.Equal(1.0, result.Cosine);
    }

    [Fact]
    public void AnEmptyTextIsNotAlikeToAFullOne()
    {
        var result = TextComparison.Compare("", "words here");

        Assert.Equal(0.0, result.EditSimilarity);
        Assert.Equal(0.0, result.Cosine);
    }

    [Fact]
    public void LongTextsSkipTheCharacterMeasures()
    {
        var result = TextComparison.Compare(string.Join(' ', Enumerable.Repeat("a", TextComparison.MostCharacters)), "a");

        Assert.Null(result.EditSimilarity);
        Assert.Equal("", result.CommonRun);
        Assert.Equal(1.0, result.WordOverlap, 9);
    }
}
