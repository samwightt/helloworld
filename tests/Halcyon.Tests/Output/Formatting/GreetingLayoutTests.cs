using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class GreetingLayoutTests
{
    [Fact]
    public void Classic_IsCommaSpaceAndBang()
    {
        Assert.Equal(", ", GreetingLayout.Classic.Separator);
        Assert.Equal("!", GreetingLayout.Classic.Terminator);
    }

    [Fact]
    public void Format_JoinsSalutationAndRecipientWithSeparatorAndTerminator() =>
        Assert.Equal("Hi - Sam.", new GreetingLayout(" - ", ".").Format(new Greeting(new Salutation("Hi"), new Recipient("Sam"))));

    [Fact]
    public void Format_AllowsEmptyPunctuation() =>
        Assert.Equal("HiSam", new GreetingLayout("", "").Format(new Greeting(new Salutation("Hi"), new Recipient("Sam"))));

    [Fact]
    public void Format_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => GreetingLayout.Classic.Format(null!));

    [Fact]
    public void Layout_IsAGreetingFormatter() =>
        Assert.Equal("Howdy, Sam!", ((IGreetingFormatter)GreetingLayout.Classic).Format(new Greeting(new Salutation("Howdy"), new Recipient("Sam"))));

    [Fact]
    public void Layouts_WithSamePunctuation_AreEqual() =>
        Assert.Equal(new GreetingLayout(", ", "!"), GreetingLayout.Classic);

    [Fact]
    public void Constructor_RejectsNullSeparator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(null!, "!"));

    [Fact]
    public void Constructor_RejectsNullTerminator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(", ", null!));

    [Fact]
    public void ToPunctuation_CarriesTheSeparatorAndTerminator() =>
        Assert.Equal(new Punctuation(" ~ ", "."), new GreetingLayout(" ~ ", ".").ToPunctuation());

    [Fact]
    public void ToPunctuation_OfClassicIsCommaAndBang() =>
        Assert.Equal(new Punctuation(", ", "!"), GreetingLayout.Classic.ToPunctuation());

    [Fact]
    public void From_RoundTripsWithToPunctuation()
    {
        var punctuation = new Punctuation(" ~ ", ".");

        Assert.Equal(punctuation, GreetingLayout.From(punctuation).ToPunctuation());
        Assert.Equal(new GreetingLayout(" ~ ", "."), GreetingLayout.From(punctuation));
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => GreetingLayout.From(null!));

    [Fact]
    public void Render_ReturnsTheLaidOutGreetingAsGreetingText() =>
        Assert.Equal(new GreetingText("Hello ~ World."), new GreetingLayout(" ~ ", ".").Render(Greeting.HelloWorld));

    [Fact]
    public void Render_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => GreetingLayout.Classic.Render(null!));

    [Fact]
    public void Format_IsTheTextOfRender() =>
        Assert.Equal(GreetingLayout.Classic.Render(Greeting.HelloWorld).ToString(), GreetingLayout.Classic.Format(Greeting.HelloWorld));

    [Fact]
    public void ToPunctuation_ReturnsTheSameValueTheLayoutWasBuiltFrom()
    {
        var punctuation = new Punctuation(" ~ ", ".");

        Assert.Same(punctuation, GreetingLayout.From(punctuation).ToPunctuation());
    }

    [Fact]
    public void StringConstructor_AndFrom_ProduceEqualLayouts() =>
        Assert.Equal(new GreetingLayout(" ~ ", "."), GreetingLayout.From(new Punctuation(" ~ ", ".")));

    [Fact]
    public void SeparatorAndTerminator_ReadThroughToThePunctuation()
    {
        var layout = GreetingLayout.From(new Punctuation(" ~ ", "."));

        Assert.Equal(" ~ ", layout.Separator);
        Assert.Equal(".", layout.Terminator);
    }

    [Fact]
    public void NullArguments_AreNamed()
    {
        var punctuation = Assert.Throws<ArgumentNullException>(() => GreetingLayout.From(null!));
        var greeting = Assert.Throws<ArgumentNullException>(() => GreetingLayout.Classic.Render(null!));

        Assert.Contains("cannot be made without punctuation", punctuation.Message);
        Assert.Contains("has no greeting to lay out", greeting.Message);
    }
}
