using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Editing;

public class TemplateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new TemplateSubcommand(), args, input, files);

    private static Dictionary<string, string> Files(string template, string? data = null) =>
        new() { ["t"] = template, ["d"] = data ?? "" };

    [Fact]
    public void ItFillsATemplateFromSetPairs()
    {
        var (code, output, _) = Run(["t", "--set", "who=Ada", "--set", "n=3"], files: Files("Hello {who|upper}, {n}!\n"));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello ADA, 3!\n", output);
    }

    [Fact]
    public void ItReadsTheTemplateFromStandardInput() =>
        Assert.Equal("x=1\n", Run(["-", "--set", "v=1"], "x={v}\n").Out);

    [Fact]
    public void ItMergesEveryRowOfTheDataFile() =>
        Assert.Equal("Dear Ada, London\nDear Grace, \"New York\"\n",
            Run(["t", "--data", "d"], files: Files("Dear {name}, {city}", "name,city\nAda,London\nGrace,\"\"\"New York\"\"\"\n")).Out);

    [Fact]
    public void SetValuesAreDefaultsTheDataOverrides() =>
        Assert.Equal("Ada!\nGrace!\n", Run(["t", "--data", "d", "--set", "name=Nobody", "--set", "end=!"], files: Files("{name}{end}", "name\nAda\nGrace\n")).Out);

    [Fact]
    public void ShortRowsGetEmptyValues() =>
        Assert.Equal("Ada|\n", Run(["t", "--data", "d"], files: Files("{a}|{b}", "a,b\nAda\n")).Out);

    [Fact]
    public void TheSeparatorGoesBetweenRecords() =>
        Assert.Equal("1\n--\n2\n", Run(["t", "--data", "d", "--separator", "--"], files: Files("{n}", "n\n1\n2\n")).Out);

    [Theory]
    [InlineData("")]
    [InlineData("t extra")]
    [InlineData("t --set x")]
    [InlineData("t --set =x")]
    [InlineData("t --bogus")]
    [InlineData("t --data d --data d")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' ', StringSplitOptions.RemoveEmptyEntries), files: Files("{a}", "a\n1"));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon template", error);
    }

    [Theory]
    [InlineData("{a")]
    [InlineData("{a|nope}")]
    public void BadTemplatesAreRefusedWithUsage(string template) =>
        Assert.Equal(SubcommandCatalog.UsageError, Run(["t", "--set", "a=1"], files: Files(template)).Code);

    [Fact]
    public void AVariableWithNoValueIsRefused()
    {
        var (code, _, error) = Run(["t", "--set", "a=1"], files: Files("{a} {b}"));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("No value for 'b'", error);
    }

    [Fact]
    public void ADataFileNeedsRows()
    {
        var (code, _, error) = Run(["t", "--data", "d"], files: Files("{a}", "a\n"));

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("needs a header row and at least one data row", error);
    }

    [Fact]
    public void UnreadableAndMalformedFilesFail()
    {
        Assert.Equal(ExitCode.Failure, Run(["nope", "--set", "a=1"], files: Files("")).Code);
        Assert.Contains("--data:", Run(["t", "--data", "d"], files: Files("{a}", "\"open")).Error);
        Assert.Equal(ExitCode.Failure, Run(["t", "--data", "nope"], files: Files("{a}")).Code);
    }
}
