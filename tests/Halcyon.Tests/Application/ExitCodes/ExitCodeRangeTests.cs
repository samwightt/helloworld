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
        Assert.Contains("An exit code must be from 0 to 255, but was 300, which is above the range.", failure.Message);
        Assert.Equal(300, failure.ActualValue);
    }

    [Fact]
    public void Count_IsTheNumberOfValuesEndsIncluded() =>
        Assert.Equal(256, ExitCodeRange.Process.Count);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(255, 255)]
    public void OffsetOf_CountsFromTheLowestValue(int value, int expected) =>
        Assert.Equal(expected, ExitCodeRange.Process.OffsetOf(value));

    [Fact]
    public void OffsetOf_RefusesAValueOutsideTheRange() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ExitCodeRange.Process.OffsetOf(256));

    [Fact]
    public void AValueBelowTheRange_IsSaidToBeBelowIt()
    {
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => new ExitCode(-3));

        Assert.Contains("which is below the range", failure.Message);
    }
}
