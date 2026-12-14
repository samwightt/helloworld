using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class DoubleFailureExceptionTests
{
    [Fact]
    public void Message_QuotesBothFailuresWithTheirTypes() =>
        Assert.StartsWith(
            "The failure policy failed while handling a failure: InvalidOperationException: run broke. Handling it threw IOException: disk gone.",
            new DoubleFailureException(new InvalidOperationException("run broke."), new IOException("disk gone")).Message);

    [Fact]
    public void Message_SaysWhenHandlingFailedTheSameWayAgain() =>
        Assert.StartsWith(
            "The failure policy failed while handling a failure: IOException: x. Handling it failed the same way again.",
            new DoubleFailureException(new IOException("x"), new IOException("x")).Message);

    [Fact]
    public void Message_PutsLongAndMultiLineQuotesOnOneShortLine()
    {
        var message = new DoubleFailureException(new IOException("a\nb " + new string('z', 300)), new IOException(" ")).Message.Split('\n')[0];

        Assert.Contains("IOException: a b zzz", message);
        Assert.Contains("…. Handling it threw IOException.", message);
    }

    [Fact]
    public void Construction_RejectsMissingFailures()
    {
        Assert.Throws<ArgumentNullException>(() => new DoubleFailureException(null!, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new DoubleFailureException(new IOException(), null!));
    }

    [Fact]
    public void Properties_KeepBothFailures()
    {
        var original = new IOException("a");
        var handling = new InvalidOperationException("b");

        var doubled = new DoubleFailureException(original, handling);

        Assert.Same(original, doubled.Original);
        Assert.Same(handling, doubled.Handling);
        Assert.Equal([original, handling], doubled.InnerExceptions);
    }

    [Fact]
    public void Depth_AndRoot_FollowNestedDoubleFailuresBackToTheRunsOwnFailure()
    {
        var first = new IOException("the run");
        var once = new DoubleFailureException(first, new InvalidOperationException("handler 1"));
        var twice = new DoubleFailureException(once, new TimeoutException("handler 2"));

        Assert.Equal(1, once.Depth);
        Assert.Equal(2, twice.Depth);
        Assert.Same(first, once.Root);
        Assert.Same(first, twice.Root);
        Assert.Contains("The run first failed with IOException: the run; 2 handlers have failed since.", twice.Message);
    }

    [Fact]
    public void Message_OfASingleLevelNamesNoRootSeparately() =>
        Assert.DoesNotContain("first failed", new DoubleFailureException(new IOException("a"), new IOException("b")).Message);
}
