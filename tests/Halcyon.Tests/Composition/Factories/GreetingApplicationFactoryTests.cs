using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Composition.Factories;
using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Composition.Factories;

public class GreetingApplicationFactoryTests
{
    [Fact]
    public void Create_ProducesAnAppThatWritesHelloWorldToTheOutput()
    {
        var output = new StringWriter { NewLine = "\n" };

        new GreetingApplicationFactory(Greeting.HelloWorld, new TextGreetingWriter(new TextWriterLineSink(output))).Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenSource()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = new Salutation("Howdy").Greet(new Recipient("Sam"));

        new GreetingApplicationFactory(source, new TextGreetingWriter(new TextWriterLineSink(output), GreetingLayout.Classic)).Create().Run();

        Assert.Equal("Howdy, Sam!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = Salutation.Hello.Greet(Recipient.World);

        new GreetingApplicationFactory(source, new TextGreetingWriter(new TextWriterLineSink(output), new ShoutingFormatter())).Create().Run();

        Assert.Equal("HELLO WORLD\n", output.ToString());
    }

    private sealed class ShoutingFormatter : IGreetingFormatter
    {
        public string Format(Greeting greeting) => $"{greeting.Salutation} {greeting.Recipient}".ToUpperInvariant();
    }

    private static readonly Greeting AnySource = Salutation.Hello.Greet(Recipient.World);

    [Fact]
    public void Create_ReturnsAFreshAppEachTime()
    {
        var factory = new GreetingApplicationFactory(Greeting.HelloWorld, new TextGreetingWriter(new TextWriterLineSink(new StringWriter())));

        Assert.NotSame(factory.Create(), factory.Create());
    }

    private sealed class ListSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void Create_WritesToAnyLineSink()
    {
        var sink = new ListSink();

        new GreetingApplicationFactory(Greeting.HelloWorld, new TextGreetingWriter(sink)).Create().Run();

        Assert.Equal(["Hello, World!"], sink.Lines);
    }

    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    [Fact]
    public void Create_DeliversTheSourcesGreetingThroughTheGivenWriter()
    {
        var writer = new RecordingWriter();

        new GreetingApplicationFactory(AnySource, writer).Create().Run();

        Assert.Equal([AnySource], writer.Written);
    }

    [Fact]
    public void Constructor_RejectsNullSourceWithWriter() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(null!, new RecordingWriter()));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(AnySource, (IGreetingWriter)null!));

    [Fact]
    public void For_GreetsOnTheTerminalOutputOnly()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var code = GreetingApplicationFactory.For(Greeting.HelloWorld, Terminal.Over(output, error), GreetingLayout.Classic).Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void For_RejectsNullArguments()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => GreetingApplicationFactory.For(null!, terminal, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => GreetingApplicationFactory.For(Greeting.HelloWorld, null!, GreetingLayout.Classic));
    }

    [Fact]
    public void For_UsesTheGivenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };

        GreetingApplicationFactory.For(Greeting.HelloWorld, Terminal.Over(output, new StringWriter()), new GreetingLayout(" ~ ", "."))
            .Create().Run();

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void For_RejectsNullLayout() =>
        Assert.Throws<ArgumentNullException>(() =>
            GreetingApplicationFactory.For(Greeting.HelloWorld, Terminal.Over(new StringWriter(), new StringWriter()), null!));

    [Fact]
    public void Planned_CreatesApplicationsThatCarryOutThePlan()
    {
        var output = new StringWriter { NewLine = "\n" };
        var plan = Halcyon.Application.Delivery.Pipeline.Plans.DeliveryPlan.Silently(Greeting.HelloWorld, new TextGreetingWriter(new TextWriterLineSink(output)));

        var code = GreetingApplicationFactory.Planned(plan).Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Planned_EachCreatedApplicationDeliversAgain()
    {
        var output = new StringWriter { NewLine = "\n" };
        var factory = GreetingApplicationFactory.Planned(
            Halcyon.Application.Delivery.Pipeline.Plans.DeliveryPlan.Silently(Greeting.HelloWorld, new TextGreetingWriter(new TextWriterLineSink(output))));

        factory.Create().Run();
        factory.Create().Run();

        Assert.Equal("Hello, World!\nHello, World!\n", output.ToString());
    }

    [Fact]
    public void Planned_RejectsNullPlan() =>
        Assert.Throws<ArgumentNullException>(() => GreetingApplicationFactory.Planned(null!));
}
