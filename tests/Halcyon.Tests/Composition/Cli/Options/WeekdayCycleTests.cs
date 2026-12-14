using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class WeekdayCycleTests
{
    [Fact]
    public void TryRead_ReadsDaysAndDatesInOrder()
    {
        Assert.True(WeekdayCycle.TryRead("monday, 2026-12-25", text => text.ToUpperInvariant(), out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["HAPPY MONDAY", "HAPPY FRIDAY"], cycle.Select(salutation => salutation.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(WeekdayCycle.TryRead("monday,", text => text, out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--on-cycle has an empty day in its list.", problem);
    }

    [Fact]
    public void TryRead_RefusesAnUnknownDay()
    {
        Assert.False(WeekdayCycle.TryRead("2026-02-30", text => text, out _, out var problem));
        Assert.StartsWith("Unknown day '2026-02-30'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => WeekdayCycle.TryRead(null!, t => t, out _, out _));
        Assert.Throws<ArgumentNullException>(() => WeekdayCycle.TryRead("monday", null!, out _, out _));
    }

    [Fact]
    public void TryRead_InALanguage_UsesItsWords()
    {
        Assert.True(WeekdayCycle.TryRead("monday,friday", text => text, "german", out var cycle, out _));
        Assert.Equal(["Sch\u00f6nen Montag", "Sch\u00f6nen Freitag"], cycle.Select(salutation => salutation.ToString()));
    }
}
