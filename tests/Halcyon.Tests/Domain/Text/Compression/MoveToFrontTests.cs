using System.Text;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Tests.Domain.Text.Compression;

public class MoveToFrontTests
{
    [Fact]
    public void RepeatedBytesBecomeZeros() => Assert.Equal([110, 0, 99, 99, 0, 0], MoveToFront.Encode(Encoding.ASCII.GetBytes("nnbaaa")));

    [Fact]
    public void AlternatingBytesStayNearTheFront() => Assert.Equal([97, 98, 1, 1], MoveToFront.Encode(Encoding.ASCII.GetBytes("abab")));

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("banana")]
    [InlineData("héllo wörld ✓")]
    public void DecodingRestoresTheBytes(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        Assert.Equal(bytes, MoveToFront.Decode(MoveToFront.Encode(bytes)));
    }

    [Fact]
    public void AllByteValuesRoundTrip()
    {
        var bytes = Enumerable.Range(0, 256).Concat(Enumerable.Range(0, 256).Reverse()).Select(value => (byte)value).ToArray();
        Assert.Equal(bytes, MoveToFront.Decode(MoveToFront.Encode(bytes)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    public void PositionsOutsideTheTableAreRefused(int position) => Assert.Throws<ArgumentOutOfRangeException>(() => MoveToFront.Decode([position]));
}
