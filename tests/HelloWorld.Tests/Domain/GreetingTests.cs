using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class GreetingTests
{
    private static readonly Salutation Howdy = new("Howdy");
    private static readonly Recipient Sam = new("Sam");

    [Fact]
    public void Constructor_ExposesItsParts()
    {
        var greeting = new Greeting(Howdy, Sam);

        Assert.Equal(Howdy, greeting.Salutation);
        Assert.Equal(Sam, greeting.Recipient);
    }

    [Fact]
    public void Constructor_RejectsNullSalutation() =>
        Assert.Throws<ArgumentNullException>(() => new Greeting(null!, Sam));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeting(Howdy, null!));

    [Fact]
    public void Greetings_WithSamePartsAreEqual() =>
        Assert.Equal(new Greeting(Howdy, Sam), new Greeting(new Salutation("Howdy"), new Recipient("Sam")));

    [Fact]
    public void Greetings_WithDifferentPartsAreNotEqual() =>
        Assert.NotEqual(new Greeting(Howdy, Sam), new Greeting(Howdy, Recipient.World));

    [Fact]
    public void Next_SuppliesTheGreetingItself()
    {
        var greeting = new Greeting(Howdy, Sam);

        Assert.Same(greeting, ((IGreetingSource)greeting).Next());
        Assert.Same(greeting, greeting.Next());
    }

    [Fact]
    public void Next_CanBeCalledRepeatedly()
    {
        var greeting = Salutation.Hello.Greet(Recipient.World);

        Assert.Equal(greeting.Next(), greeting.Next());
    }

    [Fact]
    public void HelloWorld_IsHelloAddressedToWorld() =>
        Assert.Equal(new Greeting(Salutation.Hello, Recipient.World), Greeting.HelloWorld);

    [Theory]
    [InlineData(", ", "!", "Hello, World!")]
    [InlineData(" ~ ", ".", "Hello ~ World.")]
    [InlineData("", "", "HelloWorld")]
    public void Join_PlacesThePunctuationAroundTheParts(string separator, string terminator, string expected) =>
        Assert.Equal(expected, Greeting.HelloWorld.Join(separator, terminator));

    [Fact]
    public void Join_RejectsNullPunctuation()
    {
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Join(null!, "!"));
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Join(", ", null!));
    }

    [Fact]
    public void Join_WithPunctuationUsesItsSeparatorAndTerminator() =>
        Assert.Equal("Hello ~ World.", Greeting.HelloWorld.Join(new Punctuation(" ~ ", ".")));

    [Fact]
    public void Join_RejectsNullPunctuationObject() =>
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Join((Punctuation)null!));

    [Fact]
    public void Of_PairsTheSalutationWithTheRecipient()
    {
        var greeting = Greeting.Of(new Salutation("Hi"), new Recipient("Sam"));

        Assert.Equal(new Salutation("Hi"), greeting.Salutation);
        Assert.Equal(new Recipient("Sam"), greeting.Recipient);
        Assert.Equal(new Greeting(new Salutation("Hi"), new Recipient("Sam")), greeting);
    }

    [Fact]
    public void Of_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => Greeting.Of(null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => Greeting.Of(Salutation.Hello, null!));
    }

    [Fact]
    public void ToSource_SuppliesThisGreetingEveryTime()
    {
        var greeting = Greeting.Of(new Salutation("Hi"), new Recipient("Sam"));
        var source = greeting.ToSource();

        Assert.Same(greeting, source.Next());
        Assert.Same(greeting, source.Next());
    }

    [Fact]
    public void ToSource_IsADistinctObjectFromTheGreeting() =>
        Assert.NotSame(Greeting.HelloWorld, Greeting.HelloWorld.ToSource());
}
