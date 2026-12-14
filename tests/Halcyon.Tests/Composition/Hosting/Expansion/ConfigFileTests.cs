using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class ConfigFileTests
{
    private static Func<string, TextReader> Files(string text) => _ => new StringReader(text);

    private static Func<string, TextReader> Unreadable => _ => throw new InvalidOperationException("The file must not be opened.");

    [Fact]
    public void Expand_WithoutConfig_ReturnsTheArgumentsWithoutOpeningAnything()
    {
        var args = new[] { "--name", "Ada" };
        var result = ConfigFile.Expand(args, Unreadable);

        Assert.Same(args, result.Args);
        Assert.Null(result.Problem);
        Assert.Null(result.Path);
    }

    [Fact]
    public void Expand_AddsTheFilesSettingsAsArgumentsAndRemovesConfig()
    {
        var result = ConfigFile.Expand(["--config", "my.cfg", "--name", "Ada"], Files("style = formal\nrepeat=2\n"));

        Assert.Equal(["--name", "Ada", "--style", "formal", "--repeat", "2"], result.Args);
        Assert.Equal("my.cfg", result.Path);
    }

    [Fact]
    public void Expand_NeverOverridesAnArgument()
    {
        var result = ConfigFile.Expand(["--style", "casual", "--config", "my.cfg"], Files("style=formal\nname=Ada"));

        Assert.Equal(["--style", "casual", "--name", "Ada"], result.Args);
    }

    [Fact]
    public void Expand_SkipsBlankLinesAndComments()
    {
        var result = ConfigFile.Expand(["--config", "c"], Files("# a comment\n\n   \n  # indented comment\nname=Ada\n"));

        Assert.Equal(["--name", "Ada"], result.Args);
    }

    [Fact]
    public void Expand_AllowsAnEmptyValueAndTrimsAroundTheEquals()
    {
        var result = ConfigFile.Expand(["--config", "c"], Files("  Terminator  =   \nprefix= > "));

        Assert.Equal(["--terminator", "", "--prefix", ">"], result.Args);
    }

    [Fact]
    public void Expand_KeepsEqualsSignsInsideTheValue() =>
        Assert.Equal(["--separator", "a=b"], ConfigFile.Expand(["--config", "c"], Files("separator=a=b")).Args);

    [Fact]
    public void Expand_WithAnEmptyFile_JustRemovesConfig() =>
        Assert.Equal(["--name", "Ada"], ConfigFile.Expand(["--name", "Ada", "--config", "c"], Files("")).Args);

    [Theory]
    [InlineData("name Ada", "c line 1: expected name=value, not 'name Ada'.")]
    [InlineData("=Ada", "c line 1: expected name=value, not '=Ada'.")]
    [InlineData("\n\ncolour=red", "c line 3: 'colour' is not a setting a config file can give.")]
    [InlineData("dry-run=yes", "c line 1: 'dry-run' is not a setting a config file can give.")]
    [InlineData("list=styles", "c line 1: 'list' is not a setting a config file can give.")]
    [InlineData("config=other", "c line 1: 'config' is not a setting a config file can give.")]
    [InlineData("name=A\nname=B", "c line 2: name is set more than once.")]
    public void Expand_NamesTheLineAtFault(string text, string problem)
    {
        var result = ConfigFile.Expand(["--config", "c"], Files(text));

        Assert.Null(result.Args);
        Assert.Equal(problem, result.Problem);
    }

    [Fact]
    public void Expand_WithConfigButNoFile_SaysAFileIsNeeded()
    {
        Assert.Equal("--config needs a file.", ConfigFile.Expand(["--config"], Unreadable).Problem);
        Assert.Equal("--config needs a file.", ConfigFile.Expand(["--config", " "], Unreadable).Problem);
    }

    [Fact]
    public void Expand_WithConfigTwice_SaysSo() =>
        Assert.Equal("--config was given more than once.", ConfigFile.Expand(["--config", "a", "--config", "b"], Unreadable).Problem);

    [Theory]
    [InlineData(typeof(FileNotFoundException))]
    [InlineData(typeof(DirectoryNotFoundException))]
    [InlineData(typeof(UnauthorizedAccessException))]
    [InlineData(typeof(ArgumentException))]
    [InlineData(typeof(NotSupportedException))]
    public void Expand_WhenTheFileCannotBeOpened_SaysWhy(Type failure)
    {
        var result = ConfigFile.Expand(["--config", "missing.cfg"], _ => throw (Exception)Activator.CreateInstance(failure, "no way")!);

        Assert.Null(result.Args);
        Assert.Equal("cannot read the config file 'missing.cfg': no way", result.Problem);
    }

    [Fact]
    public void Expand_ClosesTheFile()
    {
        var reader = new TrackingReader("name=Ada");

        ConfigFile.Expand(["--config", "c"], _ => reader);

        Assert.True(reader.Disposed);
    }

    private sealed class TrackingReader(string text) : StringReader(text)
    {
        public bool Disposed { get; private set; }

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }

    [Fact]
    public void ConfigurableOptions_AreEveryValueOptionExceptList()
    {
        Assert.Contains("--name", CommandLine.ConfigurableOptions);
        Assert.Contains("--format", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--list", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--dry-run", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--unique", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--summary", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--check", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--initials", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--first-names", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--last-names", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--oxford-comma", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--config", CommandLine.ConfigurableOptions);
        Assert.DoesNotContain("--help", CommandLine.ConfigurableOptions);
    }

    [Fact]
    public void Expand_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => ConfigFile.Expand(null!, Unreadable)).ParamName);
        Assert.Equal("open", Assert.Throws<ArgumentNullException>(() => ConfigFile.Expand([], null!)).ParamName);
    }
}
