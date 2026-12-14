using Halcyon.Domain.Analysis;

namespace Halcyon.Tests.Domain.Analysis;

public class TextEntropyTests
{
    private static TextEntropy Chars(string text) => TextEntropy.Of(text, EntropyUnit.Characters);

    [Fact]
    public void TwoEquallyCommonSymbolsNeedOneBit() => Assert.Equal(1, Chars("abbaabba").Conditional(0), 12);

    [Fact]
    public void FourEquallyCommonSymbolsNeedTwoBits() => Assert.Equal(2, Chars("abcdabcdabcddcba").Conditional(0), 1);

    [Fact]
    public void AUniformTextHasNoEntropy() => Assert.Equal(0, Chars("aaaaaaaa").Conditional(0));

    [Fact]
    public void ABiasedCoinHasItsKnownEntropy()
    {
        // 3 a's and 1 b: H = -(0.75 log2 0.75 + 0.25 log2 0.25) = 0.8113
        Assert.Equal(0.8113, Chars("aaab").Conditional(0), 4);
    }

    [Fact]
    public void APerfectlyRepeatingPatternIsFullyPredictableFromOneSymbol()
    {
        var text = Chars("abababababababab");

        Assert.Equal(1, text.Conditional(0), 12);
        Assert.Equal(0, text.Conditional(1));
        Assert.Equal(0, text.Conditional(2));
    }

    [Fact]
    public void KnowingMoreContextNeverIncreasesTheEntropy()
    {
        var text = Chars("the quick brown fox jumps over the lazy dog and the quick brown cat naps beside the lazy dog");

        for (var order = 1; order <= 4; order++)
        {
            Assert.True(text.Conditional(order) <= text.Conditional(order - 1) + 1e-9);
        }
    }

    [Fact]
    public void ARandomTextIsCloseToTheMaximum()
    {
        var random = new Random(3);
        var text = new string([.. Enumerable.Range(0, 20000).Select(_ => (char)('a' + random.Next(8)))]);

        var entropy = Chars(text);

        Assert.Equal(3, entropy.Maximum, 12);
        Assert.Equal(3, entropy.Conditional(0), 1);
        Assert.Equal(3, entropy.Conditional(1), 1);
    }

    [Fact]
    public void LettersIgnoreCaseAndPunctuation()
    {
        var entropy = TextEntropy.Of("Aa, b! B.", EntropyUnit.Letters);

        Assert.Equal(4, entropy.Count);
        Assert.Equal(2, entropy.Distinct);
        Assert.Equal(1, entropy.Conditional(0), 12);
    }

    [Fact]
    public void WordsAreLowerCasedAndStrippedOfPunctuation()
    {
        var entropy = TextEntropy.Of("The cat. the DOG, the cat!", EntropyUnit.Words);

        Assert.Equal(6, entropy.Count);
        Assert.Equal(3, entropy.Distinct);
        Assert.Equal(Math.Log2(3), entropy.Maximum, 12);
    }

    [Fact]
    public void TheReportHasAHeadingAndALinePerOrder()
    {
        var report = Chars("abababab").Report(2);

        Assert.Equal("8 symbols, 2 different; at most 1 bits each", report[0]);
        Assert.Equal("order 0: 1 bits per symbol (0% below the maximum)", report[1]);
        Assert.Equal("order 1: 0 bits per symbol (100% below the maximum)", report[2]);
        Assert.Equal(4, report.Count);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => Chars("a"));
        Assert.Throws<ArgumentException>(() => TextEntropy.Of("12 34", EntropyUnit.Letters));
        Assert.Throws<ArgumentOutOfRangeException>(() => Chars("abc").Conditional(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Chars("abc").Conditional(5));
    }
}
