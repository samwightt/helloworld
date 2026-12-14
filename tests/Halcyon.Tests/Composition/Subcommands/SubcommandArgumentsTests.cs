using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class SubcommandArgumentsTests
{
    private static readonly string[] Values = ["--seed", "--wrap"];
    private static readonly string[] Flags = ["--loud"];

    [Fact]
    public void TryParse_SplitsValuesFlagsAndPositionals()
    {
        Assert.True(SubcommandArguments.TryParse(["file", "--seed", "7", "--loud", "-"], Values, Flags, out var parsed, out var problem));

        Assert.Null(problem);
        Assert.True(parsed.TryGet("--seed", out var seed));
        Assert.Equal("7", seed);
        Assert.True(parsed.Has("--loud"));
        Assert.False(parsed.Has("--other"));
        Assert.False(parsed.TryGet("--wrap", out _));
        Assert.Equal(["file", "-"], parsed.Positionals);
    }

    [Fact]
    public void TryParse_TreatsEverythingAfterDoubleDashAsPositional()
    {
        Assert.True(SubcommandArguments.TryParse(["--loud", "--", "-5", "--seed", "--"], Values, Flags, out var parsed, out _));
        Assert.True(parsed.Has("--loud"));
        Assert.False(parsed.TryGet("--seed", out _));
        Assert.Equal(["-5", "--seed", "--"], parsed.Positionals);
    }

    [Theory]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    [InlineData("--seed", "--seed needs a value.")]
    public void TryParse_RefusesWhatItDoesNotUnderstand(string arg, string expected)
    {
        Assert.False(SubcommandArguments.TryParse([arg], Values, Flags, out _, out var problem));
        Assert.Equal(expected, problem);
    }

    [Fact]
    public void TryParse_RefusesAnOptionGivenTwice()
    {
        Assert.False(SubcommandArguments.TryParse(["--seed", "1", "--seed", "2"], Values, Flags, out _, out var problem));
        Assert.Equal("--seed was given twice.", problem);
    }

    [Fact]
    public void TryGetNumber_ReadsWholeNumbers()
    {
        SubcommandArguments.TryParse(["--seed", "-5"], Values, Flags, out var parsed, out _);

        Assert.True(parsed.TryGetNumber("--seed", out var seed, out var problem));
        Assert.Equal(-5, seed);
        Assert.Null(problem);
        Assert.True(parsed.TryGetNumber("--wrap", out var absent, out _));
        Assert.Null(absent);
    }

    [Fact]
    public void TryGetNumber_RefusesText()
    {
        SubcommandArguments.TryParse(["--seed", "x"], Values, Flags, out var parsed, out _);

        Assert.False(parsed.TryGetNumber("--seed", out _, out var problem));
        Assert.Equal("--seed needs a whole number, not 'x'.", problem);
    }

    [Fact]
    public void TryParse_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => SubcommandArguments.TryParse(null!, Values, Flags, out _, out _));
        Assert.Throws<ArgumentNullException>(() => SubcommandArguments.TryParse([], null!, Flags, out _, out _));
        Assert.Throws<ArgumentNullException>(() => SubcommandArguments.TryParse([], Values, null!, out _, out _));
    }

    [Fact]
    public void TryGetSeed_UsesTheGivenSeedAcceptsNegativesAndRefusesText()
    {
        Assert.True(SubcommandArguments.TryParse(["--seed", "-7"], Values, Flags, out var given, out _));
        Assert.True(given.TryGetSeed("--seed", out var seed, out var problem));
        Assert.Equal(-7, seed);
        Assert.Null(problem);

        Assert.True(SubcommandArguments.TryParse(["--seed", "x"], Values, Flags, out var bad, out _));
        Assert.False(bad.TryGetSeed("--seed", out _, out problem));
        Assert.NotNull(problem);
    }

    [Fact]
    public void TryGetSeed_ChoosesARandomSeedWhenAbsent()
    {
        Assert.True(SubcommandArguments.TryParse([], Values, Flags, out var parsed, out _));

        Assert.True(parsed.TryGetSeed("--seed", out var seed, out var problem));
        Assert.Null(problem);
        Assert.InRange(seed, 0, int.MaxValue);
    }

    [Fact]
    public void TryGetBoundedNumber_UsesTheFallbackWhenAbsentAndChecksTheRangeWhenGiven()
    {
        SubcommandArguments.TryParse(["--seed", "50"], Values, Flags, out var parsed, out _);

        Assert.True(parsed.TryGetBoundedNumber("--wrap", 1, 9, 4, out var fallback, out _));
        Assert.Equal(4, fallback);
        Assert.True(parsed.TryGetBoundedNumber("--seed", 1, 100, 4, out var given, out _));
        Assert.Equal(50, given);
        Assert.False(parsed.TryGetBoundedNumber("--seed", 1, 9, 4, out _, out var problem));
        Assert.Equal("--seed must be between 1 and 9.", problem);
    }

    [Fact]
    public void RepeatableOptions_CollectEveryValueInOrder()
    {
        Assert.True(SubcommandArguments.TryParse(["--set", "a=1", "x", "--set", "b=2"], Values, Flags, ["--set"], out var parsed, out _));

        Assert.Equal(["a=1", "b=2"], parsed.GetAll("--set"));
        Assert.Equal(["x"], parsed.Positionals);
        Assert.Empty(parsed.GetAll("--other"));
    }

    [Fact]
    public void RepeatableOptions_NeedAValue()
    {
        Assert.False(SubcommandArguments.TryParse(["--set"], Values, Flags, ["--set"], out _, out var problem));
        Assert.Equal("--set needs a value.", problem);
    }

    [Fact]
    public void TryGetAssignments_ReadsPairsAndLetsLaterOnesWin()
    {
        SubcommandArguments.TryParse(["--set", "a=1", "--set", "b=x=y", "--set", "a=3"], Values, Flags, ["--set"], out var parsed, out _);

        Assert.True(parsed.TryGetAssignments("--set", "name=value", out var pairs, out var problem));
        Assert.Null(problem);
        Assert.Equal("3", pairs["a"]);
        Assert.Equal("x=y", pairs["b"]);
    }

    [Theory]
    [InlineData("x")]
    [InlineData("=x")]
    [InlineData("x=")]
    public void TryGetAssignments_RefusesMalformedPairs(string pair)
    {
        SubcommandArguments.TryParse(["--set", pair], Values, Flags, ["--set"], out var parsed, out _);

        Assert.False(parsed.TryGetAssignments("--set", "name=value", out _, out var problem));
        Assert.Equal($"--set needs name=value, not '{pair}'.", problem);
    }

    [Theory]
    [InlineData("-0.75", -0.75)]
    [InlineData("2", 2)]
    [InlineData("1e3", 1000)]
    public void TryGetBoundedDouble_ReadsDecimals(string text, double expected)
    {
        SubcommandArguments.TryParse(["--x", text], ["--x"], [], out var parsed, out _);

        Assert.True(parsed.TryGetBoundedDouble("--x", -5, 5000, 9, out var number, out var problem));
        Assert.Null(problem);
        Assert.Equal(expected, number);
    }

    [Fact]
    public void TryGetBoundedDouble_UsesTheFallbackWhenAbsent()
    {
        SubcommandArguments.TryParse([], ["--x"], [], out var parsed, out _);

        Assert.True(parsed.TryGetBoundedDouble("--x", 0, 1, 0.25, out var number, out _));
        Assert.Equal(0.25, number);
    }

    [Theory]
    [InlineData("abc", "--x needs a number, not 'abc'.")]
    [InlineData("NaN", "--x needs a number, not 'NaN'.")]
    [InlineData("Infinity", "--x needs a number, not 'Infinity'.")]
    [InlineData("11", "--x must be between 0 and 10.")]
    [InlineData("-1", "--x must be between 0 and 10.")]
    public void TryGetBoundedDouble_RefusesBadValues(string text, string message)
    {
        SubcommandArguments.TryParse(["--x", text], ["--x"], [], out var parsed, out _);

        Assert.False(parsed.TryGetBoundedDouble("--x", 0, 10, 1, out _, out var problem));
        Assert.Equal(message, problem);
    }
}
