using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class WrittenGreetingTests
{
    private sealed class Recording : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class Failing : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new IOException("closed");
    }

    [Fact]
    public void By_WritesTheGreetingAndRecordsIt()
    {
        var writer = new Recording();

        var written = WrittenGreeting.By(writer, Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(Greeting.HelloWorld, written.Greeting);
    }

    [Fact]
    public void By_PropagatesAWriterFailure() =>
        Assert.Throws<IOException>(() => WrittenGreeting.By(new Failing(), Greeting.HelloWorld));

    [Fact]
    public void By_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => WrittenGreeting.By(null!, Greeting.HelloWorld));
        Assert.Throws<ArgumentNullException>(() => WrittenGreeting.By(new Recording(), null!));
    }

    [Fact]
    public void ToReceipt_IsForTheWrittenGreeting() =>
        Assert.True(WrittenGreeting.By(new Recording(), Greeting.HelloWorld).ToReceipt().IsFor(Greeting.HelloWorld));
}
