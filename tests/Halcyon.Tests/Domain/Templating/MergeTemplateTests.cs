using Halcyon.Domain.Templating;

namespace Halcyon.Tests.Domain.Templating;

public class MergeTemplateTests
{
    private static Dictionary<string, string> Values(params (string Name, string Value)[] pairs) => pairs.ToDictionary(p => p.Name, p => p.Value);

    [Fact]
    public void ItFillsInPlaceholders() =>
        Assert.Equal("Hi Ada from London", MergeTemplate.Parse("Hi {name} from {city}").Render(Values(("name", "Ada"), ("city", "London"))));

    [Fact]
    public void ItRepeatsAVariableAndListsItOnce()
    {
        var template = MergeTemplate.Parse("{a} {b} {a}");

        Assert.Equal(["a", "b"], template.Variables);
        Assert.Equal("1 2 1", template.Render(Values(("a", "1"), ("b", "2"))));
    }

    [Fact]
    public void ItRewritesWithACase() =>
        Assert.Equal("LONDON london", MergeTemplate.Parse("{ city | upper } {city|lower}").Render(Values(("city", "London"))));

    [Fact]
    public void DoubledBracesAreLiteral() => Assert.Equal("{x}", MergeTemplate.Parse("{{x}}").Render(Values()));

    [Fact]
    public void TextWithoutPlaceholdersIsKept()
    {
        var template = MergeTemplate.Parse("plain");

        Assert.Empty(template.Variables);
        Assert.Equal("plain", template.Render(Values()));
    }

    [Theory]
    [InlineData("{}", "position 1 must look like")]
    [InlineData("{ |upper}", "position 1 must look like")]
    [InlineData("{a|upper|lower}", "position 1 must look like")]
    [InlineData("x {a|nope}", "Unknown case 'nope' in the placeholder at position 3")]
    [InlineData("{a", "never closed")]
    [InlineData("a}", "Unexpected '}'")]
    public void BadTemplatesAreRefused(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => MergeTemplate.Parse(text)).Message);

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => MergeTemplate.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => MergeTemplate.Parse("x").Render(null!));
        Assert.Contains("no value for 'a'", Assert.Throws<ArgumentException>(() => MergeTemplate.Parse("{a}").Render(Values())).Message);
    }
}
