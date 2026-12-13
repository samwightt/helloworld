using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class SalutationTests
{
    [Fact]
    public void Constructor_StoresAndTrimsText() =>
        Assert.Equal("Howdy", new Salutation("  Howdy ").Text);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankText(string text) =>
        Assert.Throws<ArgumentException>(() => new Salutation(text));

    [Fact]
    public void Constructor_RejectsNullText() =>
        Assert.Throws<ArgumentNullException>(() => new Salutation(null!));

    [Fact]
    public void Hello_IsHello() =>
        Assert.Equal("Hello", Salutation.Hello.Text);

    [Fact]
    public void AddressTo_FormatsSalutationAndRecipient() =>
        Assert.Equal(new Greeting(new Salutation("Howdy"), new Recipient("Sam")), new Salutation("Howdy").AddressTo(new Recipient("Sam")));

    [Fact]
    public void AddressTo_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => Salutation.Hello.AddressTo(null!));

    [Fact]
    public void Salutations_WithSameText_AreEqual() =>
        Assert.Equal(new Salutation("Hi"), new Salutation(" Hi"));

    [Fact]
    public void ToString_ReturnsText() =>
        Assert.Equal("Hi", new Salutation("Hi").ToString());
}
