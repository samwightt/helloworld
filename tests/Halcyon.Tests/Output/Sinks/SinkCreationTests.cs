using Halcyon.Output.Failures;
using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;
using Halcyon.Output.Terminals.Streams;

namespace Halcyon.Tests.Output.Sinks;

public class SinkCreationTests
{
    private sealed class FailingFactory(Exception failure, bool afterFirst = false) : ILineSinkFactory
    {
        private int _made;

        public ILineSink Create(TextWriter writer)
        {
            if (!afterFirst || _made++ > 0)
            {
                throw failure;
            }

            return TextWriterLineSink.Over(writer);
        }
    }

    [Fact]
    public void Describe_NamesOneSharedWriterOrBothTypes()
    {
        var shared = new StringWriter();

        Assert.Equal("one StringWriter for output and error", new StreamPair(shared, shared).Describe());
        Assert.Equal("output: StringWriter, error: StringWriter", new StreamPair(new StringWriter(), new StringWriter()).Describe());
    }

    [Fact]
    public void ToSinks_NamesTheOutputHalfWhenItsFactoryFails()
    {
        var pair = new StreamPair(new StringWriter(), new StringWriter());

        var failure = Assert.Throws<SinkCreationException>(() => pair.ToSinks(new FailingFactory(new InvalidOperationException("boom"))));

        Assert.Equal(StreamSide.Output, failure.Side);
        Assert.Contains("output half", failure.Message);
        Assert.Contains("output: StringWriter, error: StringWriter", failure.Message);
        Assert.EndsWith("boom", failure.Message);
        Assert.IsType<InvalidOperationException>(failure.InnerException);
    }

    [Fact]
    public void ToSinks_NamesTheErrorHalfWhenItIsFirstUsed()
    {
        var pair = new StreamPair(new StringWriter(), new StringWriter());
        var sinks = pair.ToSinks(new FailingFactory(new InvalidOperationException("late"), afterFirst: true));

        var failure = Assert.Throws<SinkCreationException>(() => sinks.Error.WriteLine("x"));

        Assert.Equal(StreamSide.Error, failure.Side);
        Assert.Contains("error half", failure.Message);
    }

    [Fact]
    public void ToSinks_DoesNotWrapFatalFailures() =>
        Assert.Throws<OutOfMemoryException>(() =>
            new StreamPair(new StringWriter(), new StringWriter()).ToSinks(new FailingFactory(new OutOfMemoryException())));

    [Fact]
    public void Constructor_RefusesNulls()
    {
        var pair = new StreamPair(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => new SinkCreationException(StreamSide.Output, null!, new Exception()));
        Assert.Throws<ArgumentNullException>(() => new SinkCreationException(StreamSide.Output, pair, null!));
    }
}
