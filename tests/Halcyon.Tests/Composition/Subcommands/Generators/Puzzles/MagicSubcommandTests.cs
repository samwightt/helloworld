using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class MagicSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new MagicSubcommand(), args);

    [Fact]
    public void TheDefaultIsTheLoShu() =>
        Assert.Equal(["8 1 6", "3 5 7", "4 9 2", "every row, column and diagonal adds up to 15"], Run().Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void ALargerOrderReportsItsConstant()
    {
        var output = Run("--order", "6").Out;

        Assert.Contains("adds up to 111", output);
        Assert.Equal(7, output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Theory]
    [InlineData("--order", "2")]
    [InlineData("--order", "32")]
    [InlineData("--order", "x")]
    [InlineData("3")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
