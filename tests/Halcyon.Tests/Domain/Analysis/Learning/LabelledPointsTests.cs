using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class LabelledPointsTests
{
    [Fact]
    public void ItReadsPointsInOrder()
    {
        var points = LabelledPoints.Parse("1 2 a\n3.5, -4, b");

        Assert.Equal([new LabelledPoint(1, 2, "a"), new LabelledPoint(3.5, -4, "b")], points);
    }

    [Fact]
    public void CommentsAndBlankLinesAreSkipped() => Assert.Single(LabelledPoints.Parse("# header\n\n1 2 a # trailing\n"));

    [Fact]
    public void NothingIsAnEmptyList() => Assert.Empty(LabelledPoints.Parse(string.Empty));

    [Theory]
    [InlineData("1 2", "Line 1")]
    [InlineData("1 2 a\nx 2 b", "Line 2")]
    [InlineData("1 NaN a", "Line 1")]
    [InlineData("1 2 a b", "Line 1")]
    public void BadLinesNameTheirNumber(string text, string expected) => Assert.Contains(expected, Assert.Throws<FormatException>(() => LabelledPoints.Parse(text)).Message);

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => LabelledPoints.Parse(null!));
}
