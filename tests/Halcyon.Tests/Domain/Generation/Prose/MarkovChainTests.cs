using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class MarkovChainTests
{
    private const string Corpus = "The cat sat on the mat. The dog sat on the log. A cat saw a dog on the mat.";

    [Fact]
    public void Generate_GivesTheRequestedNumberOfWords()
    {
        var chain = MarkovChain.Learn(Corpus, 2);

        Assert.Single(chain.Generate(1, 1).Split(' '));
        Assert.Equal(40, chain.Generate(40, 1).Split(' ').Length);
    }

    [Fact]
    public void Generate_IsReproducibleForASeed()
    {
        var chain = MarkovChain.Learn(Corpus, 1);

        Assert.Equal(chain.Generate(30, 5), chain.Generate(30, 5));
        Assert.NotEqual(chain.Generate(30, 5), chain.Generate(30, 6));
    }

    [Fact]
    public void Generate_OnlyUsesWordsFromTheSample()
    {
        var known = Corpus.Split(' ').ToHashSet();

        Assert.All(MarkovChain.Learn(Corpus, 2).Generate(60, 9).Split(' '), word => Assert.Contains(word, known));
    }

    [Fact]
    public void ACycleInTheSample_IsFollowedExactly() =>
        Assert.Equal("a b c a b c a", MarkovChain.Learn("a b c a b c a b c", 2).Generate(7, 3));

    [Fact]
    public void ADeadEnd_RestartsAtASentenceStart()
    {
        var chain = MarkovChain.Learn("Start here now", 1);

        Assert.Equal("Start here now Start here now Start", chain.Generate(7, 0));
    }

    [Fact]
    public void Learn_CountsTheContexts() =>
        Assert.Equal(3, MarkovChain.Learn("a b c a b c a b c", 2).ContextCount);

    [Fact]
    public void Learn_RefusesASampleTooShortForTheOrder() =>
        Assert.Contains("more than 2 words", Assert.Throws<ArgumentException>(() => MarkovChain.Learn("one two", 2)).Message);

    [Theory]
    [InlineData(0)]
    [InlineData(MarkovChain.MostOrder + 1)]
    public void Learn_RejectsAnOrderOutsideTheRange(int order) =>
        Assert.Equal("order", Assert.Throws<ArgumentOutOfRangeException>(() => MarkovChain.Learn(Corpus, order)).ParamName);

    [Theory]
    [InlineData(0)]
    [InlineData(MarkovChain.MostWords + 1)]
    public void Generate_RejectsACountOutsideTheRange(int count) =>
        Assert.Equal("count", Assert.Throws<ArgumentOutOfRangeException>(() => MarkovChain.Learn(Corpus, 1).Generate(count, 1)).ParamName);

    [Fact]
    public void Learn_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => MarkovChain.Learn(null!, 1));

    [Fact]
    public void GenerateStartingWith_BeginsWithTheLetterInEitherCase()
    {
        var chain = MarkovChain.Learn("Alpha beta gamma Alpha delta gamma beta", 1);

        Assert.StartsWith("gamma", chain.GenerateStartingWith('G', 3, new Random(1)));
        Assert.StartsWith("beta", chain.GenerateStartingWith('b', 1, new Random(1)));
        Assert.Equal(4, chain.GenerateStartingWith('a', 4, new Random(2)).Split(' ').Length);
    }

    [Fact]
    public void GenerateStartingWith_IsReproducible()
    {
        var chain = MarkovChain.Learn("one two three one two four one three", 1);

        Assert.Equal(chain.GenerateStartingWith('o', 9, new Random(4)), chain.GenerateStartingWith('o', 9, new Random(4)));
    }

    [Fact]
    public void GenerateStartingWith_RefusesBadInput()
    {
        var chain = MarkovChain.Learn("one two three", 1);

        Assert.Contains("starts with 'z'", Assert.Throws<ArgumentException>(() => chain.GenerateStartingWith('z', 1, new Random(1))).Message);
        Assert.Throws<ArgumentNullException>(() => chain.GenerateStartingWith('o', 1, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => chain.GenerateStartingWith('o', 0, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => chain.GenerateStartingWith('o', 100_001, new Random(1)));
    }
}
