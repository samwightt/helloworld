using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;

namespace Halcyon.Tests.Output.Writers.Assembly;

public class WriterChoicesTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void ToTextWriter_WritesTheChosenLayoutToTheChosenSink()
    {
        var sink = new RecordingSink();

        WriterChoices.None.WritingTo(sink).LaidOutBy(GreetingLayout.Classic).ToTextWriter().Write(Greeting.HelloWorld);

        Assert.Equal(["Hello, World!"], sink.Lines);
    }

    [Fact]
    public void ToTextWriter_UsesTheLastLayoutChosen()
    {
        var sink = new RecordingSink();

        WriterChoices.None.WritingTo(sink).LaidOutBy(GreetingLayout.Classic).LaidOutBy(new GreetingLayout(" - ", "?")).ToTextWriter()
            .Write(Greeting.HelloWorld);

        Assert.Equal(["Hello - World?"], sink.Lines);
    }

    [Fact]
    public void ToTextWriter_NamesTheMissingOutputFirst()
    {
        var neither = Assert.Throws<InvalidOperationException>(() => WriterChoices.None.ToTextWriter());
        var noOutput = Assert.Throws<InvalidOperationException>(() => WriterChoices.None.LaidOutBy(GreetingLayout.Classic).ToTextWriter());

        Assert.Equal("A greeting writer needs an output.", neither.Message);
        Assert.Equal("A greeting writer needs an output.", noOutput.Message);
    }

    [Fact]
    public void ToTextWriter_NamesTheMissingLayout()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => WriterChoices.None.WritingTo(new RecordingSink()).ToTextWriter());

        Assert.Equal("A greeting writer needs a layout.", failure.Message);
    }

    [Fact]
    public void Steps_DoNotChangeTheChoicesTheyStartFrom()
    {
        var start = WriterChoices.None;

        start.WritingTo(new RecordingSink()).LaidOutBy(GreetingLayout.Classic);

        Assert.Throws<InvalidOperationException>(() => start.ToTextWriter());
    }

    [Fact]
    public void Steps_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => WriterChoices.None.WritingTo(null!));
        Assert.Throws<ArgumentNullException>(() => WriterChoices.None.LaidOutBy(null!));
    }

    [Fact]
    public void Of_ChoosesBothParts()
    {
        var sink = new RecordingSink();

        WriterChoices.Of(sink, GreetingLayout.Classic).ToTextWriter().Write(Greeting.HelloWorld);

        Assert.Equal(["Hello, World!"], sink.Lines);
    }

    [Fact]
    public void Of_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => WriterChoices.Of(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => WriterChoices.Of(new RecordingSink(), null!));
    }

    [Fact]
    public void ChosenOutput_IsTheSinkChosen()
    {
        var sink = new RecordingSink();

        Assert.Same(sink, WriterChoices.None.WritingTo(sink).ChosenOutput());
    }

    [Fact]
    public void ChosenLayout_IsTheLayoutChosen() =>
        Assert.Same(GreetingLayout.Classic, WriterChoices.None.LaidOutBy(GreetingLayout.Classic).ChosenLayout());

    [Fact]
    public void ChosenOutput_WithoutASink_SaysAWriterNeedsAnOutput()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => WriterChoices.None.ChosenOutput());

        Assert.Equal("A greeting writer needs an output.", thrown.Message);
    }

    [Fact]
    public void ChosenLayout_WithoutALayout_SaysAWriterNeedsALayout()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => WriterChoices.None.ChosenLayout());

        Assert.Equal("A greeting writer needs a layout.", thrown.Message);
    }
}
