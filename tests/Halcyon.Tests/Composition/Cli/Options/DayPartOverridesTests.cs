using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class DayPartOverridesTests
{
    [Fact]
    public void TryRead_AcceptsPartsAndHours()
    {
        Assert.True(DayPartOverrides.TryRead("Ada=night, Grace=2pm, Linus=7", text => text.ToUpperInvariant(), out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Ada", "Grace", "Linus"], own.Select(pair => pair.Key));
        Assert.Equal(["GOOD NIGHT", "GOOD AFTERNOON", "GOOD MORNING"], own.Select(pair => pair.Value.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(DayPartOverrides.TryRead("Ada", text => text, out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--time-for needs comma-separated name=when pairs, not 'Ada'.", problem);
    }

    [Theory]
    [InlineData("Ada=dusk")]
    [InlineData("Ada=25")]
    public void TryRead_RefusesAnUnknownTime(string text)
    {
        Assert.False(DayPartOverrides.TryRead(text, recase => recase, out _, out var problem));
        Assert.StartsWith("Unknown time '", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => DayPartOverrides.TryRead(null!, text => text, out _, out _));
        Assert.Throws<ArgumentNullException>(() => DayPartOverrides.TryRead("a=b", null!, out _, out _));
    }

    [Fact]
    public void TryRead_InALanguage_UsesItsWords()
    {
        Assert.True(DayPartOverrides.TryRead("Ada=evening,Grace=8", text => text, "fr", out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Bonsoir", "Bonjour"], own.Select(pair => pair.Value.ToString()));
    }
}
