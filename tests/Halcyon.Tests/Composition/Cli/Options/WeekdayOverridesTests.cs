using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class WeekdayOverridesTests
{
    [Fact]
    public void TryRead_AcceptsDaysAndDates()
    {
        Assert.True(WeekdayOverrides.TryRead("Ada=friday, Grace=2026-12-14", text => text.ToUpperInvariant(), out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Ada", "Grace"], own.Select(pair => pair.Key));
        Assert.Equal(["HAPPY FRIDAY", "HAPPY MONDAY"], own.Select(pair => pair.Value.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(WeekdayOverrides.TryRead("Ada", text => text, out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--on-for needs comma-separated name=day pairs, not 'Ada'.", problem);
    }

    [Theory]
    [InlineData("Ada=funday")]
    [InlineData("Ada=2026-02-30")]
    public void TryRead_RefusesAnUnknownDay(string text)
    {
        Assert.False(WeekdayOverrides.TryRead(text, recase => recase, out _, out var problem));
        Assert.StartsWith("Unknown day '", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => WeekdayOverrides.TryRead(null!, t => t, out _, out _)).ParamName);
        Assert.Equal("recase", Assert.Throws<ArgumentNullException>(() => WeekdayOverrides.TryRead("", null!, out _, out _)).ParamName);
    }

    [Fact]
    public void TryRead_InALanguage_UsesItsWords()
    {
        Assert.True(WeekdayOverrides.TryRead("Ada=friday", text => text, "fr", out var own, out _));
        Assert.Equal(["Bon vendredi"], own.Select(pair => pair.Value.ToString()));
    }
}
