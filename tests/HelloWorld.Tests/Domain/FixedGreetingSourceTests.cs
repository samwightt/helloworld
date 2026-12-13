using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class FixedGreetingSourceTests
{
    [Fact]
    public void Next_AlwaysSuppliesTheGivenGreeting()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));
        var source = FixedGreetingSource.Of(greeting);

        Assert.Same(greeting, source.Next());
        Assert.Same(greeting, source.Next());
    }

    [Fact]
    public void Of_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => FixedGreetingSource.Of(null!));

    [Fact]
    public void IsAGreetingSource() =>
        Assert.IsAssignableFrom<IGreetingSource>(FixedGreetingSource.Of(Greeting.HelloWorld));
}
