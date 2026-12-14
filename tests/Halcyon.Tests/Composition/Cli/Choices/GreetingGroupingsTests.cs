using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingGroupingsTests
{
    [Theory]
    [InlineData("together")]
    [InlineData("EACH")]
    [InlineData("initial")]
    [InlineData("surname")]
    public void TryFind_FindsTheGroupingIgnoringCase(string name)
    {
        Assert.True(GreetingGroupings.TryFind(name, out var found));
        Assert.Equal(name.ToLowerInvariant(), found.Name);
    }

    [Fact]
    public void TryFind_GivesTheDomainsGroupings()
    {
        Assert.True(GreetingGroupings.TryFind("each", out var each));
        Assert.Same(NameGrouping.Each, each);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingGroupings.TryFind("pairs", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["together", "each", "initial", "surname"], GreetingGroupings.Names);
}
