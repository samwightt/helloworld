using Halcyon.Domain.Calendars;

namespace Halcyon.Tests.Domain.Calendars;

public class MonthCalendarTests
{
    [Fact]
    public void ItDrawsAMondayFirstMonth() =>
        Assert.Equal(
            "     March 2024\nMo Tu We Th Fr Sa Su\n             1  2  3\n 4  5  6  7  8  9 10\n11 12 13 14 15 16 17\n18 19 20 21 22 23 24\n25 26 27 28 29 30 31",
            MonthCalendar.Render(2024, 3, DayOfWeek.Monday));

    [Fact]
    public void ItDrawsASundayFirstMonthWhoseFirstDayIsASunday() =>
        Assert.Equal(
            "   September 2024\nSu Mo Tu We Th Fr Sa\n 1  2  3  4  5  6  7\n 8  9 10 11 12 13 14\n15 16 17 18 19 20 21\n22 23 24 25 26 27 28\n29 30",
            MonthCalendar.Render(2024, 9, DayOfWeek.Sunday));

    [Fact]
    public void MarkedDaysGetAnAsterisk()
    {
        var lines = MonthCalendar.Render(2024, 3, DayOfWeek.Monday, [5, 31]).Split('\n');

        Assert.Equal(" 4  5* 6  7  8  9 10", lines[3]);
        Assert.EndsWith("31*", lines[^1]);
    }

    [Theory]
    [InlineData(2023, 2, 28)]
    [InlineData(2024, 2, 29)]
    [InlineData(1900, 2, 28)]
    [InlineData(2000, 2, 29)]
    public void FebruaryHasTheRightNumberOfDays(int year, int month, int days) =>
        Assert.Contains($" {days}", MonthCalendar.Render(year, month, DayOfWeek.Monday).Split('\n')[^1]);

    [Fact]
    public void NoLineEndsInASpace() =>
        Assert.All(MonthCalendar.Render(2025, 6, DayOfWeek.Monday).Split('\n'), line => Assert.Equal(line.TrimEnd(), line));

    [Fact]
    public void ABigYearIsShownInFull() => Assert.Contains("December 9999", MonthCalendar.Render(9999, 12, DayOfWeek.Monday));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(0, 1, DayOfWeek.Monday));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(10000, 1, DayOfWeek.Monday));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(2024, 0, DayOfWeek.Monday));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(2024, 13, DayOfWeek.Monday));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(2024, 1, (DayOfWeek)9));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(2024, 2, DayOfWeek.Monday, [30]));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Render(2024, 2, DayOfWeek.Monday, [0]));
    }
}
