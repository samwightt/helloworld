using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class DayPartCycleTests
{
    [Fact]
    public void TryRead_ReadsPartsAndHoursInOrder()
    {
        Assert.True(DayPartCycle.TryRead("night, 2pm, 7", text => text.ToUpperInvariant(), out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["GOOD NIGHT", "GOOD AFTERNOON", "GOOD MORNING"], cycle.Select(salutation => salutation.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(DayPartCycle.TryRead("night,", text => text, out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--time-cycle has an empty time in its list.", problem);
    }

    [Theory]
    [InlineData("dusk")]
    [InlineData("25")]
    public void TryRead_RefusesAnUnknownTime(string text)
    {
        Assert.False(DayPartCycle.TryRead(text, t => t, out _, out var problem));
        Assert.StartsWith("Unknown time '", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => DayPartCycle.TryRead(null!, t => t, out _, out _));
        Assert.Throws<ArgumentNullException>(() => DayPartCycle.TryRead("night", null!, out _, out _));
    }

    [Fact]
    public void TryRead_InALanguage_UsesItsWords()
    {
        Assert.True(DayPartCycle.TryRead("evening, 8", text => text, "italian", out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Buonasera", "Buongiorno"], cycle.Select(salutation => salutation.ToString()));
    }
}
