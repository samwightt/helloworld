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
    [InlineData("swap", "mixed CASE words", "MIXED case WORDS")]
    [InlineData("snake", "Good  Morning", "good_morning")]
    [InlineData("kebab", "Good Morning", "good-morning")]
    [InlineData("kebab", "Ada", "ada")]
    [InlineData("snake", "  ", "")]
    [InlineData("camel", "Good  MORNING", "goodMorning")]
    [InlineData("camel", "Ada", "ada")]
    [InlineData("pascal", "good morning", "GoodMorning")]
    [InlineData("pascal", "  ", "")]
    [InlineData("reverse", "Hello Ada", "adA olleH")]
    [InlineData("reverse", "", "")]
    [InlineData("sentence", "GOOD MORNING", "Good morning")]
    [InlineData("sentence", "good morning", "Good morning")]
    [InlineData("sentence", "42 apples", "42 Apples")]
    [InlineData("sentence", "123", "123")]
    [InlineData("sentence", "", "")]
    [InlineData("reverse", "e\u0301a", "ae\u0301")]
    [InlineData("mocking", "hello world", "hElLo WoRlD")]
    [InlineData("mocking", "a-b c", "a-B c")]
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
        Assert.False(GreetingCases.TryFind("bogus", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingCases.TryFind(null!, out _)).ParamName);
}
