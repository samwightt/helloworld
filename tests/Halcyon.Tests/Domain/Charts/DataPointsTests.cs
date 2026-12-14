using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class DataPointsTests
{
    private static string Show(string text) => string.Join(";", DataPoints.Parse(text).Select(p => $"{p.Label}={p.Value:0.##}"));

    [Fact]
    public void BareNumbersAreLabelledByPosition() => Assert.Equal("1=3;2=4.5", Show("3\n4.5\n"));

    [Fact]
    public void TheLastWordIsTheNumberAndTheRestTheLabel() => Assert.Equal("new york=12;b=0", Show("new york 12\r\n\n  b\t0  \n"));

    [Fact]
    public void ItAcceptsExponentNotation() => Assert.Equal("1=1000", Show("1e3"));

    [Theory]
    [InlineData("", "no data")]
    [InlineData("\n \n", "no data")]
    [InlineData("a 1\nb x", "Line 2: 'x' is not a number.")]
    [InlineData("label", "Line 1: 'label' is not a number.")]
    [InlineData("NaN", "'NaN' is not a number.")]
    [InlineData("a -1", "Line 1: -1 is negative")]
    public void BadDataIsRefused(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => DataPoints.Parse(text)).Message);

    [Fact]
    public void TooManyPointsAreRefused() =>
        Assert.Contains("at most 1000 points", Assert.Throws<FormatException>(() => DataPoints.Parse(string.Join("\n", Enumerable.Repeat("1", 1001)))).Message);

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => DataPoints.Parse(null!));
}
