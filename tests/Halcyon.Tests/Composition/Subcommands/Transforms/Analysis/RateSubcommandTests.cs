using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class RateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new RateSubcommand(), args, input);

    [Fact]
    public void ItPrintsATableAndAPrediction()
    {
        var (code, output, _) = Run("ann bob\nann cy\nbob cy\n");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("#   player  rating  games  W-D-L", lines[0]);
        Assert.StartsWith("1   ann ", lines[1]);
        Assert.EndsWith("2-0-0", lines[1]);
        Assert.StartsWith("3   cy ", lines[3]);
        Assert.StartsWith("ann is expected to beat cy ", lines[4]);
    }

    [Fact]
    public void BradleyTerryCanBeChosen() => Assert.Equal(ExitCode.Success, Run("ann bob\nbob ann\nann cy", "--method", "bt").Code);

    [Fact]
    public void KChangesTheSpread() => Assert.NotEqual(Run("ann bob", "-k", "10").Out, Run("ann bob", "-k", "40").Out);

    [Fact]
    public void ASinglePlayerPairHasAPrediction() => Assert.Contains("expected to beat bob", Run("ann bob").Out);

    [Theory]
    [InlineData("")]
    [InlineData("ann ann")]
    [InlineData("ann bob tie")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--method", "glicko")]
    [InlineData("-k", "0")]
    [InlineData("--start", "-5")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("ann bob", option, value).Code);
}
