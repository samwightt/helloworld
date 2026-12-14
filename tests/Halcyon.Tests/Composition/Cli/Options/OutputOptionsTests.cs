using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class OutputOptionsTests
{
    private static (bool Ok, OutputOptions.Destination Destination, string? Problem) Read(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = OutputOptions.TryRead(values, out var destination, out var problem);
        return (ok, destination, problem);
    }

    [Fact]
    public void TryRead_WithNoOptions_IsTheScreen()
    {
        var (ok, destination, problem) = Read();

        Assert.True(ok);
        Assert.Null(problem);
        Assert.Equal(OutputTarget.Screen, destination.Target);
        Assert.False(destination.ToStandardError);
    }

    [Fact]
    public void TryRead_WithADash_IsTheScreen() =>
        Assert.Equal(OutputTarget.Screen, Read("--output", "-").Destination.Target);

    [Fact]
    public void TryRead_WithAFile_ReplacesItByDefault() =>
        Assert.Equal(OutputTarget.File("o.txt"), Read("--output", "o.txt").Destination.Target);

    [Fact]
    public void TryRead_WithAnAppendMode_AppendsToTheFile() =>
        Assert.Equal(OutputTarget.File("o.txt", true), Read("--output", "o.txt", "--output-mode", "append").Destination.Target);

    [Fact]
    public void TryRead_WithTheErrorStream_SendsTheScreenToStandardError() =>
        Assert.True(Read("--stream", "stderr").Destination.ToStandardError);

    [Fact]
    public void TryRead_WithAStreamAndAFileInADryRun_IsAllowed() =>
        Assert.True(Read("--stream", "stderr", "--output", "o.txt", "--dry-run", "").Ok);

    [Fact]
    public void TryRead_WithAStreamAndAFile_IsRefused() =>
        Assert.Equal("--stream picks a screen stream, but --output sends the greetings to a file; leave one out.", Read("--stream", "stderr", "--output", "o.txt").Problem);

    [Theory]
    [InlineData("--output-mode", "append")]
    public void TryRead_WithAModeAndNoFile_IsRefused(string option, string value) =>
        Assert.Equal("--output-mode needs --output with a file, to say which file to append.", Read(option, value).Problem);

    [Fact]
    public void TryRead_WithAnUnknownModeOrStream_ListsTheChoices()
    {
        Assert.StartsWith("Unknown output mode 'merge'. Choose one of:", Read("--output", "o.txt", "--output-mode", "merge").Problem);
        Assert.StartsWith("Unknown stream 'stdin'. Choose one of:", Read("--stream", "stdin").Problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => OutputOptions.TryRead(null!, out _, out _));
}
