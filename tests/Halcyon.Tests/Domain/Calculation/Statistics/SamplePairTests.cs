using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class SamplePairTests
{
    [Fact]
    public void ItReadsTwoLines()
    {
        var pair = SamplePair.Parse("# a\n1 2 3\n\n4, 5");

        Assert.Equal([1.0, 2.0, 3.0], pair.First);
        Assert.Equal([4.0, 5.0], pair.Second);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 2")]
    [InlineData("1\n2\n3")]
    public void AnyOtherCountIsRefused(string text) => Assert.Contains("Give 2 lines", Assert.Throws<ArgumentException>(() => SamplePair.Parse(text)).Message);

    [Fact]
    public void ANonNumberIsAFormatError() => Assert.Throws<FormatException>(() => SamplePair.Parse("a\nb"));
}
