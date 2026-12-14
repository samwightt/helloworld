using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class BannerClockTests
{
    private static DateTime Moment => new(2026, 12, 14, 9, 5, 0);

    [Theory]
    [InlineData("--header", "Run of {date}", "Run of 2026-12-14")]
    [InlineData("--footer", "Done at {time}", "Done at 09:05")]
    [InlineData("--footer", "{date} {time} {date}", "2026-12-14 09:05 2026-12-14")]
    [InlineData("--header", "{{date}}", "{{date}}")]
    [InlineData("--header", "{{{date}}}", "{{2026-12-14}}")]
    [InlineData("--header", "{count} of {date}", "{count} of 2026-12-14")]
    [InlineData("--header", "{weekday} {year}", "Monday 2026")]
    [InlineData("--header", "{day} {month} {year}", "14 December 2026")]
    [InlineData("--footer", "{{weekday}} {weekday}", "{{weekday}} Monday")]
    public void Expand_FillsTheClockPlaceholdersOfABanner(string option, string text, string expected) =>
        Assert.Equal([option, expected, "--name", "Ada"], BannerClock.Expand([option, text, "--name", "Ada"], () => Moment));

    [Fact]
    public void Expand_ReadsTheClockOnceForAllTheBanners()
    {
        var reads = 0;
        var result = BannerClock.Expand(["--header", "{time}", "--footer", "{time}"], () => { reads++; return Moment; });

        Assert.Equal(["--header", "09:05", "--footer", "09:05"], result);
        Assert.Equal(1, reads);
    }

    [Fact]
    public void Expand_LeavesOtherOptionsAndPlainBannersAloneWithoutReadingTheClock()
    {
        var args = new[] { "--name", "{date}", "--header", "plain", "--footer", "{count}" };

        Assert.Same(args, BannerClock.Expand(args, () => throw new InvalidOperationException("The clock must not be read.")));
    }

    [Fact]
    public void Expand_WithNoArgumentsOrATrailingOption_ReturnsThem()
    {
        Assert.Empty(BannerClock.Expand([], () => throw new InvalidOperationException()));
        Assert.Equal(["--header"], BannerClock.Expand(["--header"], () => throw new InvalidOperationException()));
    }

    [Fact]
    public void Expand_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => BannerClock.Expand(null!, () => Moment)).ParamName);
        Assert.Equal("now", Assert.Throws<ArgumentNullException>(() => BannerClock.Expand([], null!)).ParamName);
    }
}
