using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class AutomaticDayPartTests
{
    private static DateTime At(int hour) => new(2026, 12, 14, hour, 30, 0);

    [Theory]
    [InlineData(8, "morning")]
    [InlineData(13, "afternoon")]
    [InlineData(19, "evening")]
    [InlineData(2, "night")]
    public void Expand_ReplacesAutoWithThePartOfTheDay(int hour, string part) =>
        Assert.Equal(["--time-of-day", part, "--name", "Ada"], AutomaticDayPart.Expand(["--time-of-day", "auto", "--name", "Ada"], () => At(hour)));

    [Fact]
    public void Expand_IgnoresTheCaseOfAuto() =>
        Assert.Equal(["--time-of-day", "morning"], AutomaticDayPart.Expand(["--time-of-day", "AUTO"], () => At(9)));

    [Fact]
    public void Expand_LeavesANamedPartAloneWithoutReadingTheClock()
    {
        var args = new[] { "--time-of-day", "evening" };

        Assert.Same(args, AutomaticDayPart.Expand(args, () => throw new InvalidOperationException("The clock must not be read.")));
    }

    [Fact]
    public void Expand_LeavesAutoOnAnotherOptionAlone() =>
        Assert.Equal(["--style", "auto"], AutomaticDayPart.Expand(["--style", "auto"], () => throw new InvalidOperationException()));

    [Fact]
    public void Expand_WithNoArguments_ReturnsThem() =>
        Assert.Empty(AutomaticDayPart.Expand([], () => throw new InvalidOperationException()));

    [Fact]
    public void Expand_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => AutomaticDayPart.Expand(null!, () => At(1))).ParamName);
        Assert.Equal("now", Assert.Throws<ArgumentNullException>(() => AutomaticDayPart.Expand([], null!)).ParamName);
    }

    [Fact]
    public void Expand_ReplacesAutoInsideTimeForAndTimeCycleLists()
    {
        Assert.Equal(["--time-for", "Ada=evening,Grace=night"], AutomaticDayPart.Expand(["--time-for", "Ada=auto,Grace=night"], () => At(19)));
        Assert.Equal(["--time-cycle", "night,morning"], AutomaticDayPart.Expand(["--time-cycle", "night,auto"], () => At(8)));
    }
}
