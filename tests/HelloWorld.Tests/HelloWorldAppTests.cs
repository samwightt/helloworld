namespace HelloWorld.Tests;

public class HelloWorldAppTests
{
    private sealed class FakeGreeter : IGreeter
    {
        public Recipient? LastRecipient { get; private set; }

        public string Greet(Recipient recipient)
        {
            LastRecipient = recipient;
            return "fake greeting";
        }
    }

    private sealed class RecordingWriter : IMessageWriter
    {
        public List<string> Messages { get; } = [];

        public void Write(string message) => Messages.Add(message);
    }

    [Fact]
    public void Run_GreetsTheWorldAndWritesTheGreeting()
    {
        var greeter = new FakeGreeter();
        var writer = new RecordingWriter();

        new HelloWorldApp(greeter, writer).Run();

        Assert.Equal(Recipient.World, greeter.LastRecipient);
        Assert.Equal(["fake greeting"], writer.Messages);
    }

    [Fact]
    public void Run_WithRealCollaborators_PrintsHelloWorld()
    {
        var writer = new RecordingWriter();

        new HelloWorldApp(new Greeter(), writer).Run();

        Assert.Equal(["Hello, World!"], writer.Messages);
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() => new HelloWorldApp(null!, new RecordingWriter()));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new HelloWorldApp(new FakeGreeter(), null!));
}
