using HelloWorld.Composition;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

public class ChoiceStepTests
{
    private sealed class Recording(string choice) : ChoiceStep<string>(choice)
    {
        public List<(ApplicationBuilder Builder, string Choice)> Calls { get; } = [];

        protected override ApplicationBuilder Choose(ApplicationBuilder builder, string chosen)
        {
            Calls.Add((builder, chosen));
            return builder;
        }
    }

    private static ApplicationBuilder AnyBuilder() =>
        ApplicationBuilder.On(Terminal.Over(new StringWriter(), new StringWriter()));

    [Fact]
    public void Apply_PassesTheBuilderAndTheChoiceToTheSubclass()
    {
        var step = new Recording("picked");
        var builder = AnyBuilder();

        var result = step.Apply(builder);

        Assert.Same(builder, result);
        Assert.Equal([(builder, "picked")], step.Calls);
    }

    [Fact]
    public void Apply_RejectsNullBuilderWithoutCallingTheSubclass()
    {
        var step = new Recording("picked");

        Assert.Throws<ArgumentNullException>(() => step.Apply(null!));
        Assert.Empty(step.Calls);
    }

    [Fact]
    public void Constructor_RejectsNullChoice() =>
        Assert.Throws<ArgumentNullException>(() => new Recording(null!));

    [Fact]
    public void Apply_CanBeRepeatedWithTheSameChoice()
    {
        var step = new Recording("picked");

        step.Apply(AnyBuilder());
        step.Apply(AnyBuilder());

        Assert.Equal(["picked", "picked"], step.Calls.Select(call => call.Choice));
    }

    [Fact]
    public void RealSteps_AreChoiceSteps()
    {
        Assert.IsAssignableFrom<ChoiceStep<HelloWorld.Domain.IGreetingSource>>(new DeliveringStep(HelloWorld.Domain.Greeting.HelloWorld));
        Assert.IsAssignableFrom<ChoiceStep<FailureHandling>>(new FailureHandlingStep(FailureHandling.Report));
    }
}
