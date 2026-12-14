using Halcyon.Composition.Cli.Options;
using Halcyon.Domain;

namespace Halcyon.Tests.Composition.Cli.Options;

public class TemplateOverridesTests
{
    [Fact]
    public void TryRead_ParsesEachTemplate()
    {
        Assert.True(TemplateOverrides.TryRead("Ada={name:upper}!;G*=Dear {name}, friend", out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Ada", "G*"], own.Select(pair => pair.Key));
        Assert.Equal("ADA!", own[0].Value.Format(Greeting.Of(Salutation.Hello, new Recipient("Ada"))));
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(TemplateOverrides.TryRead("Ada", out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--template-for needs semicolon-separated name=template pairs, not 'Ada'.", problem);
    }

    [Fact]
    public void TryRead_RefusesATemplateThatCannotBeUsed()
    {
        Assert.False(TemplateOverrides.TryRead("Ada=hello", out _, out var problem));
        Assert.StartsWith("--template-for cannot use 'hello' for Ada: ", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => TemplateOverrides.TryRead(null!, out _, out _));
}
