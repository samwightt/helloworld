using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain;

public class GreetingTextTests
{
    [Fact]
    public void ToString_ReturnsTheTrimmedText() =>
        Assert.Equal("Hello, World!", new GreetingText("  Hello, World!  ").ToString());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankText(string text) =>
        Assert.Throws<ArgumentException>(() => new GreetingText(text));

    [Fact]
    public void Constructor_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingText(null!));

    [Fact]
    public void Texts_CompareByValue() =>
        Assert.Equal(new GreetingText("a"), new GreetingText("a"));

    [Fact]
    public void Greeting_RendersToGreetingText() =>
        Assert.Equal(new GreetingText("Hello, World!"), Greeting.HelloWorld.Render(new Punctuation(", ", "!")));

    [Fact]
    public void Render_RejectsNullPunctuation() =>
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Render(null!));

    [Fact]
    public void Of_BuildsTheSameValueAsTheConstructor() =>
        Assert.Equal(new GreetingText("Hello, World!"), GreetingText.Of(" Hello, World! "));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Of_RejectsBlankText(string blank) =>
        Assert.Throws<ArgumentException>(() => GreetingText.Of(blank));

    [Fact]
    public void Of_RejectsNull() => Assert.Throws<ArgumentNullException>(() => GreetingText.Of(null!));
}
