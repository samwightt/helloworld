using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class RegressSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new RegressSubcommand(), args, input);

    private static string Plane => string.Join('\n', Enumerable.Range(0, 20).Select(i => $"{1 + (2 * i) + (3 * (i % 4))} {i} {i % 4}"));

    [Fact]
    public void ItPrintsTheCoefficientTable()
    {
        var (code, output, _) = Run(Plane);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("term ", lines[0]);
        Assert.StartsWith("intercept", lines[1]);
        Assert.Contains("1 ", lines[1]);
        Assert.StartsWith("x1", lines[2]);
        Assert.StartsWith("x2", lines[3]);
        Assert.StartsWith("R-squared 1 (adjusted 1);", lines[4]);
    }

    [Fact]
    public void AtPredicts() => Assert.Contains("at 10 2: 27", Run(Plane, "--at", "10 2").Out);

    [Fact]
    public void AnAtWithTheWrongWidthExitsTwo() => Assert.Equal(ExitCode.Of(2), Run(Plane, "--at", "10").Code);

    [Fact]
    public void ABadAtExitsTwo() => Assert.Equal(ExitCode.Of(2), Run(Plane, "--at", "a b").Code);

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n3")]
    [InlineData("1 2\n2 4")]
    [InlineData("1 1 2\n2 2 4\n3 3 6\n4 4 8")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
