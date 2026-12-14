using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain;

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
    public void Render_PlacesThePunctuationAroundTheParts(string separator, string terminator, string expected) =>
        Assert.Equal(expected, Greeting.HelloWorld.Render(new Punctuation(separator, terminator)).ToString());

    [Fact]
    public void Render_RejectsNullPunctuation() =>
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Render(null!));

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

    [Fact]
    public void IsSameAs_IsTrueForTheSameSalutationAndRecipient() =>
        Assert.True(Greeting.HelloWorld.IsSameAs(Greeting.Of(new Salutation("Hello"), new Recipient("World"))));

    [Fact]
    public void IsSameAs_IsFalseWhenEitherPartDiffers()
    {
        Assert.False(Greeting.HelloWorld.IsSameAs(Greeting.Of(new Salutation("Goodbye"), Recipient.World)));
        Assert.False(Greeting.HelloWorld.IsSameAs(Greeting.Of(Salutation.Hello, new Recipient("Moon"))));
    }

    [Fact]
    public void IsSameAs_IsSymmetric()
    {
        var other = Greeting.Of(new Salutation("Hi"), Recipient.World);

        Assert.Equal(Greeting.HelloWorld.IsSameAs(other), other.IsSameAs(Greeting.HelloWorld));
    }

    [Fact]
    public void IsSameAs_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.IsSameAs(null!));

    [Fact]
    public void ToLineParts_IsTheSalutationThenTheRecipient()
    {
        var parts = Greeting.Of(new Salutation("Hi"), new Recipient("Bob")).ToLineParts();

        Assert.Equal("Hi", parts.First);
        Assert.Equal("Bob", parts.Second);
    }

    [Fact]
    public void Describe_QuotesTheWordingOnOneLine() =>
        Assert.Equal("\"Howdy Sam\"", new Greeting(Howdy, Sam).Describe());

    [Fact]
    public void Describe_CutsALongWordingInsideTheQuotes()
    {
        var long80 = new Greeting(new Salutation(new string('s', 100)), new Recipient(new string('r', 100)));

        var described = long80.Describe();

        Assert.StartsWith("\"sss", described);
        Assert.EndsWith("…\"", described);
        Assert.Equal(Greeting.LongestWording + 2, new System.Globalization.StringInfo(described).LengthInTextElements);
    }

    [Fact]
    public void NullArguments_NameTheGreetingAndWhatWasMissing()
    {
        var same = Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.IsSameAs(null!));
        var render = Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Render(null!));

        Assert.Equal("other", same.ParamName);
        Assert.Contains("to compare \"Hello World\" with", same.Message);
        Assert.Equal("punctuation", render.ParamName);
        Assert.Contains("\"Hello World\" cannot be rendered without punctuation", render.Message);
    }
}
