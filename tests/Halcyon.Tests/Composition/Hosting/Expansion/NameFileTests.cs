using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class NameFileTests
{
    private static Func<string, TextReader> Files(string text) => _ => new StringReader(text);

    private static Func<string, TextReader> Unopenable => _ => throw new InvalidOperationException("The file must not be opened.");

    [Fact]
    public void Expand_WithoutAFileMarker_ReturnsTheArgumentsWithoutOpeningAnything()
    {
        var args = new[] { "--name", "Ada", "--style", "formal" };

        var result = NameFile.Expand(args, Unopenable);

        Assert.Same(args, result.Args);
        Assert.Null(result.Problem);
    }

    [Theory]
    [InlineData("--name", "@")]
    [InlineData("--style", "@names.txt")]
    public void Expand_IgnoresALoneAtSignAndOtherOptions(string option, string value) =>
        Assert.Equal([option, value], NameFile.Expand([option, value], Unopenable).Args);

    [Fact]
    public void Expand_ReplacesTheMarkerWithTheFilesNonBlankLinesTrimmed()
    {
        string? opened = null;
        var result = NameFile.Expand(["--style", "formal", "--name", "@guests.txt"], path => { opened = path; return new StringReader("  Ada \n\nGrace\n   \nLinus"); });

        Assert.Equal("guests.txt", opened);
        Assert.Equal(["--style", "formal", "--name", "Ada,Grace,Linus"], result.Args);
    }

    [Fact]
    public void Expand_WithAnEmptyFile_LeavesABlankValueForTheParserToRefuse() =>
        Assert.Equal(["--name", ""], NameFile.Expand(["--name", "@empty"], Files("\n\n")).Args);

    [Theory]
    [InlineData(typeof(FileNotFoundException))]
    [InlineData(typeof(UnauthorizedAccessException))]
    [InlineData(typeof(DirectoryNotFoundException))]
    public void Expand_WithAnUnreadableFile_SaysSo(Type failure)
    {
        var result = NameFile.Expand(["--name", "@g.txt"], _ => throw (Exception)Activator.CreateInstance(failure, "nope")!);

        Assert.Null(result.Args);
        Assert.Equal("cannot read the names file 'g.txt': nope", result.Problem);
    }

    [Fact]
    public void Expand_ReplacesAnExcludeFileToo()
    {
        var opened = new List<string>();
        var result = NameFile.Expand(["--name", "@guests", "--exclude", "@blocked"], path => { opened.Add(path); return new StringReader(path == "guests" ? "Ada\nGrace\nZed" : " Zed \n\nBob"); });

        Assert.Equal(["guests", "blocked"], opened);
        Assert.Equal(["--name", "Ada,Grace,Zed", "--exclude", "Zed,Bob"], result.Args);
    }

    [Fact]
    public void Expand_ReplacesAnOnlyFileAndLeavesAnEmptyOneBlank()
    {
        Assert.Equal(["--only", "Ada,Bob"], NameFile.Expand(["--only", "@allowed"], Files("Ada\n\nBob")).Args);
        Assert.Equal(["--only", ""], NameFile.Expand(["--only", "@allowed"], Files("")).Args);
    }

    [Fact]
    public void Expand_WithAnEmptyExcludeFile_ExcludesNobodyByDroppingTheOption() =>
        Assert.Equal(["--name", "Ada", "--style", "formal"], NameFile.Expand(["--name", "Ada", "--exclude", "@none", "--style", "formal"], Files("\n \n")).Args);

    [Fact]
    public void Expand_WithAnUnreadableExcludeFile_SaysSo()
    {
        var result = NameFile.Expand(["--exclude", "@b.txt"], _ => throw new FileNotFoundException("nope"));

        Assert.Equal("cannot read the names file 'b.txt': nope", result.Problem);
    }

    [Fact]
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NameFile.Expand(null!, Unopenable));
        Assert.Throws<ArgumentNullException>(() => NameFile.Expand([], null!));
    }
}
