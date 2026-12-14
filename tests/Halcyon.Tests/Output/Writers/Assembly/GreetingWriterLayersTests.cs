using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;

namespace Halcyon.Tests.Output.Writers.Assembly;

public class GreetingWriterLayersTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class ReenteringWriter : IGreetingWriter
    {
        public IGreetingWriter? Outer { get; set; }

        public void Write(Greeting greeting) => Outer!.Write(greeting);
    }

    [Fact]
    public void Destinations_DeliversToTheWrappedWriter()
    {
        var text = new RecordingWriter();

        GreetingWriterLayers.Destinations.Wrap(text).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], text.Written);
    }

    [Fact]
    public void NonReentrant_RefusesAGreetingWrittenWhileDelivering()
    {
        var inner = new ReenteringWriter();
        var layered = GreetingWriterLayers.NonReentrant.Wrap(inner);
        inner.Outer = layered;

        Assert.Throws<InvalidOperationException>(() => layered.Write(Greeting.HelloWorld));
    }

    [Fact]
    public void Synchronized_SerialisesConcurrentWriters()
    {
        var text = new RecordingWriter();
        var layered = GreetingWriterLayers.Synchronized.Wrap(text);

        Parallel.For(0, 200, _ => layered.Write(Greeting.HelloWorld));

        Assert.Equal(200, text.Written.Count);
    }

    [Fact]
    public void EveryLayer_RejectsANullWriter()
    {
        IGreetingWriterLayer[] layers = [GreetingWriterLayers.Destinations, GreetingWriterLayers.NonReentrant, GreetingWriterLayers.Synchronized];

        Assert.All(layers, layer => Assert.Throws<ArgumentNullException>(() => layer.Wrap(null!)));
    }

    [Fact]
    public void Layers_ComposedInStackOrder_DeliverThroughEveryLayer()
    {
        var text = new RecordingWriter();

        var writer = GreetingWriterLayers.Synchronized.Wrap(
            GreetingWriterLayers.NonReentrant.Wrap(GreetingWriterLayers.Destinations.Wrap(text)));
        writer.Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], text.Written);
    }

    [Fact]
    public void Guarded_NamesItselfWhenThereIsNoWriterToWrap()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GreetingWriterLayers.Guarded.Wrap(null!));

        Assert.Contains("GuardedLayer has no writer to wrap.", failure.Message);
    }
}
