using Halcyon.Domain.Schedules;

namespace Halcyon.Tests.Domain.Schedules;

public class CronExpressionTests
{
    private static readonly DateTime Start = new(2026, 3, 2, 9, 7, 30); // a Monday

    private static IEnumerable<string> Times(string schedule, int count, DateTime? after = null) =>
        CronExpression.Parse(schedule).Next(after ?? Start, count).Select(moment => moment.ToString("MM-dd HH:mm"));

    [Fact]
    public void EveryMinuteStartsAtTheNextMinute() => Assert.Equal(["03-02 09:08", "03-02 09:09"], Times("* * * * *", 2));

    [Fact]
    public void TheStartItselfIsExcluded() => Assert.Equal(["03-02 10:00"], Times("0 * * * *", 1, new DateTime(2026, 3, 2, 9, 0, 0)));

    [Fact]
    public void StepsWalkAcrossTheHour() => Assert.Equal(["03-02 09:15", "03-02 09:30", "03-02 09:45", "03-02 10:00"], Times("*/15 * * * *", 4));

    [Fact]
    public void RangesAndListsCombine() =>
        Assert.Equal(["03-02 12:00", "03-02 12:30", "03-02 14:00", "03-02 14:30"], Times("0,30 12-14/2 * * *", 4));

    [Fact]
    public void WeekdayRangesSkipTheWeekend() =>
        Assert.Equal(["03-06 08:00", "03-09 08:00"], Times("0 8 * * 1-5", 2, new DateTime(2026, 3, 5, 12, 0, 0)));

    [Theory]
    [InlineData("0 8 * * 0")]
    [InlineData("0 8 * * 7")]
    public void ZeroAndSevenAreBothSunday(string schedule) => Assert.Equal(["03-08 08:00"], Times(schedule, 1));

    [Fact]
    public void WhenBothDayFieldsAreRestrictedEitherMatches() =>
        Assert.Equal(["03-04 00:00", "03-11 00:00", "03-15 00:00"], Times("0 0 15 * 3", 3));

    [Fact]
    public void ItRollsOverTheYear() =>
        Assert.Equal(["01-01 00:00"], Times("0 0 1 1 *", 1, new DateTime(2026, 6, 1, 0, 0, 0)));

    [Fact]
    public void ALeapDayWaitsForTheNextLeapYear() =>
        Assert.Equal([new DateTime(2028, 2, 29)], CronExpression.Parse("0 0 29 2 *").Next(Start, 1));

    [Fact]
    public void ImpossibleDatesGiveNothing() => Assert.Empty(CronExpression.Parse("0 0 31 2 *").Next(Start, 3));

    [Theory]
    [InlineData("* * * *")]
    [InlineData("* * * * * *")]
    [InlineData("60 * * * *")]
    [InlineData("* 24 * * *")]
    [InlineData("* * 0 * *")]
    [InlineData("* * * 13 *")]
    [InlineData("* * * * 8")]
    [InlineData("5-1 * * * *")]
    [InlineData("*/0 * * * *")]
    [InlineData("a * * * *")]
    [InlineData("1-2-3 * * * *")]
    [InlineData("1/2/3 * * * *")]
    public void BadSchedulesAreRejected(string schedule) => Assert.Throws<FormatException>(() => CronExpression.Parse(schedule));
}
