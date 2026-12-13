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
}
