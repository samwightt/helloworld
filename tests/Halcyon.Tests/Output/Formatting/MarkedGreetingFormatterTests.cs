using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class MarkedGreetingFormatterTests
{
    private static Greeting Of(string recipient) => Greeting.Of(new Salutation("Hello"), new Recipient(recipient));

    private static MarkedGreetingFormatter Marking(params (string Name, string Mark)[] marks) =>
        new(GreetingLayout.Classic, marks.Select(mark => KeyValuePair.Create(mark.Name, mark.Mark)));

    [Fact]
    public void Format_PutsTheMarkAndASpaceBeforeThatPersonsLine() =>
        Assert.Equal("* Hello, Ada!", Marking(("Ada", "*")).Format(Of("Ada")));

    [Fact]
    public void Format_LeavesEveryoneElsesLineAlone() =>
        Assert.Equal("Hello, Grace!", Marking(("Ada", "*")).Format(Of("Grace")));

    [Fact]
    public void Format_MatchesPatternsAndTheLastEntryWins() =>
        Assert.Equal("# Hello, Grace!", Marking(("G*", "*"), ("Gr*", "#")).Format(Of("Grace")));

    [Fact]
    public void Format_HandsTheCycleOutInTurnToPeopleWithoutAMarkOfTheirOwn()
    {
        var formatter = new MarkedGreetingFormatter(GreetingLayout.Classic, [KeyValuePair.Create("Ada", "!")], ["*", "+"]);

        Assert.Equal(["* Hello, Bob!", "! Hello, Ada!", "+ Hello, Cy!", "* Hello, Di!"], new[] { "Bob", "Ada", "Cy", "Di" }.Select(name => formatter.Format(Of(name))));
    }

    [Fact]
    public void Constructor_WithNulls_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new MarkedGreetingFormatter(null!, []));
        Assert.Throws<ArgumentNullException>(() => new MarkedGreetingFormatter(GreetingLayout.Classic, null!));
    }

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Marking().Format(null!));
}
