using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Application;

public class GreetingAppTests
{
    private sealed class FakeGreeter : IGreeter
    {
        public Recipient? LastRecipient { get; private set; }

        public Greeting Greet(Recipient recipient)
        {
            LastRecipient = recipient;
            return new Greeting(new Salutation("Fake"), recipient);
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

        new GreetingApp(greeter, writer, sam).Run();

        Assert.Equal(sam, greeter.LastRecipient);
        Assert.Equal([new Greeting(new Salutation("Fake"), sam)], writer.Greetings);
    }

    [Fact]
    public void Run_WithRealCollaborators_PrintsHelloWorld()
    {
        var writer = new RecordingWriter();

        new GreetingApp(new Greeter(), writer, Recipient.World).Run();

        Assert.Equal([new Greeting(Salutation.Hello, Recipient.World)], writer.Greetings);
    }

    [Fact]
    public void Run_WithCustomRecipient_PrintsThatGreeting()
    {
        var writer = new RecordingWriter();

        new GreetingApp(new Greeter(), writer, new Recipient("Ada")).Run();

        Assert.Equal([new Greeting(Salutation.Hello, new Recipient("Ada"))], writer.Greetings);
    }

    [Fact]
    public void Run_CanBeInvokedThroughIApplication()
    {
        var writer = new RecordingWriter();
        IApplication app = new GreetingApp(new Greeter(), writer, Recipient.World);

        app.Run();

        Assert.Equal([new Greeting(Salutation.Hello, Recipient.World)], writer.Greetings);
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() =>
            new GreetingApp(null!, new RecordingWriter(), Recipient.World));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() =>
            new GreetingApp(new FakeGreeter(), null!, Recipient.World));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() =>
            new GreetingApp(new FakeGreeter(), new RecordingWriter(), null!));
}
