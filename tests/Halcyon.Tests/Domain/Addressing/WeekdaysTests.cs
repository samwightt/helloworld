using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class WeekdaysTests
{
    [Fact]
    public void Names_RunFromMondayToSunday()
    {
        Assert.Equal(7, Weekdays.Names.Count);
        Assert.Equal("monday", Weekdays.Names[0]);
        Assert.Equal("sunday", Weekdays.Names[6]);
    }

    [Fact]
    public void TryFind_BuildsTheOpeningWordsForEveryDay()
    {
        foreach (var name in Weekdays.Names)
        {
            Assert.True(Weekdays.TryFind(name, out var words), name);
            Assert.Equal("Happy " + char.ToUpperInvariant(name[0]) + name[1..], words);
        }
    }

    [Fact]
    public void TryFind_IgnoresCaseAndSurroundingSpace()
    {
        Assert.True(Weekdays.TryFind(" FrIdAy ", out var words));
        Assert.Equal("Happy Friday", words);
    }

    [Fact]
    public void TryFind_RefusesUnknownNamesAndNull()
    {
        Assert.False(Weekdays.TryFind("funday", out _));
        Assert.Throws<ArgumentNullException>(() => Weekdays.TryFind(null!, out _));
    }
}
