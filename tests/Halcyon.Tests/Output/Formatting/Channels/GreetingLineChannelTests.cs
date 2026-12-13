using Halcyon.Output.Formatting.Channels;
using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Formatting.Channels;

public class GreetingLineChannelTests
{
    [Fact]
    public void Deliver_WritesTheLaidOutGreetingAsOneLine()
    {
        var output = new StringWriter();

        GreetingLineChannel.Over(TextWriterLineSink.Over(output), new GreetingLayout(" ~ ", ".")).Deliver(Greeting.HelloWorld);

        Assert.Equal($"Hello ~ World.{Environment.NewLine}", output.ToString());
    }

    [Fact]
    public void Classic_LaysGreetingsOutAsHelloWorld()
    {
        var output = new StringWriter();

        GreetingLineChannel.Classic(TextWriterLineSink.Over(output)).Deliver(Greeting.HelloWorld);

        Assert.Equal($"Hello, World!{Environment.NewLine}", output.ToString());
    }

    [Fact]
    public void Deliver_RejectsNullGreetingAndWritesNothing()
    {
        var output = new StringWriter();
        var channel = GreetingLineChannel.Classic(TextWriterLineSink.Over(output));

        Assert.Throws<ArgumentNullException>(() => channel.Deliver(null!));
        Assert.Equal(string.Empty, output.ToString());
    }

    [Fact]
    public void Factories_RejectNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingLineChannel.Classic(null!));
        Assert.Throws<ArgumentNullException>(() => GreetingLineChannel.Over(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => GreetingLineChannel.Over(TextWriterLineSink.Over(new StringWriter()), null!));
    }
}
