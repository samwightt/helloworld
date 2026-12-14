using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ConstantDigitsTests
{
    [Theory]
    [InlineData("pi", "14159265358979323846")]
    [InlineData("e", "71828182845904523536")]
    [InlineData("sqrt2", "41421356237309504880")]
    [InlineData("phi", "61803398874989484820")]
    public void DecimalsMatchTheKnownDigits(string name, string expected) => Assert.Equal(expected, ConstantDigits.Decimals(name, 20));

    [Fact]
    public void ALongRunAgreesWithAShorterOne() =>
        Assert.StartsWith(ConstantDigits.Decimals("pi", 100), ConstantDigits.Decimals("pi", 1000));

    [Fact]
    public void PiHasTheFamousSixNinesAtTheFeynmanPoint() =>
        Assert.Equal(762, ConstantDigits.Find(ConstantDigits.Decimals("pi", 1000), "999999"));

    [Theory]
    [InlineData("pi", '3')]
    [InlineData("e", '2')]
    [InlineData("sqrt2", '1')]
    [InlineData("phi", '1')]
    public void IntegerPartIsASingleDigit(string name, char expected) => Assert.Equal(expected, ConstantDigits.IntegerPart(name));

    [Fact]
    public void FindIsOneBasedAndReportsMissesAsNull()
    {
        Assert.Equal(1, ConstantDigits.Find("1415", "14"));
        Assert.Equal(3, ConstantDigits.Find("1415", "15"));
        Assert.Null(ConstantDigits.Find("1415", "99"));
    }

    [Theory]
    [InlineData("1234567", 3, "123 456 7")]
    [InlineData("1234", 0, "1234")]
    [InlineData("12", 5, "12")]
    public void GroupSpacesDigits(string digits, int size, string expected) => Assert.Equal(expected, ConstantDigits.Group(digits, size));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => ConstantDigits.Decimals("tau", 5));
        Assert.Throws<ArgumentException>(() => ConstantDigits.IntegerPart("tau"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConstantDigits.Decimals("pi", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConstantDigits.Decimals("pi", ConstantDigits.MostDecimals + 1));
        Assert.Throws<ArgumentException>(() => ConstantDigits.Find("1", string.Empty));
    }
}
