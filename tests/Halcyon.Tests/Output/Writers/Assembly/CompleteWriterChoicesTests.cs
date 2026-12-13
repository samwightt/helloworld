using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;

namespace Halcyon.Tests.Output.Writers.Assembly;

public class CompleteWriterChoicesTests
{
    private sealed class Sink(List<string> lines) : ILineSink
    {
        public void WriteLine(string line) => lines.Add(line);
    }

    [Fact]
    public void ToTextWriter_WritesGreetingsWithTheLayoutToTheOutput()
    {
        var lines = new List<string>();

        CompleteWriterChoices.Of(new Sink(lines), GreetingLayout.Classic).ToTextWriter().Write(Greeting.HelloWorld);

        Assert.Equal(["Hello, World!"], lines);
    }

    [Fact]
    public void Of_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => CompleteWriterChoices.Of(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => CompleteWriterChoices.Of(new Sink([]), null!));
    }

    [Fact]
    public void ToComplete_OfFullChoices_BuildsAWorkingWriter()
    {
        var lines = new List<string>();

        WriterChoices.Of(new Sink(lines), GreetingLayout.Classic).ToComplete().ToTextWriter().Write(Greeting.HelloWorld);

        Assert.Equal(["Hello, World!"], lines);
    }

    [Fact]
    public void ToComplete_WithoutAnOutput_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            WriterChoices.None.LaidOutBy(GreetingLayout.Classic).ToComplete());

    [Fact]
    public void ToComplete_WithoutALayout_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            WriterChoices.None.WritingTo(new Sink([])).ToComplete());
}
