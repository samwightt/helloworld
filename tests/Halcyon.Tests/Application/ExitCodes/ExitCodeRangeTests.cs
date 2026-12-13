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
}
