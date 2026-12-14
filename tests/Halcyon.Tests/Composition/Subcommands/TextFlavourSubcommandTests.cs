using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class TextFlavourSubcommandTests
{
    private sealed class Echo : FlagTextSubcommand
    {
        public override string Name => "echo";

        public override string Summary => "Echoes the text.";

        public override string Usage => "Usage: halcyon echo [<file> | -] [--loud]";

        protected override string Flag => "--loud";

        protected override ExitCode Execute(string text, bool flag, SubcommandIo io)
        {
            io.Out.Write(flag ? text.ToUpperInvariant() : text);
            return ExitCode.Success;
        }
    }

    private sealed class Count : PlainTextSubcommand
    {
        public override string Name => "count";

        public override string Summary => "Counts characters.";

        public override string Usage => "Usage: halcyon count [<file> | -]";

        protected override ExitCode Execute(string text, SubcommandIo io)
        {
            io.Out.Write(text.Length);
            return ExitCode.Success;
        }
    }

    [Fact]
    public void AFlagTextCommandReceivesWhetherTheFlagWasGiven()
    {
        Assert.Equal("hi", SubcommandTestHost.Run(new Echo(), [], "hi").Out);
        Assert.Equal("HI", SubcommandTestHost.Run(new Echo(), ["--loud"], "hi").Out);
    }

    [Fact]
    public void AFlagTextCommandReadsAFile() =>
        Assert.Equal("FILE", SubcommandTestHost.Run(new Echo(), ["--loud", "a.txt"], "", new() { ["a.txt"] = "file" }).Out);

    [Fact]
    public void AFlagTextCommandRefusesOtherOptions() =>
        Assert.Equal(SubcommandCatalog.UsageError, SubcommandTestHost.Run(new Echo(), ["--quiet"], "hi").Code);

    [Fact]
    public void APlainTextCommandJustGetsTheText() => Assert.Equal("5", SubcommandTestHost.Run(new Count(), [], "hello").Out);

    [Fact]
    public void APlainTextCommandRefusesAnyOption() =>
        Assert.Equal(SubcommandCatalog.UsageError, SubcommandTestHost.Run(new Count(), ["--loud"], "hello").Code);
}
