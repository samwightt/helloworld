using Halcyon.Output.Failures;
using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Tests.Output.Writers;

public class GreetingWriteFailureTests
{
    private sealed class Failing(Exception failure) : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw failure;
    }

    [Fact]
    public void Write_NamesTheGreetingAndKeepsTheCause()
    {
        var cause = new IOException("disk");

        var failure = Assert.Throws<GreetingWriteException>(() => GuardedGreetingWriter.Over(new Failing(cause)).Write(Greeting.HelloWorld));

        Assert.Equal("Could not write the greeting \"Hello World\"", failure.Message);
        Assert.Same(cause, failure.InnerException);
        Assert.Same(Greeting.HelloWorld, failure.Greeting);
    }

    [Fact]
    public void Write_DoesNotWrapFatalFailures() =>
        Assert.Throws<OutOfMemoryException>(() => GuardedGreetingWriter.Over(new Failing(new OutOfMemoryException())).Write(Greeting.HelloWorld));

    [Fact]
    public void Write_DoesNotWrapACancellation() =>
        Assert.Throws<OperationCanceledException>(() => GuardedGreetingWriter.Over(new Failing(new OperationCanceledException())).Write(Greeting.HelloWorld));

    [Fact]
    public void Write_DoesNotWrapTwice()
    {
        var wrapped = new GreetingWriteException(Greeting.HelloWorld, new IOException());

        Assert.Same(wrapped, Assert.Throws<GreetingWriteException>(() => GuardedGreetingWriter.Over(new Failing(wrapped)).Write(Greeting.HelloWorld)));
    }

    [Fact]
    public void Write_StillRefusesAMissingGreetingUnwrapped() =>
        Assert.Throws<ArgumentNullException>(() => GuardedGreetingWriter.Over(new Failing(new IOException())).Write(null!));

    [Fact]
    public void Constructor_RefusesNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new GreetingWriteException(null!, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new GreetingWriteException(Greeting.HelloWorld, null!));
    }

    [Fact]
    public void Message_CarriesTheRequestHistoryOnlyWhenThereIsOne()
    {
        Assert.Equal("Could not write the greeting \"Hello World\"", new GreetingWriteException(Greeting.HelloWorld, new IOException()).Message);
        Assert.EndsWith("(request 2, after 1 earlier failure)", new GreetingWriteException(Greeting.HelloWorld, new IOException(), 2, 1).Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => new GreetingWriteException(Greeting.HelloWorld, new IOException(), 0));
    }
}
