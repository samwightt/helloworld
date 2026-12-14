using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class PersonalGreetingFormatterTests
{
    private static Greeting For(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    private static IGreetingFormatter Template(string text)
    {
        Assert.True(TemplateGreetingFormatter.TryParse(text, out var formatter, out _));
        return formatter!;
    }

    [Fact]
    public void Format_UsesAPersonsOwnFormatterAndTheFallbackForEveryoneElse()
    {
        var formatter = new PersonalGreetingFormatter(GreetingLayout.Classic, [KeyValuePair.Create("Ada", Template("Welcome back, {name}!"))]);
        Assert.Equal("Welcome back, ADA!", formatter.Format(For("ADA")));
        Assert.Equal("Hello, Grace!", formatter.Format(For("Grace")));
    }

    [Fact]
    public void Format_WhenSeveralEntriesMatch_TheLaterOneWins()
    {
        var formatter = new PersonalGreetingFormatter(GreetingLayout.Classic, [KeyValuePair.Create("A*", Template("one {name}")), KeyValuePair.Create("Ada", Template("two {name}"))]);
        Assert.Equal("two Ada", formatter.Format(For("Ada")));
        Assert.Equal("one Al", formatter.Format(For("Al")));
    }

    [Fact]
    public void Members_RejectNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new PersonalGreetingFormatter(null!, []));
        Assert.Throws<ArgumentNullException>(() => new PersonalGreetingFormatter(GreetingLayout.Classic, null!));
        Assert.Throws<ArgumentNullException>(() => new PersonalGreetingFormatter(GreetingLayout.Classic, []).Format(null!));
    }
}
