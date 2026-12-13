using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class ProfileStepTests
{
    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("boom");
    }

    private static ApplicationBuilder BuilderOn(StringWriter output, StringWriter error) =>
        ApplicationBuilder.On(Terminal.Over(output, error));

    [Fact]
    public void DeliveringStep_ChoosesTheGreeting()
    {
        var output = new StringWriter { NewLine = "\n" };
        var step = new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam")));

        step.Apply(BuilderOn(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, Sam!\n", output.ToString());
    }

    [Fact]
    public void DeliveringStep_DoesNotChangeTheBuilderItWasGiven()
    {
        var output = new StringWriter { NewLine = "\n" };
        var builder = BuilderOn(output, new StringWriter());

        new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam"))).Apply(builder);
        builder.Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void FailureHandlingStep_ChoosesHowFailuresAreHandled()
    {
        var error = new StringWriter { NewLine = "\n" };
        var builder = BuilderOn(new StringWriter(), error).Delivering(new ThrowingSource());

        var code = new FailureHandlingStep(FailureHandling.Report).Apply(builder).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Steps_RejectNullArguments()
    {
        var builder = BuilderOn(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => new DeliveringStep(null!));
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingStep(null!));
        Assert.Throws<ArgumentNullException>(() => new DeliveringStep(Greeting.HelloWorld).Apply(null!));
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingStep(FailureHandling.Report).Apply(null!));
        Assert.NotNull(builder);
    }

    [Fact]
    public void Steps_AreProfileSteps()
    {
        Assert.IsAssignableFrom<IProfileStep>(new DeliveringStep(Greeting.HelloWorld));
        Assert.IsAssignableFrom<IProfileStep>(new FailureHandlingStep(FailureHandling.Propagate));
    }
}
