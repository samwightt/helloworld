using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class BrainfuckSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new BrainfuckSubcommand(), args, input, files);

    [Fact]
    public void ItRunsAProgramFromStandardInput()
    {
        var (code, output, _) = Run([], new string('+', 72) + ".");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("H", output);
    }

    [Fact]
    public void InputFeedsTheProgram() => Assert.Equal("hi", Run(["--input", "hi"], ",[.,]").Out);

    [Fact]
    public void ItRunsAProgramFromAFile() => Assert.Equal("A", Run(["prog.bf"], "", new() { ["prog.bf"] = new string('+', 65) + "." }).Out);

    [Fact]
    public void EmitWritesAProgramThatRoundTrips()
    {
        var program = Run(["--emit"], "Hello\n").Out.Trim();

        Assert.Equal("Hello", Run([], program).Out);
    }

    [Fact]
    public void ARunawayProgramFailsAtTheStepLimit()
    {
        var (code, _, error) = Run(["--max-steps", "50"], "+[]");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("50 steps", error);
    }

    [Fact]
    public void ABadProgramFails()
    {
        var (code, _, error) = Run([], "[[]");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("Unmatched", error);
    }

    [Fact]
    public void ItRefusesABadStepLimit()
    {
        var (code, _, error) = Run(["--max-steps", "0"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon brainfuck", error);
    }
}
