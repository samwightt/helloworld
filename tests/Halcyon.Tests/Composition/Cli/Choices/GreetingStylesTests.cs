using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingStylesTests
{
    [Fact]
    public void EveryListedName_HasALayout()
    {
        foreach (var name in GreetingStyles.Names)
        {
            Assert.True(GreetingStyles.TryFind(name, out _), name);
        }
    }

    [Fact]
    public void TryFind_IgnoresCase() =>
        Assert.True(GreetingStyles.TryFind("ExCiTeD", out var layout) && layout.Terminator == "!!!");

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingStyles.TryFind("loud", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingStyles.TryFind(null!, out _)).ParamName);

    [Fact]
    public void Default_IsHelloWorldInTheClassicLayout()
    {
        Assert.Equal(Halcyon.Domain.Greeting.HelloWorld, GreetingRequest.Default.Greeting);
        Assert.Equal(Halcyon.Output.Formatting.GreetingLayout.Classic, GreetingRequest.Default.Layout);
    }
}
