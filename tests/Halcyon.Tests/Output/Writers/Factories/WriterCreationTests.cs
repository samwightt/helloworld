using Halcyon.Output.Failures;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Factories;

public class WriterCreationTests
{
    private sealed class Failing(Exception failure) : IGreetingWriterFactory
    {
        public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) => throw failure;
    }

    private static Terminal NewTerminal() => Terminal.Over(new StringWriter(), new StringWriter());

    [Fact]
    public void WriterFrom_NamesTheFactoryAndFormatter()
    {
        var failure = Assert.Throws<WriterCreationException>(() =>
            NewTerminal().WriterFrom(new Failing(new IOException("nope")), GreetingLayout.Classic));

        Assert.Equal("Failing", failure.FactoryName);
        Assert.StartsWith("Could not create a greeting writer with Failing and ", failure.Message);
        Assert.EndsWith("(IOException): nope", failure.Message);
        Assert.IsType<IOException>(failure.InnerException);
    }

    [Fact]
    public void WriterFrom_DoesNotWrapFatalFailures() =>
        Assert.Throws<OutOfMemoryException>(() =>
            NewTerminal().WriterFrom(new Failing(new OutOfMemoryException()), GreetingLayout.Classic));

    [Fact]
    public void WriterFrom_DoesNotWrapTwice()
    {
        var wrapped = new WriterCreationException(new Failing(new IOException()), GreetingLayout.Classic, new IOException());

        Assert.Same(wrapped, Assert.Throws<WriterCreationException>(() =>
            NewTerminal().WriterFrom(new Failing(wrapped), GreetingLayout.Classic)));
    }

    [Fact]
    public void WriterFrom_StillCreatesAWorkingWriter() =>
        Assert.NotNull(NewTerminal().GreetingWriter());

    [Fact]
    public void Constructor_RefusesNulls()
    {
        var factory = new Failing(new IOException());
        Assert.Throws<ArgumentNullException>(() => new WriterCreationException(null!, GreetingLayout.Classic, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new WriterCreationException(factory, null!, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new WriterCreationException(factory, GreetingLayout.Classic, null!));
    }
}
