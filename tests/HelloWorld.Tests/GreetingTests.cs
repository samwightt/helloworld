namespace HelloWorld.Tests;

public class GreetingTests
{
    [Fact]
    public void Constructor_StoresText() =>
        Assert.Equal("Hello, World!", new Greeting("Hello, World!").Text);

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace() =>
        Assert.Equal("Hi", new Greeting("  Hi ").Text);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankText(string text) =>
        Assert.Throws<ArgumentException>(() => new Greeting(text));

    [Fact]
    public void Constructor_RejectsNullText() =>
        Assert.Throws<ArgumentNullException>(() => new Greeting(null!));

    [Fact]
    public void Greetings_WithSameText_AreEqual() =>
        Assert.Equal(new Greeting("Hi"), new Greeting("Hi"));

    [Fact]
    public void ToString_ReturnsText() =>
        Assert.Equal("Hi", new Greeting("Hi").ToString());
}
