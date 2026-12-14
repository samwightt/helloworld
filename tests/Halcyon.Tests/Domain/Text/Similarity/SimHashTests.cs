using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Tests.Domain.Text.Similarity;

public class SimHashTests
{
    private const string Original = "the quick brown fox jumps over the lazy dog while the sun sets slowly behind the old stone bridge";
    private const string Unrelated = "quarterly revenue exceeded projections as cloud subscriptions grew faster than analysts had expected";

    [Fact]
    public void TheSameTextHasTheSameFingerprint() => Assert.Equal(SimHash.Of(Original), SimHash.Of(Original));

    [Fact]
    public void CaseAndPunctuationAreIgnored() => Assert.Equal(SimHash.Of("Hello, World! Hello again."), SimHash.Of("hello world hello again"));

    [Fact]
    public void AOneWordChangeIsCloserThanAnUnrelatedText()
    {
        var edited = Original.Replace("lazy", "sleepy");

        var near = SimHash.Distance(SimHash.Of(Original), SimHash.Of(edited));
        var far = SimHash.Distance(SimHash.Of(Original), SimHash.Of(Unrelated));

        Assert.True(near < far, $"{near} should be less than {far}");
        Assert.True(near < 20);
    }

    [Fact]
    public void UnrelatedTextsDifferInAboutHalfTheBits() => Assert.InRange(SimHash.Distance(SimHash.Of(Original), SimHash.Of(Unrelated)), 14, 50);

    [Fact]
    public void DistanceCountsDifferingBits()
    {
        Assert.Equal(0, SimHash.Distance(5, 5));
        Assert.Equal(2, SimHash.Distance(0b1010, 0b0000));
        Assert.Equal(64, SimHash.Distance(0, ulong.MaxValue));
    }

    [Fact]
    public void SimilarityIsTheShareOfMatchingBits()
    {
        Assert.Equal(1, SimHash.Similarity(0));
        Assert.Equal(0.75, SimHash.Similarity(16));
    }

    [Fact]
    public void ATextWithNoWordsHasNoFingerprint() => Assert.Equal(0UL, SimHash.Of("  ...  "));

    [Fact]
    public void ShingleSizeChangesTheFingerprint() => Assert.NotEqual(SimHash.Of(Original, 1), SimHash.Of(Original, 3));

    [Fact]
    public void BadShinglesAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SimHash.Of("a b", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SimHash.Of("a b", 7));
        Assert.Throws<ArgumentNullException>(() => SimHash.Of(null!));
    }
}
