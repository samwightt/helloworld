using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class DoubleFailureExceptionTests
{
    [Fact]
    public void Message_QuotesTheOriginalFailure() =>
        Assert.Equal(
            "The failure policy failed while handling a failure: run broke",
            new DoubleFailureException(new InvalidOperationException("run broke"), new IOException("x")).Message.Split(" (")[0]);

    [Fact]
    public void Construction_RejectsMissingFailures()
    {
        Assert.Throws<ArgumentNullException>(() => new DoubleFailureException(null!, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new DoubleFailureException(new IOException(), null!));
    }
}
