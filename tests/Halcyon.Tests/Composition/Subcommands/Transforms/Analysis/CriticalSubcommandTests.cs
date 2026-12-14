using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class CriticalSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new CriticalSubcommand(), args, input);

    private const string Project = "design 3\nbuild 5 : design\ndocs 2 : design\ntest 2 : build\nrelease 1 : test docs\n";

    [Fact]
    public void ItPrintsTheScheduleAndTheCriticalPath()
    {
        var (code, output, _) = Run(Project);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("task     start  finish  slack", lines[0]);
        Assert.Contains(lines, l => l.StartsWith("docs ") && l.EndsWith("    5"));
        Assert.Contains(lines, l => l.StartsWith("build") && l.EndsWith("critical"));
        Assert.Equal("project length 11; critical path: design -> build -> test -> release", lines[^1]);
    }

    [Fact]
    public void ChartDrawsABarPerTask()
    {
        var lines = Run(Project, "--chart", "--width", "22").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(1 + 5 + 5 + 1, lines.Length);
        Assert.Equal("design   ######", lines[6]);
        Assert.Equal("build          ##########", lines[7]);
        Assert.Equal("docs           ====", lines[8]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a 1 : ghost")]
    [InlineData("a 1 : b\nb 1 : a")]
    [InlineData("a one")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadWidthExitsTwo() => Assert.Equal(ExitCode.Of(2), Run(Project, "--width", "5").Code);
}
