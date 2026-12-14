using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class TextInputSubcommandTests
{
    private sealed class Shout : TextInputSubcommand<int>
    {
        public override string Name => "shout";

        public override string Summary => "Repeats the text.";

        public override string Usage => "Usage: halcyon shout [<file> | -] [--times <n>] [--quiet]";

        protected override IReadOnlyList<string> ValueOptions => ["--times"];

        protected override IReadOnlyList<string> FlagOptions => ["--quiet"];

        public List<string> Steps { get; } = [];

        protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem)
        {
            Steps.Add("options");
            return parsed.TryGetBoundedNumber("--times", 1, 5, 1, out options, out problem);
        }

        protected override ExitCode Execute(int options, string text, SubcommandIo io)
        {
            Steps.Add("execute");
            io.Out.Write(string.Concat(Enumerable.Repeat(text, options)));
            return text == "boom" ? ExitCode.Of(7) : ExitCode.Success;
        }
    }

    private static (ExitCode Code, string Out, string Error) Run(Shout command, string[] args, string input = "hi", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(command, args, input, files);

    [Fact]
    public void ItReadsStandardInputByDefaultAndHandsItToExecute()
    {
        var (code, output, _) = Run(new Shout(), ["--times", "2"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("hihi", output);
    }

    [Fact]
    public void ItReadsAFileOrDashInstead()
    {
        Assert.Equal("file", Run(new Shout(), ["f.txt"], "ignored", new() { ["f.txt"] = "file" }).Out);
        Assert.Equal("piped", Run(new Shout(), ["-"], "piped").Out);
    }

    [Fact]
    public void ItReadsTheOptionsBeforeExecuting()
    {
        var command = new Shout();

        Run(command, []);

        Assert.Equal(["options", "execute"], command.Steps);
    }

    [Fact]
    public void ABadOptionIsRefusedWithTheUsageAndNeverExecutes()
    {
        var command = new Shout();

        var (code, _, error) = Run(command, ["--times", "9"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon shout", error);
        Assert.Equal(["options"], command.Steps);
    }

    [Fact]
    public void AnUnknownOptionIsRefusedBeforeTheOptionsAreRead()
    {
        var command = new Shout();

        Assert.Equal(SubcommandCatalog.UsageError, Run(command, ["--bogus"]).Code);
        Assert.Empty(command.Steps);
    }

    [Fact]
    public void ADeclaredFlagIsAccepted() => Assert.Equal(ExitCode.Success, Run(new Shout(), ["--quiet"]).Code);

    [Fact]
    public void AnExtraPositionalIsRefused()
    {
        var (code, _, error) = Run(new Shout(), ["a.txt", "b.txt"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Unexpected argument 'b.txt'", error);
    }

    [Fact]
    public void AnUnreadableSourceFailsWithoutExecuting()
    {
        var command = new Shout();

        var (code, _, error) = Run(command, ["missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon shout: cannot read 'missing.txt'", error);
        Assert.Equal(["options"], command.Steps);
    }

    [Fact]
    public void ItReturnsTheExitCodeExecuteChose() => Assert.Equal(ExitCode.Of(7), Run(new Shout(), [], "boom").Code);
}
