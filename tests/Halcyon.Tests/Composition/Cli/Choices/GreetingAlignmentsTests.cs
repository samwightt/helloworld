using Halcyon.Composition.Cli.Choices;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingAlignmentsTests
{
    [Theory]
    [InlineData("left", GreetingAlignment.Left)]
    [InlineData("center", GreetingAlignment.Center)]
    [InlineData("RIGHT", GreetingAlignment.Right)]
    public void TryFind_FindsAnAlignmentInAnyCase(string name, GreetingAlignment expected)
    {
        Assert.True(GreetingAlignments.TryFind(name, out var found));
        Assert.Equal(expected, found);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingAlignments.TryFind("middle", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["left", "center", "right"], GreetingAlignments.Names);
}
