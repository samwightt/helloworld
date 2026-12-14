using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class MonthCalendarTests
{
    private static readonly IReadOnlySet<int> None = new HashSet<int>();

    [Fact]
    public void ALeapFebruaryStartingOnThursdayIsDrawnInFullWeeks()
    {
        var lines = MonthCalendar.Month(2024, 2, DayOfWeek.Sunday, new HashSet<int> { 29 });

        Assert.Equal(
            ["   February 2024    ", "Su Mo Tu We Th Fr Sa", "             1  2  3", " 4  5  6  7  8  9 10", "11 12 13 14 15 16 17", "18 19 20 21 22 23 24", "25 26 27 28 29*     "],
            lines);
    }

    [Fact]
    public void MondayStartRotatesTheHeaderAndTheOffset()
    {
        var lines = MonthCalendar.Month(2026, 12, DayOfWeek.Monday, None);

        Assert.Equal("Mo Tu We Th Fr Sa Su", lines[1]);
        Assert.StartsWith("    1  2", lines[2]);
    }

    [Fact]
    public void MarksOutsideTheMonthAreIgnored() =>
        Assert.DoesNotContain(MonthCalendar.Month(2023, 2, DayOfWeek.Sunday, new HashSet<int> { 30, 31 }), line => line.Contains('*'));

    [Fact]
    public void EveryLineIsTwentyCharactersWide() =>
        Assert.All(MonthCalendar.Year(2025, DayOfWeek.Monday, None).Where(line => line.Length > 0), line => Assert.Equal(20, line.Length));

    [Fact]
    public void AYearHasTwelveMonthsSeparatedByBlankLines()
    {
        var lines = MonthCalendar.Year(2025, DayOfWeek.Sunday, None);

        Assert.Equal(11, lines.Count(line => line.Length == 0));
        Assert.Contains("   December 2025    ", lines);
    }

    [Fact]
    public void OutOfRangeArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Month(0, 1, DayOfWeek.Sunday, None));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Month(2024, 13, DayOfWeek.Sunday, None));
        Assert.Throws<ArgumentOutOfRangeException>(() => MonthCalendar.Month(10000, 1, DayOfWeek.Sunday, None));
    }
}
