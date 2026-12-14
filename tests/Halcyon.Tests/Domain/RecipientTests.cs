using Halcyon.Domain;

namespace Halcyon.Tests.Domain;

public class RecipientTests
{
    [Fact]
    public void Constructor_StoresName() =>
        Assert.Equal("Sam", new Recipient("Sam").ToString());

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace() =>
        Assert.Equal("Sam", new Recipient("  Sam ").ToString());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankName(string name) =>
        Assert.Throws<ArgumentException>(() => new Recipient(name));

    [Fact]
    public void Constructor_RejectsNullName() =>
        Assert.Throws<ArgumentNullException>(() => new Recipient(null!));

    [Fact]
    public void World_IsNamedWorld() =>
        Assert.Equal("World", Recipient.World.ToString());

    [Fact]
    public void Recipients_WithSameName_AreEqual() =>
        Assert.Equal(new Recipient("Sam"), new Recipient(" Sam"));

    [Fact]
    public void ToString_ReturnsName() =>
        Assert.Equal("Sam", new Recipient("Sam").ToString());

    private sealed class SpyGreeter : IGreeter
    {
        public Recipient? Received { get; private set; }

        public Greeting Greet(Recipient recipient)
        {
            Received = recipient;
            return Greeting.HelloWorld;
        }
    }

    [Fact]
    public void GreetedBy_PassesThisRecipientToTheGreeterAndReturnsItsGreeting()
    {
        var spy = new SpyGreeter();
        var sam = new Recipient("Sam");

        var greeting = sam.GreetedBy(spy);

        Assert.Same(sam, spy.Received);
        Assert.Same(Greeting.HelloWorld, greeting);
    }

    [Fact]
    public void GreetedBy_WithASalutationAddressesTheRecipient() =>
        Assert.Equal(Salutation.Hello.Greet(new Recipient("Sam")), new Recipient("Sam").GreetedBy(Salutation.Hello));

    [Fact]
    public void GreetedBy_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() => Recipient.World.GreetedBy(null!));
 
    [Fact]
    public void Constructor_RejectingBlankName_SaysWhichValueAndWhatWasGiven()
    {
        var failure = Assert.Throws<ArgumentException>(() => new Recipient("   "));

        Assert.StartsWith("A Recipient cannot be made from \"\": ", failure.Message);
        Assert.IsAssignableFrom<ArgumentException>(failure.InnerException);
    }

    [Fact]
    public void Constructor_RejectingLongName_SaysHowLongItWasAndCutsTheQuote()
    {
        var failure = Assert.Throws<ArgumentException>(() => new Recipient(new string('x', 5000)));

        Assert.Contains("(5000 characters)", failure.Message);
        Assert.DoesNotContain(new string('x', 40), failure.Message);
    }

    [Fact]
    public void Constructor_RejectingNullName_SaysTheValueNeedsText()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new Recipient(null!));

        Assert.Equal("value", failure.ParamName);
        Assert.StartsWith("A Recipient needs some text.", failure.Message);
    }

    private sealed class SilentGreeter : IGreeter
    {
        public Greeting Greet(Recipient recipient) => null!;
    }

    [Fact]
    public void GreetedBy_NamesTheRecipientWhenThereIsNoGreeter()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Recipient.World.GreetedBy(null!));

        Assert.Equal("greeter", failure.ParamName);
        Assert.Contains("No greeter was given to greet \"World\"", failure.Message);
    }

    [Fact]
    public void GreetedBy_NamesTheGreeterThatProducedNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Recipient.World.GreetedBy(new SilentGreeter()));

        Assert.Equal("SilentGreeter produced no greeting for \"World\".", failure.Message);
    }
}
