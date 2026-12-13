using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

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
    public void Apply_AppliesEveryStepInOrder()
    {
        var output = new StringWriter { NewLine = "\n" };
        var sequence = new StepSequence(
        [
            new FailureHandlingStep(FailureHandling.Report),
            new DeliveringStep(Salutation.Hello.Greet(new Recipient("Second"))),
        ]);

        sequence.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Second!\n", output.ToString());
    }

    private static DeliveringStep Delivering(string name) => new(Salutation.Hello.Greet(new Recipient(name)));

    [Fact]
    public void Constructor_WithTwoStepsChoosingTheSameAspect_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new StepSequence([Delivering("First"), Delivering("Second")]));

        Assert.Equal("A profile may choose each aspect once. Repeated: IGreetingSource.", error.Message);
    }

    [Fact]
    public void Constructor_ReportsEveryRepeatedAspectAtOnce()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new StepSequence(
            [Delivering("A"), Delivering("B"), new FailureHandlingStep(FailureHandling.Report), new FailureHandlingStep(FailureHandling.Report)]));

        Assert.Equal("A profile may choose each aspect once. Repeated: IGreetingSource, FailureHandling.", error.Message);
    }

    [Fact]
    public void Then_WithAStepChoosingAnAspectAlreadyChosen_Throws()
    {
        var sequence = StepSequence.Empty.Then(Delivering("First"));

        Assert.Throws<InvalidOperationException>(() => sequence.Then(Delivering("Second")));
    }

    [Fact]
    public void Then_WithAStepChoosingAnAspectInsideANestedSequence_Throws()
    {
        var nested = StepSequence.Empty.Then(Delivering("First"));

        Assert.Throws<InvalidOperationException>(() => StepSequence.Empty.Then(nested).Then(Delivering("Second")));
    }

    [Fact]
    public void Aspects_ListsEveryAspectChosenInApplicationOrder()
    {
        var sequence = StepSequence.Empty
            .Then(new FailureHandlingStep(FailureHandling.Report))
            .Then(Delivering("First"));

        Assert.Equal(["FailureHandling", "IGreetingSource"], sequence.Aspects);
    }

    [Fact]
    public void Aspects_OfAnEmptySequence_AreEmpty()
    {
        Assert.Empty(StepSequence.Empty.Aspects);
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

    [Fact]
    public void Empty_AppliesNothing()
    {
        var builder = BuilderOn(new StringWriter(), new StringWriter());

        Assert.Same(builder, StepSequence.Empty.Apply(builder));
    }

    [Fact]
    public void Then_AppendsTheStepAfterTheExistingOnes()
    {
        var sequence = StepSequence.Empty
            .Then(Delivering("First"))
            .Then(new FailureHandlingStep(FailureHandling.Report));

        Assert.Equal(["IGreetingSource", "FailureHandling"], sequence.Aspects);
    }

    [Fact]
    public void Then_DoesNotChangeTheSequenceItWasCalledOn()
    {
        var output = new StringWriter { NewLine = "\n" };
        var original = StepSequence.Empty.Then(new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam"))));

        original.Then(new FailureHandlingStep(FailureHandling.Report));
        original.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Sam!\n", output.ToString());
    }

    [Fact]
    public void Then_RejectsNullStep() =>
        Assert.Throws<ArgumentNullException>(() => StepSequence.Empty.Then(null!));
}
