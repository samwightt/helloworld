using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class LanguageCycleTests
{
    [Fact]
    public void TryRead_TurnsEachLanguageIntoASalutation()
    {
        Assert.True(LanguageCycle.TryRead("french, GERMAN, fr", text => text.ToUpperInvariant(), out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["BONJOUR", "HALLO", "BONJOUR"], cycle.Select(salutation => salutation.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(LanguageCycle.TryRead("french,", text => text, out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--language-cycle has an empty language in its list.", problem);
    }

    [Fact]
    public void TryRead_RefusesAnUnknownLanguage()
    {
        Assert.False(LanguageCycle.TryRead("klingon", text => text, out _, out var problem));
        Assert.StartsWith("Unknown language 'klingon'. Choose one of: english,", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => LanguageCycle.TryRead(null!, text => text, out _, out _));
        Assert.Throws<ArgumentNullException>(() => LanguageCycle.TryRead("french", null!, out _, out _));
    }
}
