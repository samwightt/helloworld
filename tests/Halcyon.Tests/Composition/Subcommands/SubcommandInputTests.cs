using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Hosting;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands.Generators.Games;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands;

public class SubcommandInputTests
{
    private static SubcommandIo Io(string input = "", Func<string, TextReader>? open = null) =>
        new(TextWriter.Null, TextWriter.Null, ProcessContext.Real.WithInput(new StringReader(input)).WithFileReader(open ?? (path => throw new FileNotFoundException(path))));

    [Fact]
    public void Dash_ReadsStandardInput() =>
        Assert.Equal("from stdin", SubcommandInput.Read(Io("from stdin"), SubcommandInput.Standard));

    [Fact]
    public void APath_ReadsThatFile() =>
        Assert.Equal("file text", SubcommandInput.Read(Io("ignored", path => new StringReader(path == "a.txt" ? "file text" : "")), "a.txt"));

    [Fact]
    public void AMissingFile_ThrowsAnUnreadableFailure()
    {
        var failure = Assert.Throws<FileNotFoundException>(() => SubcommandInput.Read(Io(), "gone.txt"));

        Assert.True(SubcommandInput.IsUnreadable(failure));
    }

    [Theory]
    [InlineData(typeof(IOException), true)]
    [InlineData(typeof(UnauthorizedAccessException), true)]
    [InlineData(typeof(ArgumentException), true)]
    [InlineData(typeof(NotSupportedException), true)]
    [InlineData(typeof(InvalidOperationException), false)]
    public void IsUnreadable_RecognisesFileErrorsOnly(Type type, bool expected) =>
        Assert.Equal(expected, SubcommandInput.IsUnreadable((Exception)Activator.CreateInstance(type)!));

    [Fact]
    public void Read_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => SubcommandInput.Read(null!, "-"));
        Assert.Throws<ArgumentNullException>(() => SubcommandInput.Read(Io(), null!));
    }

    [Fact]
    public void Describing_AnArgumentException_DropsTheParameterSuffix() => Assert.Equal("bad thing", SubcommandCatalog.Describe(new ArgumentException("bad thing", "param")));

    [Fact]
    public void Describing_AnyOtherException_KeepsTheWholeMessage() => Assert.Equal("plain", SubcommandCatalog.Describe(new FormatException("plain")));

    [Fact]
    public void RefusingAnException_DropsTheParameterSuffixAndShowsTheUsage()
    {
        var error = new StringWriter { NewLine = "\n" };
        var io = new SubcommandIo(TextWriter.Null, error, ProcessContext.Real);

        var code = SubcommandCatalog.Refuse(new LoremSubcommand(), io, new ArgumentException("bad thing", "param"));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.StartsWith("halcyon lorem: bad thing\nUsage: halcyon lorem", error.ToString());
        Assert.DoesNotContain("Parameter", error.ToString());
    }

    [Fact]
    public void TryRead_ReturnsTheTextOfASource()
    {
        Assert.True(SubcommandInput.TryRead("x", Io("typed"), "-", out var text));
        Assert.Equal("typed", text);
    }

    [Fact]
    public void TryRead_ReportsAnUnreadableSourceOnTheErrorStream()
    {
        var error = new StringWriter { NewLine = "\n" };
        var io = new SubcommandIo(TextWriter.Null, error, ProcessContext.Real.WithFileReader(path => throw new FileNotFoundException("no such file")));

        Assert.False(SubcommandInput.TryRead("demo", io, "gone.txt", out var text));
        Assert.Equal("", text);
        Assert.Equal("halcyon demo: cannot read 'gone.txt': no such file\n", error.ToString());
    }

    [Fact]
    public void TryRead_LetsOtherFailuresThrow() =>
        Assert.Throws<InvalidOperationException>(() => SubcommandInput.TryRead("x", Io(open: _ => throw new InvalidOperationException()), "f", out _));

    [Fact]
    public void TryRead_RejectsANullName() =>
        Assert.Throws<ArgumentNullException>(() => SubcommandInput.TryRead(null!, Io(), "-", out _));
}
