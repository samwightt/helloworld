using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

public class OptionsSubcommandTests
{
    private sealed class Echo : OptionsSubcommand<(int Times, bool Loud, IReadOnlyList<string> Tags)>
    {
        public override string Name => "echo";

        public override string Summary => "Repeats a word.";

        public override string Usage => "Usage: halcyon echo [--times <n>] [--loud] [--tag <t>]...";

        protected override IReadOnlyList<string> ValueOptions => ["--times"];

        protected override IReadOnlyList<string> FlagOptions => ["--loud"];

        protected override IReadOnlyList<string> RepeatableOptions => ["--tag"];

        public int Executions { get; private set; }

        protected override bool TryReadOptions(SubcommandArguments parsed, out (int Times, bool Loud, IReadOnlyList<string> Tags) options, out string? problem)
        {
            options = default;
            if (!parsed.TryGetBoundedNumber("--times", 1, 5, 1, out var times, out problem))
            {
                return false;
            }

            options = (times, parsed.Has("--loud"), parsed.GetAll("--tag"));
            return true;
        }

        protected override ExitCode Execute((int Times, bool Loud, IReadOnlyList<string> Tags) options, SubcommandIo io)
        {
            Executions++;
            io.Out.WriteLine(string.Join(' ', Enumerable.Repeat(options.Loud ? "HEY" : "hey", options.Times).Concat(options.Tags)));
            return ExitCode.Success;
        }
    }

    private static (ExitCode Code, string Out, string Error) Run(Echo command, params string[] args) => SubcommandTestHost.Run(command, args);

    [Fact]
    public void ItParsesValueFlagAndRepeatableOptionsAndExecutes()
    {
        var command = new Echo();

        var (code, output, _) = Run(command, "--times", "2", "--loud", "--tag", "a", "--tag", "b");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("HEY HEY a b" + Environment.NewLine, output);
        Assert.Equal(1, command.Executions);
    }

    [Fact]
    public void ItRefusesAPositionalArgumentWithoutExecuting()
    {
        var command = new Echo();

        var (code, _, error) = Run(command, "stray");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Unexpected argument 'stray'", error);
        Assert.Contains("Usage: halcyon echo", error);
        Assert.Equal(0, command.Executions);
    }

    [Fact]
    public void ItRefusesBadOptionsWithoutExecuting()
    {
        var command = new Echo();

        var (code, _, error) = Run(command, "--times", "9");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("--times must be between 1 and 5", error);
        Assert.Equal(0, command.Executions);
    }

    [Fact]
    public void ItRefusesAnUnknownOption()
    {
        var (code, _, error) = Run(new Echo(), "--nope");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon echo", error);
    }
}
