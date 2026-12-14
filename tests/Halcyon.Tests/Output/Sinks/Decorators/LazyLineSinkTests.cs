using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;

namespace Halcyon.Tests.Output.Sinks.Decorators;

public class LazyLineSinkTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void Of_DoesNotCreateTheSinkUntilALineIsWritten()
    {
        var created = 0;

        var lazy = LazyLineSink.Of(() =>
        {
            created++;
            return new RecordingSink();
        });

        Assert.Equal(0, created);
        Assert.NotNull(lazy);
    }

    [Fact]
    public void WriteLine_CreatesTheSinkOnceAndForwardsEveryLine()
    {
        var created = 0;
        var sink = new RecordingSink();
        var lazy = LazyLineSink.Of(() =>
        {
            created++;
            return sink;
        });

        lazy.WriteLine("a");
        lazy.WriteLine("b");

        Assert.Equal(1, created);
        Assert.Equal(["a", "b"], sink.Lines);
    }

    [Fact]
    public void WriteLine_RejectsANullLineWithoutCreatingTheSink()
    {
        var created = 0;
        var lazy = LazyLineSink.Of(() =>
        {
            created++;
            return new RecordingSink();
        });

        Assert.Throws<ArgumentNullException>(() => lazy.WriteLine(null!));
        Assert.Equal(0, created);
    }

    [Fact]
    public void WriteLine_WhenTheCreationProducesNoSink_FailsWithANamedBreach()
    {
        var lazy = LazyLineSink.Of(() => null);

        var error = Assert.Throws<InvalidOperationException>(() => lazy.WriteLine("x"));

        Assert.Equal("The assembly of a ILineSink produced nothing (a lambda in LazyLineSinkTests made it).", error.Message);
    }

    [Fact]
    public void Of_RejectsNullCreation() => Assert.Throws<ArgumentNullException>(() => LazyLineSink.Of(null!));
}
