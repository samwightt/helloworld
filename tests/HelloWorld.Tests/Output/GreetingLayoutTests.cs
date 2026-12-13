using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class GreetingLayoutTests
{
    [Fact]
    public void Classic_IsCommaSpaceAndBang()
    {
        Assert.Equal(", ", GreetingLayout.Classic.Separator);
        Assert.Equal("!", GreetingLayout.Classic.Terminator);
    }

    [Fact]
    public void Apply_JoinsSalutationAndRecipientWithSeparatorAndTerminator() =>
        Assert.Equal("Hi - Sam.", new GreetingLayout(" - ", ".").Apply(new Greeting(new Salutation("Hi"), new Recipient("Sam"))));

    [Fact]
    public void Apply_AllowsEmptyPunctuation() =>
        Assert.Equal("HiSam", new GreetingLayout("", "").Apply(new Greeting(new Salutation("Hi"), new Recipient("Sam"))));

    [Fact]
    public void Apply_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => GreetingLayout.Classic.Apply(null!));

    [Fact]
    public void Layouts_WithSamePunctuation_AreEqual() =>
        Assert.Equal(new GreetingLayout(", ", "!"), GreetingLayout.Classic);

    [Fact]
    public void Constructor_RejectsNullSeparator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(null!, "!"));

    [Fact]
    public void Constructor_RejectsNullTerminator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(", ", null!));
}
