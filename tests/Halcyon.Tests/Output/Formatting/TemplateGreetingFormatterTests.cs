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

    private static readonly Func<string, Func<string, string>?> Modifiers = name => name switch
    {
        "upper" => text => text.ToUpperInvariant(),
        "lower" => text => text.ToLowerInvariant(),
        _ => null,
    };

    [Fact]
    public void Format_AppliesAModifierToJustThatPart()
    {
        Assert.True(TemplateGreetingFormatter.TryParse("{salutation:lower}, {name:upper}! {name}", out var formatter, out var problem, Modifiers), problem);

        Assert.Equal("hi, ADA! Ada", formatter!.Format(Ada));
    }

    [Fact]
    public void TryParse_WithAnUnknownModifier_SaysSo()
    {
        Assert.False(TemplateGreetingFormatter.TryParse("{name:shout}", out _, out var problem, Modifiers));
        Assert.Equal("The template has an unknown modifier 'shout' in {name:shout}.", problem);
    }

    [Fact]
    public void TryParse_WithAModifierButNoneAllowed_SaysSo()
    {
        Assert.False(TemplateGreetingFormatter.TryParse("{name:upper}", out _, out var problem));
        Assert.Equal("The template has an unknown modifier 'upper' in {name:upper}.", problem);
    }

    [Fact]
    public void TryParse_WithAModifierOnAnUnknownPlaceholder_StillNamesThePlaceholder()
    {
        Assert.False(TemplateGreetingFormatter.TryParse("{name} {nick:upper}", out _, out var problem, Modifiers));
        Assert.Equal("The template has an unknown placeholder {nick:upper}; use {salutation} or {name}.", problem);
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
