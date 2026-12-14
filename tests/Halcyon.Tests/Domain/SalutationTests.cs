using Halcyon.Domain;

namespace Halcyon.Tests.Domain;

public class SalutationTests
{
    [Fact]
    public void Constructor_StoresAndTrimsText() =>
        Assert.Equal("Howdy", new Salutation("  Howdy ").ToString());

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
        Assert.Equal("Hello", Salutation.Hello.ToString());

    [Fact]
    public void Greet_FormatsSalutationAndRecipient() =>
        Assert.Equal(new Greeting(new Salutation("Howdy"), new Recipient("Sam")), new Salutation("Howdy").Greet(new Recipient("Sam")));

    [Theory]
    [InlineData("Sam")]
    [InlineData("C#")]
    public void Greet_GreetsGivenRecipient(string name) =>
        Assert.Equal(new Greeting(Salutation.Hello, new Recipient(name)), Salutation.Hello.Greet(new Recipient(name)));

    [Fact]
    public void Salutation_IsAnIGreeter() =>
        Assert.Equal(new Greeting(Salutation.Hello, Recipient.World), ((IGreeter)Salutation.Hello).Greet(Recipient.World));

    [Fact]
    public void Greet_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => Salutation.Hello.Greet(null!));

    [Fact]
    public void Salutations_WithSameText_AreEqual() =>
        Assert.Equal(new Salutation("Hi"), new Salutation(" Hi"));

    [Fact]
    public void ToString_ReturnsText() =>
        Assert.Equal("Hi", new Salutation("Hi").ToString());

    [Fact]
    public void Greet_NamesTheSalutationWhenThereIsNoRecipient()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Salutation.Hello.Greet(null!));

        Assert.Equal("recipient", failure.ParamName);
        Assert.Contains("The salutation \"Hello\" has no one to greet.", failure.Message);
    }
}
