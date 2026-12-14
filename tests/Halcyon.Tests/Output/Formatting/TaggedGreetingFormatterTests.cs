using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class TaggedGreetingFormatterTests
{
    private static Greeting Of(string recipient) => Greeting.Of(new Salutation("Hello"), new Recipient(recipient));

    private static TaggedGreetingFormatter Tagging(params (string Name, string Tag)[] tags) =>
        new(GreetingLayout.Classic, tags.Select(tag => KeyValuePair.Create(tag.Name, tag.Tag)));

    [Fact]
    public void Format_PutsASpaceAndTheTagAfterThatPersonsLine() =>
        Assert.Equal("Hello, Ada! (vip)", Tagging(("Ada", "(vip)")).Format(Of("Ada")));

    [Fact]
    public void Format_LeavesEveryoneElsesLineAlone() =>
        Assert.Equal("Hello, Grace!", Tagging(("Ada", "(vip)")).Format(Of("Grace")));

    [Fact]
    public void Format_MatchesPatternsAndTheLastEntryWins() =>
        Assert.Equal("Hello, Grace! b", Tagging(("G*", "a"), ("Gr*", "b")).Format(Of("Grace")));

    [Fact]
    public void Format_HandsTheCycleOutInTurnToPeopleWithoutATagOfTheirOwn()
    {
        var formatter = new TaggedGreetingFormatter(GreetingLayout.Classic, [KeyValuePair.Create("Ada", "!")], ["a", "b"]);

        Assert.Equal(["Hello, Bob! a", "Hello, Ada! !", "Hello, Cy! b", "Hello, Di! a"], new[] { "Bob", "Ada", "Cy", "Di" }.Select(name => formatter.Format(Of(name))));
    }

    [Fact]
    public void Constructor_WithNulls_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TaggedGreetingFormatter(null!, []));
        Assert.Throws<ArgumentNullException>(() => new TaggedGreetingFormatter(GreetingLayout.Classic, null!));
    }

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Tagging().Format(null!));
}
