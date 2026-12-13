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
    public void Run_GreetsTheGivenRecipientAndWritesTheGreeting()
    {
        var greeter = new FakeGreeter();
        var writer = new RecordingWriter();
        var sam = new Recipient("Sam");

        new HelloWorldApp(greeter, writer, sam).Run();

        Assert.Equal(sam, greeter.LastRecipient);
        Assert.Equal([new Greeting("fake greeting")], writer.Greetings);
    }

    [Fact]
    public void Run_WithRealCollaborators_PrintsHelloWorld()
    {
        var writer = new RecordingWriter();

        new HelloWorldApp(new Greeter(), writer, Recipient.World).Run();

        Assert.Equal([new Greeting("Hello, World!")], writer.Greetings);
    }

    [Fact]
    public void Run_WithCustomRecipient_PrintsThatGreeting()
    {
        var writer = new RecordingWriter();

        new HelloWorldApp(new Greeter(), writer, new Recipient("Ada")).Run();

        Assert.Equal([new Greeting("Hello, Ada!")], writer.Greetings);
    }

    [Fact]
    public void Run_CanBeInvokedThroughIApplication()
    {
        var writer = new RecordingWriter();
        IApplication app = new HelloWorldApp(new Greeter(), writer, Recipient.World);

        app.Run();

        Assert.Equal([new Greeting("Hello, World!")], writer.Greetings);
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() =>
            new HelloWorldApp(null!, new RecordingWriter(), Recipient.World));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() =>
            new HelloWorldApp(new FakeGreeter(), null!, Recipient.World));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() =>
            new HelloWorldApp(new FakeGreeter(), new RecordingWriter(), null!));
}
