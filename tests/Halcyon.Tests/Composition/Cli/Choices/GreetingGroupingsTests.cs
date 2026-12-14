using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingGroupingsTests
{
    [Theory]
    [InlineData("together", false)]
    [InlineData("each", true)]
    [InlineData("EACH", true)]
    public void TryFind_SaysWhetherEachNameIsGreetedSeparately(string name, bool each)
    {
        Assert.True(GreetingGroupings.TryFind(name, out var found));
        Assert.Equal(each, found);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingGroupings.TryFind("pairs", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["together", "each"], GreetingGroupings.Names);
}
