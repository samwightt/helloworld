using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingGroupingsTests
{
    private static readonly string[] Names = ["Ada", "Grace", "alan", "Linus", "Anna"];

    private static IReadOnlyList<IReadOnlyList<string>> Partition(string grouping, params string[] names)
    {
        Assert.True(GreetingGroupings.TryFind(grouping, out var found));
        return found.Partition(names);
    }

    [Fact]
    public void Together_PutsEveryoneOnOneLine() =>
        Assert.Equal([Names], Partition("together", Names));

    [Fact]
    public void Each_PutsEveryoneOnALineOfTheirOwn() =>
        Assert.Equal(Names.Select(name => new[] { name }), Partition("EACH", Names));

    [Fact]
    public void Initial_PutsNamesWithTheSameFirstLetterTogetherIgnoringCase() =>
        Assert.Equal([["Ada", "alan", "Anna"], ["Grace"], ["Linus"]], Partition("initial", Names));

    [Fact]
    public void Initial_KeepsAnAccentedLetterWhole() =>
        Assert.Equal([["e\u0301a", "e\u0301b"], ["ea"]], Partition("initial", "e\u0301a", "ea", "e\u0301b").Select(line => line.ToArray()));

    [Fact]
    public void Together_AndInitial_AreNotEachPerson()
    {
        Assert.False(GreetingGroupings.TryFind("together", out var together) ? together.EachPerson : true);
        Assert.False(GreetingGroupings.TryFind("initial", out var initial) ? initial.EachPerson : true);
        Assert.True(GreetingGroupings.TryFind("each", out var each) && each.EachPerson);
    }

    [Fact]
    public void Together_IsTheDefaultGroupingOthersMayRefine()
    {
        Assert.True(GreetingGroupings.TryFind("together", out var together) && together.IsTogether);
        Assert.True(GreetingGroupings.TryFind("each", out var each) && !each.IsTogether);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingGroupings.TryFind("pairs", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["together", "each", "initial"], GreetingGroupings.Names);
}
