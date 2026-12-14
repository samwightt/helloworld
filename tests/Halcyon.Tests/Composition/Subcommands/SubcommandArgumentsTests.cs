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
}
