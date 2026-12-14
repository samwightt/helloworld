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

    [Theory]
    [InlineData("2026-12-25", "Happy Friday")]
    [InlineData(" 2026-12-14 ", "Happy Monday")]
    [InlineData("2024-02-29", "Happy Thursday")]
    public void TryFind_ReadsADateAsItsDayOfTheWeek(string date, string expected)
    {
        Assert.True(Weekdays.TryFind(date, out var words));
        Assert.Equal(expected, words);
    }

    [Theory]
    [InlineData("2026-02-30")]
    [InlineData("25-12-2026")]
    [InlineData("2026-12")]
    public void TryFind_RejectsAnInvalidDate(string date) =>
        Assert.False(Weekdays.TryFind(date, out _));
}
