using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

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
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NameFile.Expand(null!, Unopenable));
        Assert.Throws<ArgumentNullException>(() => NameFile.Expand([], null!));
    }
}
