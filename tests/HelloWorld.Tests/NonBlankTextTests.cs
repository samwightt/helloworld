namespace HelloWorld.Tests;

public class NonBlankTextTests
{
    [Fact]
    public void Constructor_StoresValue() =>
        Assert.Equal("hi", new NonBlankText("hi").Value);

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace() =>
        Assert.Equal("hi", new NonBlankText("  hi\t").Value);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankValue(string value) =>
        Assert.Throws<ArgumentException>(() => new NonBlankText(value));

    [Fact]
    public void Constructor_RejectsNullValue() =>
        Assert.Throws<ArgumentNullException>(() => new NonBlankText(null!));

    [Fact]
    public void NonBlankTexts_WithSameTrimmedValue_AreEqual() =>
        Assert.Equal(new NonBlankText("hi"), new NonBlankText(" hi "));

    [Fact]
    public void ToString_ReturnsValue() =>
        Assert.Equal("hi", new NonBlankText("hi").ToString());
}
