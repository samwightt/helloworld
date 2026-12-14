using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class TemplateGreetingFormatterTests
{
    private static readonly Greeting Ada = Greeting.Of(new Salutation("Hi"), new Recipient("Ada"));

    private static string Fill(string template)
    {
        Assert.True(TemplateGreetingFormatter.TryParse(template, out var formatter, out var problem), problem);
        return formatter!.Format(Ada);
    }

    [Fact]
    public void Format_FillsBothPlaceholders() =>
        Assert.Equal("Hi, dear Ada!", Fill("{salutation}, dear {name}!"));

    [Fact]
    public void Format_AllowsThePartsInAnyOrderAndRepeated() =>
        Assert.Equal("Ada says Hi to Ada", Fill("{name} says {salutation} to {name}"));

    [Fact]
    public void Format_NeedsNoSalutation() =>
        Assert.Equal("*** Ada ***", Fill("*** {name} ***"));

    [Fact]
    public void Format_WritesDoubledBracesAsBraces() =>
        Assert.Equal("{Ada}", Fill("{{{name}}}"));

    [Theory]
    [InlineData("{salutation}", "The template must contain {name}, to say who is greeted.")]
    [InlineData("hello", "The template must contain {name}, to say who is greeted.")]
    [InlineData("{name} {nick}", "The template has an unknown placeholder {nick}; use {salutation} or {name}.")]
    [InlineData("{name} {", "The template has a '{' that is never closed; write '{{' for a brace.")]
    [InlineData("{name} }", "The template has a '}' with no '{'; write '}}' for a brace.")]
    public void TryParse_ExplainsWhatIsWrong(string template, string expected)
    {
        Assert.False(TemplateGreetingFormatter.TryParse(template, out var formatter, out var problem));
        Assert.Null(formatter);
        Assert.Equal(expected, problem);
    }

    [Fact]
    public void Template_KeepsTheTextAsWritten()
    {
        TemplateGreetingFormatter.TryParse("{name}!", out var formatter, out _);

        Assert.Equal("{name}!", formatter!.Template);
    }

    [Fact]
    public void Equality_FollowsTheTemplateText()
    {
        TemplateGreetingFormatter.TryParse("{name}!", out var first, out _);
        TemplateGreetingFormatter.TryParse("{name}!", out var same, out _);
        TemplateGreetingFormatter.TryParse("{name}?", out var other, out _);

        Assert.Equal(first, same);
        Assert.Equal(first!.GetHashCode(), same!.GetHashCode());
        Assert.NotEqual(first, other);
    }

    [Fact]
    public void Format_WithNull_Throws()
    {
        TemplateGreetingFormatter.TryParse("{name}", out var formatter, out _);

        Assert.Throws<ArgumentNullException>(() => formatter!.Format(null!));
    }

    [Fact]
    public void TryParse_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => TemplateGreetingFormatter.TryParse(null!, out _, out _));
}
