using HelloWorld.Application;
using HelloWorld.Composition;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

public class StepSequenceTests
{
    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("boom");
    }

    private static ApplicationBuilder BuilderOn(StringWriter output, StringWriter error) =>
        ApplicationBuilder.On(Terminal.Over(output, error));

    [Fact]
    public void Apply_WithNoSteps_ReturnsTheBuilderItself()
    {
        var builder = BuilderOn(new StringWriter(), new StringWriter());

        Assert.Same(builder, new StepSequence([]).Apply(builder));
    }

    [Fact]
    public void Apply_AppliesEveryStepInOrder_LaterStepsWin()
    {
        var output = new StringWriter { NewLine = "\n" };
        var sequence = new StepSequence(
        [
            new DeliveringStep(Salutation.Hello.Greet(new Recipient("First"))),
            new DeliveringStep(Salutation.Hello.Greet(new Recipient("Second"))),
        ]);

        sequence.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Second!\n", output.ToString());
    }

    [Fact]
    public void Apply_CombinesDifferentKindsOfSteps()
    {
        var error = new StringWriter { NewLine = "\n" };
        var sequence = new StepSequence([new DeliveringStep(new ThrowingSource()), new FailureHandlingStep(FailureHandling.Report)]);

        var code = sequence.Apply(BuilderOn(new StringWriter(), error)).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Constructor_CopiesTheSteps()
    {
        var output = new StringWriter { NewLine = "\n" };
        var steps = new List<IProfileStep> { new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam"))) };
        var sequence = new StepSequence(steps);

        steps.Add(new DeliveringStep(new ThrowingSource()));
        sequence.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Sam!\n", output.ToString());
    }

    [Fact]
    public void ASequenceCanBeAStepOfAnotherSequence()
    {
        var output = new StringWriter { NewLine = "\n" };
        var inner = new StepSequence([new DeliveringStep(Salutation.Hello.Greet(new Recipient("Nested")))]);
        var outer = new StepSequence([inner]);

        outer.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Nested!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullStepsAndNullStep()
    {
        Assert.Throws<ArgumentNullException>(() => new StepSequence(null!));
        Assert.Throws<ArgumentNullException>(() => new StepSequence([null!]));
    }

    [Fact]
    public void Apply_RejectsNullBuilder() =>
        Assert.Throws<ArgumentNullException>(() => new StepSequence([]).Apply(null!));
}
