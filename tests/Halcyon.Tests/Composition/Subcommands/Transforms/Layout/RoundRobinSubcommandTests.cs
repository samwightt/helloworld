using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class RoundRobinSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "A\nB\nC\nD\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new RoundRobinSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItWritesEveryRoundOfFixtures()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        var lines = Lines(output);
        Assert.Equal(3, lines.Count(line => line.StartsWith("Round ")));
        Assert.Equal(6, lines.Count(line => line.Contains(" vs ")));
    }

    [Fact]
    public void AnOddFieldShowsTheByes()
    {
        var lines = Lines(Run([], "A\nB\nC\n").Out);

        Assert.Equal(3, lines.Count(line => line.EndsWith("(bye)")));
    }

    [Fact]
    public void DoubleDoublesTheRounds() => Assert.Equal(6, Lines(Run(["--double"]).Out).Count(line => line.StartsWith("Round ")));

    [Fact]
    public void ASeedShufflesRepeatably()
    {
        var names = string.Join('\n', Enumerable.Range(1, 8).Select(n => $"p{n}"));

        Assert.Equal(Run(["--seed", "3"], names).Out, Run(["--seed", "3"], names).Out);
        Assert.NotEqual(Run([], names).Out, Run(["--seed", "3"], names).Out);
    }

    [Fact]
    public void ItReadsAFile() => Assert.Contains("X vs Y", Run(["names.txt"], "", new() { ["names.txt"] = "X\nY\n" }).Out);

    [Theory]
    [InlineData("")]
    [InlineData("only\n")]
    [InlineData("a\na\n")]
    public void BadFieldsFail(string input)
    {
        var (code, _, error) = Run([], input);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon roundrobin", error);
    }

    [Fact]
    public void ItRefusesABadSeed()
    {
        var (code, _, error) = Run(["--seed", "x"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon roundrobin", error);
    }
}
