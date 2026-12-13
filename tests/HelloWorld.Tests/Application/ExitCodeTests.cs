using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class ExitCodeTests
{
    [Fact]
    public void Success_IsZero() =>
        Assert.Equal(0, ExitCode.Success.Value);

    [Fact]
    public void Failure_IsNonZero() =>
        Assert.NotEqual(0, ExitCode.Failure.Value);

    [Fact]
    public void IsSuccess_IsTrueOnlyForZero()
    {
        Assert.True(ExitCode.Success.IsSuccess);
        Assert.False(ExitCode.Failure.IsSuccess);
        Assert.False(new ExitCode(42).IsSuccess);
    }

    [Fact]
    public void ExitCodes_WithSameValue_AreEqual() =>
        Assert.Equal(new ExitCode(0), ExitCode.Success);

    [Fact]
    public void ToString_ReturnsTheNumber() =>
        Assert.Equal("42", new ExitCode(42).ToString());
}
