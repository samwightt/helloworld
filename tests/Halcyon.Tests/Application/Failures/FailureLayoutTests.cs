using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class FailureLayoutTests
{
    [Fact]
    public void Error_PrefixesTheMessageWithErrorColon() =>
        Assert.Equal("error: boom", FailureLayout.Error.Format(new InvalidOperationException("boom")));

    [Fact]
    public void Format_UsesTheGivenPrefix() =>
        Assert.Equal("fatal - boom", new FailureLayout("fatal - ").Format(new InvalidOperationException("boom")));

    [Fact]
    public void Format_RejectsNullFailure() =>
        Assert.Throws<ArgumentNullException>(() => FailureLayout.Error.Format(null!));

    [Fact]
    public void Layouts_WithSamePrefix_AreEqual() =>
        Assert.Equal(new FailureLayout("error: "), FailureLayout.Error);

    [Fact]
    public void Constructor_RejectsNullPrefix() =>
        Assert.Throws<ArgumentNullException>(() => new FailureLayout(null!));

    [Fact]
    public void NullArguments_SayWhatTheLayoutNeeds()
    {
        var prefix = Assert.Throws<ArgumentNullException>(() => new FailureLayout(null!));
        var failure = Assert.Throws<ArgumentNullException>(() => FailureLayout.Error.Format(null!));

        Assert.Contains("needs the prefix to print before a failure message", prefix.Message);
        Assert.Contains("has no failure to format", failure.Message);
    }
}
