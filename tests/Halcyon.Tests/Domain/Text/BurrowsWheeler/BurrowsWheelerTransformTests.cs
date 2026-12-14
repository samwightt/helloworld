using Halcyon.Domain.Text.BurrowsWheeler;

namespace Halcyon.Tests.Domain.Text.BurrowsWheeler;

public class BurrowsWheelerTransformTests
{
    [Fact]
    public void BananaIsTheClassicExample() => Assert.Equal(("nnbaaa", 3), BurrowsWheelerTransform.Encode("banana"));

    [Fact]
    public void TheMatrixIsTheSortedRotations() =>
        Assert.Equal(["abanan", "anaban", "ananab", "banana", "nabana", "nanaba"], BurrowsWheelerTransform.Matrix("banana"));

    [Theory]
    [InlineData("banana")]
    [InlineData("a")]
    [InlineData("aaaa")]
    [InlineData("abracadabra")]
    [InlineData("the quick brown fox: jumps over 13 lazy dogs!")]
    [InlineData("mississippi")]
    [InlineData("abab")]
    public void DecodingRestoresTheText(string text)
    {
        var (last, row) = BurrowsWheelerTransform.Encode(text);
        Assert.Equal(text, BurrowsWheelerTransform.Decode(last, row));
    }

    [Fact]
    public void TheLastColumnHasTheSameLetters() =>
        Assert.Equal("abracadabra".Order(), BurrowsWheelerTransform.Encode("abracadabra").Last.Order());

    [Fact]
    public void RepeatedTextClustersLetters() => Assert.Equal("nnbaaa", BurrowsWheelerTransform.Encode("banana").Last);

    [Fact]
    public void LongRunsAreFastEnough() => Assert.Equal(2000, BurrowsWheelerTransform.Encode(new string('a', 2000)).Last.Length);

    [Fact]
    public void EmptyAndHugeTextsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => BurrowsWheelerTransform.Encode(string.Empty));
        Assert.Throws<ArgumentException>(() => BurrowsWheelerTransform.Encode(new string('a', 2001)));
        Assert.Throws<ArgumentException>(() => BurrowsWheelerTransform.Decode(string.Empty, 0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void RowsMustBeInTheMatrix(int row) => Assert.Throws<ArgumentOutOfRangeException>(() => BurrowsWheelerTransform.Decode("nnbaaa", row));
}
