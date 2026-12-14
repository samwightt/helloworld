using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ClusterSubcommandTests
{
    private const string Blobs = "0 0\n0.5 0.2\n0.2 0.4\n10 10\n10.4 9.8\n9.7 10.3\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ClusterSubcommand(), args, input);

    [Fact]
    public void ItGroupsTwoBlobs()
    {
        var (code, output, _) = Run(Blobs, "-k", "2", "--width", "30", "--height", "10");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("1: 3 points around", output);
        Assert.Contains("2: 3 points around", output);
        Assert.Contains("k = 2, sum of squares", output);
    }

    [Fact]
    public void TheElbowListsEachK()
    {
        var output = Run(Blobs, "--elbow").Out;

        Assert.Contains("k=1 |", output);
        Assert.Contains("k=6 |", output);
        Assert.DoesNotContain("k=7", output);
        Assert.Contains("pick k where", output);
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run(Blobs, "--seed", "4").Out, Run(Blobs, "--seed", "4").Out);

    [Theory]
    [InlineData("", "-k", "2")]
    [InlineData("1 2 3\n", "-k", "1")]
    [InlineData("a b\n", "-k", "1")]
    [InlineData("0 0\n1 1\n", "-k", "3")]
    [InlineData("0 0\n1 1\n", "-k", "10")]
    [InlineData("0 0\n1 1\n", "--width", "3")]
    public void BadInputIsRefused(string input, params string[] args) => Assert.Equal(ExitCode.Of(2), Run(input, args).Code);
}
