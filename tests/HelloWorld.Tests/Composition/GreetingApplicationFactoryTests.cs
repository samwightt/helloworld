using HelloWorld.Composition;
using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

public class GreetingApplicationFactoryTests
{
    [Fact]
    public void Create_ProducesAnAppThatWritesHelloWorldToTheOutput()
    {
        var output = new StringWriter { NewLine = "\n" };

        new GreetingApplicationFactory(new TextWriterLineSink(output)).Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenSource()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = new Salutation("Howdy").Greet(new Recipient("Sam"));

        new GreetingApplicationFactory(new TextWriterLineSink(output), source, GreetingLayout.Classic).Create().Run();

        Assert.Equal("Howdy, Sam!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = Salutation.Hello.Greet(Recipient.World);

        new GreetingApplicationFactory(new TextWriterLineSink(output), source, new ShoutingFormatter()).Create().Run();

        Assert.Equal("HELLO WORLD\n", output.ToString());
    }

    private sealed class ShoutingFormatter : IGreetingFormatter
    {
        public string Format(Greeting greeting) => $"{greeting.Salutation} {greeting.Recipient}".ToUpperInvariant();
    }

    private static readonly Greeting AnySource = Salutation.Hello.Greet(Recipient.World);

    [Fact]
    public void Constructor_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(new TextWriterLineSink(new StringWriter()), null!, GreetingLayout.Classic));

    [Fact]
    public void Constructor_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(new TextWriterLineSink(new StringWriter()), AnySource, null!));

    [Fact]
    public void Create_ReturnsAFreshAppEachTime()
    {
        var factory = new GreetingApplicationFactory(new TextWriterLineSink(new StringWriter()));

        Assert.NotSame(factory.Create(), factory.Create());
    }

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(null!));

    private sealed class ListSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void Create_WritesToAnyLineSink()
    {
        var sink = new ListSink();

        new GreetingApplicationFactory(sink).Create().Run();

        Assert.Equal(["Hello, World!"], sink.Lines);
    }

    [Fact]
    public void Constructor_RejectsNullSink() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApplicationFactory(null!));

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
}
