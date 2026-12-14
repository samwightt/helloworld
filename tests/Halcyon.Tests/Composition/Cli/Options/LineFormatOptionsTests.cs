using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Options;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli.Options;

public class LineFormatOptionsTests
{
    private static bool Read(out LineFormat format, out TemplateGreetingFormatter? template, out string? problem, params (string Option, string Value)[] given) =>
        LineFormatOptions.TryRead(given.ToDictionary(pair => pair.Option, pair => pair.Value), out format, out template, out problem);

    [Fact]
    public void TryRead_WithNothingGiven_IsPlainText()
    {
        Assert.True(Read(out var format, out var template, out var problem));
        Assert.Equal(LineFormat.Text, format);
        Assert.Null(template);
        Assert.Null(problem);
    }

    [Fact]
    public void TryRead_ReadsAFormat()
    {
        Assert.True(Read(out var format, out _, out _, ("--format", "JSON")));
        Assert.Equal(LineFormat.Json, format);
    }

    [Fact]
    public void TryRead_RefusesAnUnknownFormat()
    {
        Assert.False(Read(out _, out _, out var problem, ("--format", "toml")));
        Assert.StartsWith("Unknown format 'toml'. Choose one of: ", problem);
    }

    [Fact]
    public void TryRead_RefusesAStyleOptionThatAStructuredFormatIgnores()
    {
        Assert.False(Read(out _, out _, out var problem, ("--format", "json"), ("--style", "formal")));
        Assert.Equal("--style has no effect on --format json, which writes its own line; leave --style out.", problem);
    }

    [Fact]
    public void TryRead_AllowsAStyleOptionWithTextFormat() =>
        Assert.True(Read(out _, out _, out _, ("--format", "text"), ("--style", "formal")));

    [Fact]
    public void TryRead_ReadsATemplate()
    {
        Assert.True(Read(out _, out var template, out _, ("--template", "{name}!")));
        Assert.NotNull(template);
    }

    [Fact]
    public void TryRead_RefusesATemplateWithoutAName()
    {
        Assert.False(Read(out _, out _, out var problem, ("--template", "hi")));
        Assert.StartsWith("--template cannot be used: ", problem);
    }

    [Fact]
    public void TryRead_RefusesATemplateBesideAnOptionItReplaces()
    {
        Assert.False(Read(out _, out _, out var problem, ("--template", "{name}"), ("--format", "text")));
        Assert.Equal("--format has no effect with --template, which writes its own line; leave one out.", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LineFormatOptions.TryRead(null!, out _, out _, out _));
}
