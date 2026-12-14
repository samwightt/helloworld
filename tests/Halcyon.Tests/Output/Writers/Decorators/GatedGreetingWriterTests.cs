using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Tests.Output.Writers.Decorators;

public class GatedGreetingWriterTests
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

    private sealed class Writer(List<Greeting> log) : IGreetingWriter
    {
        public void Write(Greeting greeting) => log.Add(greeting);
    }

    private sealed class Gated(IGreetingWriter inner, WorkGate gate) : GatedGreetingWriter(inner, gate);

    [Fact]
    public void Write_PassesTheGreetingThroughTheGateToTheInnerWriter()
    {
        var log = new List<Greeting>();
        var gate = new CountingGate();

        new Gated(new Writer(log), gate).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], log);
        Assert.Equal(1, gate.Executions);
    }

    [Fact]
    public void Write_RejectsNullBeforeTheGateIsUsed()
    {
        var gate = new CountingGate();

        Assert.Throws<ArgumentNullException>(() => new Gated(new Writer([]), gate).Write(null!));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Constructor_RejectsANullGate() =>
        Assert.Throws<ArgumentNullException>(() => new Gated(new Writer([]), null!));

    [Fact]
    public void Constructor_RejectsANullInnerWriter() =>
        Assert.Throws<ArgumentNullException>(() => new Gated(null!, new CountingGate()));

    [Fact]
    public void BothGuardingWritersAreGatedWriters()
    {
        Assert.IsAssignableFrom<GatedGreetingWriter>(SynchronizedGreetingWriter.Over(new Writer([])));
        Assert.IsAssignableFrom<GatedGreetingWriter>(NonReentrantGreetingWriter.Over(new Writer([])));
    }
}
