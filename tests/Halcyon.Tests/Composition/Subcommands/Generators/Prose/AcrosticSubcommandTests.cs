using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class AcrosticSubcommandTests
{
    private const string Sample = "apple banana cherry apple banana cherry date apple";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Sample, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new AcrosticSubcommand(), args, input, files);

    [Fact]
    public void ItSpellsTheWordFromAStandardInputSample()
    {
        var (code, output, _) = Run(["bad", "-", "--words", "2", "--seed", "1"]);
        var lines = output.TrimEnd('\n').Split('\n');

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("bad", string.Concat(lines.Select(line => line[0])));
    }

    [Fact]
    public void ItReadsASampleFileAndIsReproducible()
    {
        var files = new Dictionary<string, string> { ["s"] = Sample };

        Assert.Equal(Run(["cab", "s", "--seed", "3"], files: files).Out, Run(["cab", "s", "--seed", "3"], files: files).Out);
    }

    [Fact]
    public void WithoutASampleItUsesTheBuiltInOne()
    {
        var (code, output, _) = Run(["lorem", "--seed", "2"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("lorem", string.Concat(output.TrimEnd('\n').Split('\n').Select(line => line[0])));
    }

    [Fact]
    public void WordsAndOrderAreHonoured()
    {
        var lines = Run(["ab", "-", "--words", "4", "--order", "2", "--seed", "1"]).Out.TrimEnd('\n').Split('\n');

        Assert.All(lines, line => Assert.Equal(4, line.Split(' ').Length));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a b c")]
    [InlineData("zzz -")]
    [InlineData("12 -")]
    [InlineData("a - --words 0")]
    [InlineData("a - --order 9")]
    [InlineData("a - --seed x")]
    [InlineData("a - --bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon acrostic", error);
    }

    [Fact]
    public void AMissingSampleFails()
    {
        var (code, _, error) = Run(["a", "nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon acrostic: cannot read 'nope'", error);
    }
}
