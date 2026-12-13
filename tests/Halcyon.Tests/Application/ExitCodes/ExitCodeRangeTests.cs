using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes;

public class ExitCodeRangeTests
{
    [Fact]
    public void Process_CoversZeroToTwoFiftyFive()
    {
        Assert.Equal(0, ExitCodeRange.Process.Min);
        Assert.Equal(255, ExitCodeRange.Process.Max);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(255)]
    public void Contains_IsTrueInsideTheBounds(int value) =>
        Assert.True(ExitCodeRange.Process.Contains(value));

    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Contains_IsFalseOutsideTheBounds(int value) =>
        Assert.False(ExitCodeRange.Process.Contains(value));

    [Fact]
    public void Require_ReturnsAValueInsideTheRange() =>
        Assert.Equal(42, ExitCodeRange.Process.Require(42));

    [Fact]
    public void Require_RefusesAValueOutsideTheRangeNamingTheParameterAndBounds()
    {
        var wrong = 300;

        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => ExitCodeRange.Process.Require(wrong));

        Assert.Equal("wrong", failure.ParamName);
        Assert.Contains("between 0 and 255", failure.Message);
        Assert.Equal(300, failure.ActualValue);
    }

    [Fact]
    public void Values_ListsEveryValueLowestFirst()
    {
        var values = ExitCodeRange.Process.Values().ToArray();

        Assert.Equal(256, values.Length);
        Assert.Equal(0, values[0]);
        Assert.Equal(255, values[^1]);
        Assert.Equal(values.Order(), values);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(255, 255)]
    public void OffsetOf_CountsFromTheLowestValue(int value, int expected) =>
        Assert.Equal(expected, ExitCodeRange.Process.OffsetOf(value));

    [Fact]
    public void OffsetOf_RefusesAValueOutsideTheRange() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ExitCodeRange.Process.OffsetOf(256));
}
