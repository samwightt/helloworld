using Halcyon.Domain.Text;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class PunctuationTests
{
    [Fact]
    public void Constructor_KeepsBothPieces()
    {
        var punctuation = new Punctuation(", ", "!");

        Assert.Equal(", ", punctuation.Separator);
        Assert.Equal("!", punctuation.Terminator);
    }

    [Fact]
    public void Constructor_AllowsEmptyPieces() =>
        Assert.Equal("", new Punctuation("", "").Separator);

    [Fact]
    public void Constructor_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new Punctuation(null!, "!"));
        Assert.Throws<ArgumentNullException>(() => new Punctuation(", ", null!));
    }

    [Fact]
    public void Punctuation_ComparesByValue() =>
        Assert.Equal(new Punctuation("a", "b"), new Punctuation("a", "b"));

    [Theory]
    [InlineData(", ", "!", "Hello", "World", "Hello, World!")]
    [InlineData("", "", "a", "b", "ab")]
    [InlineData(" - ", ".", "x", "y", "x - y.")]
    public void Apply_PlacesTheSeparatorBetweenAndTheTerminatorAfter(string separator, string terminator, string first, string second, string expected) =>
        Assert.Equal(expected, new Punctuation(separator, terminator).Apply(first, second));

    [Fact]
    public void Apply_RejectsNullPieces()
    {
        var punctuation = new Punctuation(", ", "!");

        Assert.Throws<ArgumentNullException>(() => punctuation.Apply(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => punctuation.Apply("a", null!));
    }

    [Fact]
    public void Standard_IsACommaAndAnExclamationMark()
    {
        var standard = Punctuation.Standard();

        Assert.Equal(", ", standard.Separator);
        Assert.Equal("!", standard.Terminator);
        Assert.Equal("Hello, World!", standard.Apply("Hello", "World"));
    }

    [Fact]
    public void Standard_ComparesEqualToTheSamePunctuationBuiltByHand() =>
        Assert.Equal(new Punctuation(", ", "!"), Punctuation.Standard());

    [Fact]
    public void Apply_JoinsTypedDomainValuesTheSameWayAsText() =>
        Assert.Equal("Hello, World!", Punctuation.Standard().Apply(Salutation.Hello, Recipient.World));

    [Fact]
    public void Apply_TypedUsesTheCustomPunctuation() =>
        Assert.Equal("Howdy ~ Pat.", new Punctuation(" ~ ", ".").Apply(new Salutation("Howdy"), new Recipient("Pat")));

    [Fact]
    public void Apply_TypedRejectsNullValues()
    {
        var punctuation = Punctuation.Standard();

        Assert.Throws<ArgumentNullException>(() => punctuation.Apply((NonBlankValue)null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => punctuation.Apply(Salutation.Hello, (NonBlankValue)null!));
    }

    [Fact]
    public void Render_ReturnsTheJoinedLineAsGreetingText() =>
        Assert.Equal(new GreetingText("Hello ~ World."), new Punctuation(" ~ ", ".").Render(Salutation.Hello, Recipient.World));

    [Fact]
    public void Render_RejectsNullValues()
    {
        var punctuation = Punctuation.Standard();

        Assert.Throws<ArgumentNullException>(() => punctuation.Render(null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => punctuation.Render(Salutation.Hello, null!));
    }

    [Fact]
    public void LineFor_FramesAGreetingWithThePunctuation() =>
        Assert.Equal("Hello; World.", new Punctuation("; ", ".").LineFor(Greeting.HelloWorld).Text);

    [Fact]
    public void Render_OfAGreeting_IsItsPunctuatedText() =>
        Assert.Equal("Hello; World.", new Punctuation("; ", ".").Render(Greeting.HelloWorld).ToString());

    [Fact]
    public void Render_OfANullGreeting_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Punctuation.Standard().Render((Greeting)null!));
}
