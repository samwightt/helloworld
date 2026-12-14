using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class NumberBasesTests
{
    [Theory]
    [InlineData("255", null, 255)]
    [InlineData("0xff", null, 255)]
    [InlineData("0XFF", null, 255)]
    [InlineData("0b1010", null, 10)]
    [InlineData("0o17", null, 15)]
    [InlineData("ff", 16, 255)]
    [InlineData("1_000", 10, 1000)]
    [InlineData("-42", null, -42)]
    [InlineData("zz", 36, 1295)]
    [InlineData("101", 2, 5)]
    public void NumbersAreRead(string text, int? numberBase, int expected) => Assert.Equal(new BigInteger(expected), NumberBases.Parse(text, numberBase));

    [Fact]
    public void HugeNumbersAreNotLimitedToSixtyFourBits() =>
        Assert.Equal(BigInteger.Pow(2, 100), NumberBases.Parse("1" + new string('0', 100), 2));

    [Theory]
    [InlineData(0, 2, "0")]
    [InlineData(255, 2, "11111111")]
    [InlineData(255, 16, "ff")]
    [InlineData(1295, 36, "zz")]
    [InlineData(-8, 8, "-10")]
    public void NumbersAreWritten(int value, int numberBase, string expected) => Assert.Equal(expected, NumberBases.Format(value, numberBase));

    [Fact]
    public void WritingThenReadingGivesTheNumberBack()
    {
        foreach (var numberBase in new[] { 2, 7, 10, 16, 36 })
        {
            Assert.Equal(new BigInteger(123456789), NumberBases.Parse(NumberBases.Format(123456789, numberBase), numberBase));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x")]
    [InlineData("12", 2)]
    [InlineData("g", 16)]
    [InlineData("1!", null)]
    public void BadNumbersAreRejected(string text, int? numberBase = null) => Assert.Throws<FormatException>(() => NumberBases.Parse(text, numberBase));

    [Theory]
    [InlineData(1)]
    [InlineData(37)]
    public void BasesAreBounded(int numberBase)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NumberBases.Parse("1", numberBase));
        Assert.Throws<ArgumentOutOfRangeException>(() => NumberBases.Format(1, numberBase));
    }

    [Fact]
    public void BitsAreDrawnInNibblesWithARuler() =>
        Assert.Equal("5432 1098 7654 3210\n0000 0011 1110 1000", NumberBases.DrawBits(1000));

    [Fact]
    public void BitsPadToAWholeByte() => Assert.Equal("7654 3210\n0000 0101", NumberBases.DrawBits(5));

    [Fact]
    public void NegativeNumbersHaveNoBitDrawing() => Assert.Throws<ArgumentOutOfRangeException>(() => NumberBases.DrawBits(-1));
}
