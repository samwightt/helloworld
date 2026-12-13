namespace HelloWorld.Tests;

public class HelloWorldAppTests
{
    private sealed class FakeGreeter : IGreeter
    {
        public Recipient? LastRecipient { get; private set; }

        public Greeting Greet(Recipient recipient)
        {
            LastRecipient = recipient;
            return new Greeting("fake greeting");
        }
    }

    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Greetings { get; } = [];

        public void Write(Greeting greeting) => Greetings.Add(greeting);
    }

    [Fact]
    public void Run_GreetsTheWorldAndWritesTheGreeting()
    {
        var greeter = new FakeGreeter();
        var writer = new RecordingWriter();

        new HelloWorldApp(greeter, writer).Run();

        Assert.Equal(Recipient.World, greeter.LastRecipient);
        Assert.Equal([new Greeting("fake greeting")], writer.Greetings);
    }

    [Fact]
    public void Run_WithRealCollaborators_PrintsHelloWorld()
    {
        var writer = new RecordingWriter();

        new HelloWorldApp(new Greeter(), writer).Run();

        Assert.Equal([new Greeting("Hello, World!")], writer.Greetings);
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() => new HelloWorldApp(null!, new RecordingWriter()));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new HelloWorldApp(new FakeGreeter(), null!));
}
