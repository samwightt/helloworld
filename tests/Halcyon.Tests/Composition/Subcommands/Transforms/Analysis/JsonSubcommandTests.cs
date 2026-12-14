using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class JsonSubcommandTests
{
    private const string Sample = "{\"users\":[{\"name\":\"Ada\"}],\"n\":2}";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Sample, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new JsonSubcommand(), args, input, files);

    [Fact]
    public void ItPrettyPrintsByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("{\n  \"users\": [\n    {\n      \"name\": \"Ada\"\n    }\n  ],\n  \"n\": 2\n}\n", output.Replace("\r\n", "\n"));
    }

    [Fact]
    public void CompactWritesOneLine() => Assert.Equal(Sample + "\n", Run(["--compact"], "{ \"users\": [ {\"name\" : \"Ada\"} ], \"n\":2 }").Out);

    [Fact]
    public void PathPicksAValueAndRawUnquotesIt()
    {
        Assert.Equal("\"Ada\"\n", Run(["--path", "users[0].name"]).Out);
        Assert.Equal("Ada\n", Run(["--path", "users[0].name", "--raw"]).Out);
    }

    [Fact]
    public void KeysListsTheContents() => Assert.Equal("users\nn\n", Run(["--keys"]).Out);

    [Fact]
    public void ItReadsAFile() => Assert.Equal("2\n", Run(["f", "--path", "n"], files: new() { ["f"] = Sample }).Out);

    [Theory]
    [InlineData("--keys --compact")]
    [InlineData("--keys --raw")]
    [InlineData("--path a[")]
    [InlineData("--path")]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon json", error);
    }

    [Fact]
    public void InvalidJsonFails()
    {
        var (code, _, error) = Run([], "{");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon json: Not valid JSON", error);
    }

    [Fact]
    public void AMissingValueFails()
    {
        var (code, _, error) = Run(["--path", "users[3]"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("There is nothing at 'users[3]'.", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon json: cannot read 'nope'", error);
    }
}
