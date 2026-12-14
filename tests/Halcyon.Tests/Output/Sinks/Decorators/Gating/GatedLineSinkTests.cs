using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Sinks.Decorators.Gating;

public class GatedLineSinkTests
{
    private sealed class CountingGate : WorkGate
    {
        public int Executions { get; private set; }

        protected override void Execute<TState>(TState state, Action<TState> work)
        {
            Executions++;
            work(state);
        }
    }

    private sealed class Sink(List<string> lines) : ILineSink
    {
        public void WriteLine(string line) => lines.Add(line);
    }

    private sealed class Gated(ILineSink inner, WorkGate gate) : GatedLineSink(inner, gate);

    [Fact]
    public void WriteLine_PassesTheLineThroughTheGateToTheInnerSink()
    {
        var lines = new List<string>();
        var gate = new CountingGate();

        new Gated(new Sink(lines), gate).WriteLine("hello");

        Assert.Equal(["hello"], lines);
        Assert.Equal(1, gate.Executions);
    }

    [Fact]
    public void WriteLine_RejectsNullBeforeTheGateIsUsed()
    {
        var gate = new CountingGate();

        Assert.Throws<ArgumentNullException>(() => new Gated(new Sink([]), gate).WriteLine(null!));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Constructor_RejectsANullGate() =>
        Assert.Throws<ArgumentNullException>(() => new Gated(new Sink([]), null!));

    [Fact]
    public void Constructor_RejectsANullInnerSink() =>
        Assert.Throws<ArgumentNullException>(() => new Gated(null!, new CountingGate()));

    [Fact]
    public void SynchronizedSink_IsAGatedSink() =>
        Assert.IsAssignableFrom<GatedLineSink>(SynchronizedLineSink.Over(new Sink([])));
}
