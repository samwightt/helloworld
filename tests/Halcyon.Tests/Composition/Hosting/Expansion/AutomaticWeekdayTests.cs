using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class AutomaticWeekdayTests
{
    // 2026-12-14 is a Monday.
    private static DateTime Day(int offset) => new DateTime(2026, 12, 14, 9, 0, 0).AddDays(offset);

    [Theory]
    [InlineData(0, "monday")]
    [InlineData(4, "friday")]
    [InlineData(6, "sunday")]
    public void Expand_ReplacesAutoWithTodaysDay(int offset, string day) =>
        Assert.Equal(["--on", day, "--name", "Ada"], AutomaticWeekday.Expand(["--on", "auto", "--name", "Ada"], () => Day(offset)));

    [Fact]
    public void Expand_IgnoresTheCaseOfAuto() =>
        Assert.Equal(["--on", "monday"], AutomaticWeekday.Expand(["--on", "AUTO"], () => Day(0)));

    [Fact]
    public void Expand_LeavesANamedDayAloneWithoutReadingTheClock()
    {
        var args = new[] { "--on", "friday" };

        Assert.Same(args, AutomaticWeekday.Expand(args, () => throw new InvalidOperationException("The clock must not be read.")));
    }

    [Fact]
    public void Expand_LeavesAutoOnAnotherOptionAlone() =>
        Assert.Equal(["--time-of-day", "auto"], AutomaticWeekday.Expand(["--time-of-day", "auto"], () => throw new InvalidOperationException()));

    [Fact]
    public void Expand_WithNoArguments_ReturnsThem() =>
        Assert.Empty(AutomaticWeekday.Expand([], () => throw new InvalidOperationException()));

    [Fact]
    public void Expand_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => AutomaticWeekday.Expand(null!, () => Day(0))).ParamName);
        Assert.Equal("now", Assert.Throws<ArgumentNullException>(() => AutomaticWeekday.Expand([], null!)).ParamName);
    }

    [Fact]
    public void Expand_ReplacesAutoInsideOnForAndOnCycleLists()
    {
        Assert.Equal(["--on-for", "Ada=friday,Grace=monday"], AutomaticWeekday.Expand(["--on-for", "Ada=friday,Grace=auto"], () => Day(0)));
        Assert.Equal(["--on-cycle", "friday,monday"], AutomaticWeekday.Expand(["--on-cycle", "friday,AUTO"], () => Day(0)));
    }
}
