using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingOutputModesTests
{
    [Theory]
    [InlineData("replace", false)]
    [InlineData("append", true)]
    [InlineData("Append", true)]
    public void TryFind_SaysWhetherTheModeAppends(string name, bool expected)
    {
        Assert.True(GreetingOutputModes.TryFind(name, out var append));
        Assert.Equal(expected, append);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingOutputModes.TryFind("extend", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["replace", "append"], GreetingOutputModes.Names);
}
