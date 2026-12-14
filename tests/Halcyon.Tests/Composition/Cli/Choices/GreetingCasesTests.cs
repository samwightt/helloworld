using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingCasesTests
{
    [Theory]
    [InlineData("upper", "mixed CASE words", "MIXED CASE WORDS")]
    [InlineData("lower", "mixed CASE words", "mixed case words")]
    [InlineData("title", "mixed CASE words", "Mixed Case Words")]
    public void EachCase_RewritesText(string name, string text, string expected)
    {
        Assert.True(GreetingCases.TryFind(name, out var rule));
        Assert.Equal(expected, rule(text));
    }

    [Fact]
    public void EveryListedName_HasARule()
    {
        foreach (var name in GreetingCases.Names)
        {
            Assert.True(GreetingCases.TryFind(name, out _), name);
        }
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingCases.TryFind("camel", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingCases.TryFind(null!, out _)).ParamName);
}
