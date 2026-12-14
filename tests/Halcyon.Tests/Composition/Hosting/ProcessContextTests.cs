using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Hosting;

[Collection("Console")]
public class ProcessContextTests
{
    private static ProcessContext Sample() =>
        new(_ => null, TextReader.Null, () => DateTime.MinValue, (_, _) => TextWriter.Null, _ => TextReader.Null);

    [Fact]
    public void WithEnvironment_ChangesOnlyTheEnvironment()
    {
        Func<string, string?> environment = _ => "x";
        var changed = Sample().WithEnvironment(environment);

        Assert.Same(environment, changed.Environment);
        Assert.Same(TextReader.Null, changed.Input);
    }

    [Fact]
    public void WithInput_ChangesOnlyTheInput()
    {
        var input = new StringReader("Ada");
        var changed = Sample().WithInput(input);

        Assert.Same(input, changed.Input);
        Assert.Equal(DateTime.MinValue, changed.Now());
    }

    [Fact]
    public void WithClock_ChangesOnlyTheClock() =>
        Assert.Equal(DateTime.MaxValue, Sample().WithClock(() => DateTime.MaxValue).Now());

    [Fact]
    public void WithOutputOpener_ChangesOnlyTheOpener()
    {
        var writer = new StringWriter();

        Assert.Same(writer, Sample().WithOutputOpener((_, _) => writer).OpenOutput("any", false));
    }

    [Fact]
    public void WithFileReader_ChangesOnlyTheFileReader()
    {
        var reader = new StringReader("style=formal");

        Assert.Same(reader, Sample().WithFileReader(_ => reader).OpenInputFile("any"));
        Assert.Same(TextReader.Null, Sample().WithFileReader(_ => reader).Input);
    }

    [Fact]
    public void Real_ReadsFilesFromDisk()
    {
        var path = Path.Combine(Path.GetTempPath(), $"halcyon-{Guid.NewGuid():N}.cfg");
        try
        {
            File.WriteAllText(path, "name=Ada");
            using var reader = ProcessContext.Real.OpenInputFile(path);

            Assert.Equal("name=Ada", reader.ReadToEnd());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Real_ReadsTheProcessEnvironmentAndTheCurrentConsoleInput()
    {
        var originalIn = Console.In;
        try
        {
            Console.SetIn(new StringReader("from the swapped console"));

            Assert.Equal("from the swapped console", ProcessContext.Real.Input.ReadLine());
            Assert.Null(ProcessContext.Real.Environment("HALCYON_SURELY_NOT_SET_ANYWHERE"));
            Assert.InRange(ProcessContext.Real.Now(), DateTime.Now.AddMinutes(-1), DateTime.Now.AddMinutes(1));
        }
        finally
        {
            Console.SetIn(originalIn);
        }
    }

    [Fact]
    public void Real_AppendsToWhatWasThereWhenAsked()
    {
        var path = Path.Combine(Path.GetTempPath(), $"halcyon-{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllText(path, "old ");
            using (var writer = ProcessContext.Real.OpenOutput(path, true))
            {
                writer.Write("new");
            }

            Assert.Equal("old new", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Real_OpensFilesForWritingWithoutAByteOrderMark_ReplacingWhatWasThere()
    {
        var path = Path.Combine(Path.GetTempPath(), $"halcyon-{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllText(path, "old contents that are longer than the new ones");
            using (var writer = ProcessContext.Real.OpenOutput(path, false))
            {
                writer.Write("new");
            }

            Assert.Equal([(byte)'n', (byte)'e', (byte)'w'], File.ReadAllBytes(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
