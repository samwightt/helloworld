using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class SampsizeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SampsizeSubcommand(), args);

    [Fact]
    public void ItGivesTheVisitorsNeeded()
    {
        var (code, output, _) = Run("--baseline", "0.1", "--lift", "0.2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("to detect 10% -> 12% (+20% lift) with 95% confidence and 80% power:", output);
        Assert.Contains("3,841 visitors per group, 7,682 in total", output);
        Assert.DoesNotContain("day(s)", output);
    }

    [Fact]
    public void DailyTrafficGivesTheDuration() => Assert.Contains("at 1,000 visitors a day split evenly, that takes 8 day(s)", Run("--baseline", "0.1", "--lift", "0.2", "--daily", "1000").Out);

    [Fact]
    public void PowerAndConfidenceCanBeChosen() => Assert.Contains("41,813 visitors per group", Run("--baseline", "0.05", "--lift", "0.1", "--power", "0.9").Out);

    [Fact]
    public void ANegativeLiftIsAccepted() => Assert.Contains("(-10% lift)", Run("--baseline", "0.1", "--lift", "-0.1").Out);

    [Theory]
    [InlineData("--lift", "0.2")]
    [InlineData("--baseline", "0.1")]
    [InlineData("--baseline", "0", "--lift", "0.2")]
    [InlineData("--baseline", "1", "--lift", "0.2")]
    [InlineData("--baseline", "0.1", "--lift", "0")]
    [InlineData("--baseline", "0.6", "--lift", "1")]
    [InlineData("--baseline", "0.1", "--lift", "0.2", "--alpha", "0.6")]
    [InlineData("--baseline", "0.1", "--lift", "0.2", "--power", "1")]
    [InlineData("--baseline", "0.1", "--lift", "0.2", "--daily", "0")]
    [InlineData("--baseline", "x", "--lift", "0.2")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
