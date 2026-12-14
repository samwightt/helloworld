using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class BezierSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BezierSubcommand(), args);

    [Fact]
    public void ItDrawsTheCurveWithADescription()
    {
        var (code, output, _) = Run("0,0", "1,3", "4,3", "5,0", "--width", "40", "--height", "12");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(13, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("degree 3, length 7.191", output);
    }

    [Fact]
    public void AtReportsOnePoint() => Assert.Equal("1,1" + Environment.NewLine, Run("0,0", "1,2", "2,0", "--at", "0.5").Out);

    [Fact]
    public void SamplesListPointsAlongTheCurve() => Assert.Equal(["0,0", "0.5,0.5", "1,1"], Run("0,0", "1,1", "--samples", "3").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void NegativeCoordinatesAfterTheSeparatorAreAccepted() => Assert.Equal("0,1" + Environment.NewLine, Run("--at", "0.5", "--", "-1,0", "0,2", "1,0").Out);

    [Theory]
    [InlineData("0,0")]
    [InlineData("0,0", "1;1")]
    [InlineData("0,0", "1,1", "--at", "2")]
    [InlineData("0,0", "1,1", "--samples", "1")]
    [InlineData("0,0", "1,1", "--width", "2")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);

    [Fact]
    public void NoPointsAreRefused() => Assert.Equal(ExitCode.Of(2), Run().Code);
}
