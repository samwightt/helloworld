using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class NumberTableTests
{
    [Fact]
    public void ItReadsRowsOfNumbers() => Assert.Equal([[1.0, 2.5], [-3.0, 4.0]], NumberTable.Parse("1 2.5\n-3, 4", 10));

    [Fact]
    public void CommentsAndBlankLinesAreSkipped() => Assert.Single(NumberTable.Parse("# header\n\n1 2 # note\n", 10));

    [Theory]
    [InlineData("", "1 to 10")]
    [InlineData("1 2\n3", "Line 2")]
    [InlineData("1 x", "'x'")]
    [InlineData("1 NaN", "'NaN'")]
    [InlineData("1 2 3", "1 to 2")]
    public void BadTablesNameTheProblem(string text, string expected)
    {
        var size = text == "1 2 3" ? 2 : 10;

        Assert.Contains(expected, Assert.Throws<FormatException>(() => NumberTable.Parse(text, size)).Message);
    }

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => NumberTable.Parse(null!, 10));
}
