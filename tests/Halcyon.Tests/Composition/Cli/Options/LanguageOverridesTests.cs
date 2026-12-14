using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class LanguageOverridesTests
{
    [Fact]
    public void TryRead_TurnsEachLanguageIntoItsSalutation()
    {
        Assert.True(LanguageOverrides.TryRead("Ada=french, Grace=GERMAN", text => text, out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Ada", "Grace"], own.Select(pair => pair.Key));
        Assert.Equal(["Bonjour", "Hallo"], own.Select(pair => pair.Value.ToString()));
    }

    [Fact]
    public void TryRead_WritesTheSalutationsInTheGivenCase() =>
        Assert.Equal("BONJOUR", LanguageOverrides.TryRead("Ada=french", text => text.ToUpperInvariant(), out var own, out _) ? own[0].Value.ToString() : "");

    [Fact]
    public void TryRead_RefusesAnUnknownLanguageListingTheChoices()
    {
        Assert.False(LanguageOverrides.TryRead("Ada=klingon", text => text, out var own, out var problem));
        Assert.Empty(own);
        Assert.StartsWith("Unknown language 'klingon'. Choose one of: english, spanish,", problem);
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(LanguageOverrides.TryRead("Ada", text => text, out _, out var problem));
        Assert.Equal("--language-for needs comma-separated name=language pairs, not 'Ada'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => LanguageOverrides.TryRead(null!, text => text, out _, out _));
        Assert.Throws<ArgumentNullException>(() => LanguageOverrides.TryRead("Ada=french", null!, out _, out _));
    }
}
