using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes;

public class ExitCodeTests
{
    [Fact]
    public void Success_IsZero() =>
        Assert.Equal(0, ExitCode.Success.Value);

    [Fact]
    public void Failure_IsNonZero() =>
        Assert.NotEqual(0, ExitCode.Failure.Value);

    [Fact]
    public void ExitCodes_WithSameValue_AreEqual() =>
        Assert.Equal(new ExitCode(0), ExitCode.Success);

    [Fact]
    public void ToString_ReturnsTheNumber() =>
        Assert.Equal("42", new ExitCode(42).ToString());

    [Fact]
    public void ImplicitConversionToInt_YieldsTheProcessValue()
    {
        int success = ExitCode.Success;
        int custom = new ExitCode(42);

        Assert.Equal(0, success);
        Assert.Equal(42, custom);
    }

    [Fact]
    public void ImplicitConversionToInt_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => { int _ = (ExitCode)null!; });

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(255)]
    public void Of_CreatesAnExitCodeWithThatValue(int value)
    {
        Assert.Equal(value, ExitCode.Of(value).Value);
        Assert.Equal(new ExitCode(value), ExitCode.Of(value));
    }

    [Fact]
    public void WellKnownCodes_AreBuiltWithTheirProcessValues()
    {
        Assert.Equal(0, ExitCode.Success.Value);
        Assert.Equal(1, ExitCode.Failure.Value);
    }

    [Fact]
    public void AsPolicy_ReportsThisCodeForAnyResult()
    {
        var policy = ExitCode.Failure.AsPolicy<string>();

        Assert.Equal(ExitCode.Failure, policy.CodeFor("anything"));
        Assert.Equal(ExitCode.Failure, policy.CodeFor(""));
    }

    [Fact]
    public void AsPolicy_IsAFixedExitCodePolicy() =>
        Assert.IsType<FixedExitCodePolicy<object>>(ExitCode.Success.AsPolicy<object>());

    [Fact]
    public void Reporting_UsesTheCodeAsItsPolicy() =>
        Assert.Equal(ExitCode.Success, NonNullResultExitCodePolicy<string>.Reporting(ExitCode.Success).CodeFor("x"));

    [Fact]
    public void Reporting_RejectsANullCode() =>
        Assert.Throws<ArgumentNullException>(() => NonNullResultExitCodePolicy<string>.Reporting(null!));

    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    public void Constructor_RefusesCodesAProcessCannotReport(int value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExitCode(value));

    [Theory]
    [InlineData(0)]
    [InlineData(255)]
    public void Constructor_AcceptsTheBoundsOfTheRange(int value) =>
        Assert.Equal(value, new ExitCode(value).Value);

    [Fact]
    public void Of_RefusesCodesOutsideTheRange() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ExitCode.Of(1000));
}
