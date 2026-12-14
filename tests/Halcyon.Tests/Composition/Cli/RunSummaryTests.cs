using Halcyon.Composition.Cli;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class RunSummaryTests
{
    private static Greeting To(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    [Fact]
    public void Describe_OfASingleLine_NeedsNoDetail() =>
        Assert.Equal("printed 1 line.", RunSummary.Describe(new GreetingRequest([To("Ada")], GreetingLayout.Classic)));

    [Fact]
    public void Describe_CountsThePeopleOfSeveralLines() =>
        Assert.Equal("printed 2 lines (2 people).", RunSummary.Describe(new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic)));

    [Fact]
    public void Describe_CountsRoundsWhenGreetingsAreRepeated() =>
        Assert.Equal("printed 6 lines (3 people, 2 rounds).", RunSummary.Describe(new GreetingRequest([To("A"), To("B"), To("C")], GreetingLayout.Classic, 2)));

    [Fact]
    public void Describe_CountsAPersonGreetedSeveralTimesOnce() =>
        Assert.Equal("printed 3 lines (1 person).", RunSummary.Describe(new GreetingRequest([To("Ada"), To("Ada"), To("Ada")], GreetingLayout.Classic)));

    [Fact]
    public void Describe_OfASingleLineRepeated_ListsTheRounds() =>
        Assert.Equal("printed 3 lines (1 person, 3 rounds).", RunSummary.Describe(new GreetingRequest([To("Ada")], GreetingLayout.Classic, 3)));

    [Fact]
    public void Describe_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => RunSummary.Describe(null!));
}
