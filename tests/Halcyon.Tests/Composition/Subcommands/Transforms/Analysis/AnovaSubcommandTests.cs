using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class AnovaSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new AnovaSubcommand(), args, input);

    [Fact]
    public void TwoDifferentGroupsAreSignificant()
    {
        var (code, output, _) = Run("5.1 4.9 5.0 5.2 4.8\n6.0 6.2 5.9 6.1 6.3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("group 1: n=5 mean 5 sd 0.158", output);
        Assert.Contains("Welch t-test: t(", output);
        Assert.EndsWith("the means differ (p < 0.05)" + Environment.NewLine, output);
    }

    [Fact]
    public void ThreeGroupsUseOnlyAnova()
    {
        var output = Run("1 2 3\n2 3 4\n3 4 5").Out;

        Assert.Contains("ANOVA: F(2, 6) = 3", output);
        Assert.DoesNotContain("Welch", output);
        Assert.EndsWith("no significant difference (p >= 0.05)" + Environment.NewLine, output);
    }

    [Fact]
    public void AlphaChangesTheVerdict() => Assert.EndsWith("the means differ (p < 0.2)" + Environment.NewLine, Run("1 2 3\n2 3 4\n3 4 5", "--alpha", "0.2").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2\n3")]
    [InlineData("1 2\nx y")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadAlphaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", "--alpha", "0.9").Code);
}
