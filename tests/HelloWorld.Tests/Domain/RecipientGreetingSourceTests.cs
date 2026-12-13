using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class RecipientGreetingSourceTests
{
    [Fact]
    public void Next_GreetsTheFixedRecipientWithTheGreeter() =>
        Assert.Equal(
            new Greeting(new Salutation("Howdy"), new Recipient("Sam")),
            new RecipientGreetingSource(new Greeter(new Salutation("Howdy")), new Recipient("Sam")).Next());

    [Fact]
    public void Next_CanBeCalledRepeatedly()
    {
        var source = new RecipientGreetingSource(new Greeter(), Recipient.World);

        Assert.Equal(source.Next(), source.Next());
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() => new RecipientGreetingSource(null!, Recipient.World));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new RecipientGreetingSource(new Greeter(), null!));
}
