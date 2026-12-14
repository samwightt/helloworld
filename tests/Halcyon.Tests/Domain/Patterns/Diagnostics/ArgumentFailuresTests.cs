using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class ArgumentFailuresTests
{
    [Fact]
    public void Reason_RemovesTheParameterSuffix() =>
        Assert.Equal("Too long.", ArgumentFailures.Reason(new ArgumentException("Too long.", "text")));

    [Fact]
    public void Reason_KeepsAMessageWithoutAParameter() =>
        Assert.Equal("Too long.", ArgumentFailures.Reason(new ArgumentException("Too long.")));

    [Fact]
    public void Reason_KeepsAParameterNameThatIsNotTheSuffix() =>
        Assert.Equal("Bad 'text' here. (Parameter 'other')", ArgumentFailures.Reason(new ArgumentException("Bad 'text' here. (Parameter 'other')", "text")));

    [Fact]
    public void Reason_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ArgumentFailures.Reason(null!));

    [Fact]
    public void Reason_NamesTheMissingFailure()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ArgumentFailures.Reason(null!));
        Assert.Equal("failure", failure.ParamName);
        Assert.Contains("reason out of an argument failure", failure.Message);
    }
}
