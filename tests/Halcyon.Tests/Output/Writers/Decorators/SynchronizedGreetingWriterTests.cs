using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Tests.Output.Writers.Decorators;

public class SynchronizedGreetingWriterTests
{
    private sealed class Recording : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class Failing : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new InvalidOperationException("down");
    }

    private sealed class OverlapDetecting : IGreetingWriter
    {
        private int _inside;

        public bool Overlapped { get; private set; }

        public void Write(Greeting greeting)
        {
            if (Interlocked.Increment(ref _inside) > 1)
            {
                Overlapped = true;
            }

            Thread.SpinWait(200);
            Interlocked.Decrement(ref _inside);
        }
    }

    [Fact]
    public void Write_DeliversTheGreetingToTheWrappedWriter()
    {
        var inner = new Recording();

        SynchronizedGreetingWriter.Over(inner).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], inner.Written);
    }

    [Fact]
    public void Write_RejectsNullWithoutWriting()
    {
        var inner = new Recording();

        Assert.Throws<ArgumentNullException>(() => SynchronizedGreetingWriter.Over(inner).Write(null!));
        Assert.Empty(inner.Written);
    }

    [Fact]
    public void Write_ReleasesTheGateWhenTheWrappedWriterFails()
    {
        var writer = SynchronizedGreetingWriter.Over(new Failing());
        Assert.Throws<InvalidOperationException>(() => writer.Write(Greeting.HelloWorld));

        var thread = new Thread(() => Assert.Throws<InvalidOperationException>(() => writer.Write(Greeting.HelloWorld)));
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public void Write_NeverLetsTwoDeliveriesOverlap()
    {
        var inner = new OverlapDetecting();
        var writer = SynchronizedGreetingWriter.Over(inner);

        Parallel.For(0, 200, _ => writer.Write(Greeting.HelloWorld));

        Assert.False(inner.Overlapped);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedGreetingWriter.Over(null!));

    [Fact]
    public void IsAGreetingWriterDecorator() =>
        Assert.IsAssignableFrom<GreetingWriterDecorator>(SynchronizedGreetingWriter.Over(new Recording()));
}
