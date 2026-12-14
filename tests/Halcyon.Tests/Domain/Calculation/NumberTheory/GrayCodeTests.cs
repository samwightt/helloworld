using System.Numerics;
using BitOperations = System.Numerics.BitOperations;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class GrayCodeTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    [InlineData(5, 7)]
    [InlineData(255, 128)]
    public void EncodingMatchesTheKnownValues(int number, int gray) => Assert.Equal((BigInteger)gray, GrayCode.Encode(number));

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(1000)]
    public void DecodingUndoesEncoding(int number) => Assert.Equal((BigInteger)number, GrayCode.Decode(GrayCode.Encode(number)));

    [Fact]
    public void BigNumbersRoundTrip()
    {
        var big = BigInteger.Pow(7, 80);
        Assert.Equal(big, GrayCode.Decode(GrayCode.Encode(big)));
    }

    [Fact]
    public void NeighbouringCodesDifferInOneBit()
    {
        var table = GrayCode.Table(6);
        for (var index = 1; index < table.Count; index++)
        {
            Assert.Equal(1, BitOperations.PopCount((uint)(table[index] ^ table[index - 1])));
        }
    }

    [Fact]
    public void TheTableCoversEveryValueOnce() => Assert.Equal(Enumerable.Range(0, 16), GrayCode.Table(4).Order());

    [Fact]
    public void BinaryPadsToTheWidth() => Assert.Equal("00101", GrayCode.Binary(5, 5));

    [Fact]
    public void ZeroIsOneDigit() => Assert.Equal("0", GrayCode.Binary(0, 0));

    [Fact]
    public void NegativesAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GrayCode.Encode(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => GrayCode.Decode(-1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void TableWidthsAreBounded(int bits) => Assert.Throws<ArgumentOutOfRangeException>(() => GrayCode.Table(bits));
}
