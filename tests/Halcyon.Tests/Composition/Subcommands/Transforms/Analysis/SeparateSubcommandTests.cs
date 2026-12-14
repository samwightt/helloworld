using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SeparateSubcommandTests
{
    private const string Data = "1 1 cat\n1 2 cat\n2 1 cat\n2 2 cat\n6 6 dog\n6 7 dog\n7 6 dog\n7 7 dog\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new SeparateSubcommand(), args, input);

    [Fact]
    public void ItDrawsTheLineAndReportsAccuracy()
    {
        var (code, output, _) = Run(Data, "--height", "10", "--width", "30");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("o = cat (dotted side), x = dog (blank side)", output);
        Assert.Contains("line: ", output);
        Assert.Contains("100% of the points are on the right side after 800 pass(es)", output);
    }

    [Fact]
    public void ThePerceptronCanBeChosen() => Assert.Matches(@"100% of the points are on the right side after \d pass\(es\)", Run(Data, "--method", "perceptron").Out);

    [Theory]
    [InlineData("")]
    [InlineData("1 2 a\n")]
    [InlineData("1 2 a\n3 4 b\n5 6 c\n")]
    public void BadDataIsRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--method", "svm")]
    [InlineData("--width", "9")]
    [InlineData("--height", "101")]
    public void BadOptionsAreRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(Data, args).Code);
}
