using Halcyon.Domain;
using Halcyon.Output.Failures;
using Halcyon.Output.Formatting.Channels;

namespace Halcyon.Tests.Output.Failures;

public class OutputFailureTests
{
    private static FormattingException Formatting(Exception cause) => new(new object(), "x", cause);

    [Fact]
    public void Steps_CountsEachNestedOutputFailure()
    {
        var one = Formatting(new IOException());
        var two = new GreetingWriteException(Greeting.HelloWorld, one);
        var three = new GreetingWriteException(Greeting.HelloWorld, two);

        Assert.Equal(1, one.Steps);
        Assert.Equal(2, two.Steps);
        Assert.Equal(3, three.Steps);
    }

    [Fact]
    public void Dresses_AcceptsOrdinaryFailuresAndOtherStepsFailures()
    {
        Assert.True(OutputFailure.Dresses<FormattingException>(new IOException()));
        Assert.True(OutputFailure.Dresses<GreetingWriteException>(Formatting(new IOException())));
    }

    [Fact]
    public void Dresses_RefusesItsOwnKindFatalAndCancellation()
    {
        Assert.False(OutputFailure.Dresses<FormattingException>(Formatting(new IOException())));
        Assert.False(OutputFailure.Dresses<FormattingException>(new OutOfMemoryException()));
        Assert.False(OutputFailure.Dresses<FormattingException>(new OperationCanceledException()));
    }

    [Fact]
    public void Dresses_RefusesAFailureThatHasPassedThroughTooManySteps()
    {
        Exception failure = new IOException();
        for (var step = 0; step < OutputFailure.MostSteps; step++)
        {
            failure = step % 2 == 0 ? Formatting(failure) : new GreetingWriteException(Greeting.HelloWorld, failure);
        }

        Assert.Equal(OutputFailure.MostSteps, ((OutputFailure)failure).Steps);
        Assert.False(OutputFailure.Dresses<FormattingException>(failure));
        Assert.False(OutputFailure.Dresses<GreetingWriteException>(failure));
        Assert.True(OutputFailure.Dresses<GreetingWriteException>(Formatting(new IOException())));
    }

    [Fact]
    public void Dresses_RefusesNull() =>
        Assert.Throws<ArgumentNullException>(() => OutputFailure.Dresses<FormattingException>(null!));

    [Fact]
    public void Constructor_RefusesANullCause() =>
        Assert.Throws<ArgumentNullException>(() => Formatting(null!));
}

public class OutputFailureMessageTests
{
    [Fact]
    public void Message_IsUnchangedForTheFirstStep() =>
        Assert.Equal("Could not write the greeting \"Hello World\"", new GreetingWriteException(Greeting.HelloWorld, new IOException()).Message);

    [Fact]
    public void Message_SaysHowDeepANestedStepIs()
    {
        var inner = new FormattingException(new object(), "x", new IOException());
        var outer = new GreetingWriteException(Greeting.HelloWorld, inner);
        var third = new GreetingWriteException(Greeting.HelloWorld, outer);

        Assert.EndsWith("(step 2 of the output set-up, inside formatting a line)", outer.Message);
        Assert.EndsWith("(step 3 of the output set-up, inside writing a greeting)", third.Message);
    }

    [Fact]
    public void Message_NamesWhatEachKindOfStepWasDoing()
    {
        var cause = new IOException();
        var pair = new Halcyon.Output.Terminals.Streams.StreamPair(new StringWriter(), new StringWriter());
        OutputFailure[] steps =
        [
            new SinkCreationException(Halcyon.Output.Terminals.Streams.StreamSide.Output, pair, cause),
            new TerminalOpenException(new NoSource(), cause),
            new WriterCreationException(new object(), new object(), cause),
            new FormattingException(new object(), "x", cause),
            new GreetingWriteException(Greeting.HelloWorld, cause),
        ];
        string[] doing = ["making a sink", "opening a terminal", "creating a greeting writer", "formatting a line", "writing a greeting"];

        for (var i = 0; i < steps.Length; i++)
        {
            Assert.EndsWith($"inside {doing[i]})", new GreetingWriteException(Greeting.HelloWorld, steps[i]).Message);
        }
    }

    private sealed class NoSource : Halcyon.Output.Terminals.Sources.ITerminalSource
    {
        public Halcyon.Output.Terminals.Terminal Open() => null!;
    }

    [Fact]
    public void SinkCreation_NamesTheStreamAndNotesASharedOne()
    {
        var shared = new StringWriter();
        var one = new SinkCreationException(
            Halcyon.Output.Terminals.Streams.StreamSide.Error,
            new Halcyon.Output.Terminals.Streams.StreamPair(shared, shared),
            new IOException("closed"));
        var two = new SinkCreationException(
            Halcyon.Output.Terminals.Streams.StreamSide.Output,
            new Halcyon.Output.Terminals.Streams.StreamPair(new StringWriter(), new StringWriter()),
            new IOException("closed"));

        Assert.Contains("for the error half over StringWriter (one StringWriter for output and error); the output half shares that stream", one.Message);
        Assert.Contains("closed", one.Message);
        Assert.DoesNotContain("shares that stream", two.Message);
        Assert.Contains("for the output half over StringWriter (output: StringWriter, error: StringWriter)", two.Message);
    }
}
