using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class TimestampOptionTests
{
    private static readonly DateTime Noon = new(2026, 12, 14, 9, 5, 7);

    private static Func<DateTime> Clock => () => Noon;

    private static Func<DateTime> Stopped => () => throw new InvalidOperationException("The clock must not be read.");

    [Fact]
    public void Expand_WithoutTheOption_ReturnsTheArgumentsWithoutReadingTheClock()
    {
        var args = new[] { "--name", "Ada" };

        var result = TimestampOption.Expand(args, Stopped);

        Assert.Same(args, result.Args);
        Assert.Null(result.Problem);
    }

    [Theory]
    [InlineData("time", "[09:05] ")]
    [InlineData("SECONDS", "[09:05:07] ")]
    [InlineData("date", "[2026-12-14] ")]
    [InlineData("datetime", "[2026-12-14 09:05] ")]
    [InlineData("iso", "[2026-12-14T09:05:07] ")]
    [InlineData("long", "[Monday 14 December 2026, 09:05] ")]
    public void Expand_TurnsTheOptionIntoAPrefix(string kind, string prefix)
    {
        var result = TimestampOption.Expand(["--name", "Ada", "--timestamp", kind, "--style", "formal"], Clock);

        Assert.Equal(["--name", "Ada", "--prefix", prefix, "--style", "formal"], result.Args);
    }

    [Theory]
    [InlineData("Unknown timestamp 'noon'. Choose one of: time, seconds, date, datetime, iso, long.", "--timestamp", "noon")]
    [InlineData("--timestamp needs a value.", "--timestamp")]
    [InlineData("--timestamp was given more than once.", "--timestamp", "time", "--timestamp", "date")]
    [InlineData("--timestamp sets the prefix, so --prefix cannot be given as well.", "--prefix", "x", "--timestamp", "time")]
    public void Expand_ReportsTheProblem(string problem, params string[] args)
    {
        var result = TimestampOption.Expand(args, Clock);

        Assert.Null(result.Args);
        Assert.Equal(problem, result.Problem);
    }

    [Fact]
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => TimestampOption.Expand(null!, Clock));
        Assert.Throws<ArgumentNullException>(() => TimestampOption.Expand([], null!));
    }

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["time", "seconds", "date", "datetime", "iso", "long"], GreetingTimestamps.Names);
}
