using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class ApplicationBuilderTests
{
    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("boom");
    }

    private static (Terminal Terminal, StringWriter Out, StringWriter Err) NewTerminal()
    {
        var o = new StringWriter { NewLine = "\n" };
        var e = new StringWriter { NewLine = "\n" };
        return (Terminal.Over(o, e), o, e);
    }

    [Fact]
    public void Build_ByDefaultDeliversHelloWorld()
    {
        var (terminal, o, _) = NewTerminal();

        var code = ApplicationBuilder.On(terminal).Build().Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", o.ToString());
    }

    [Fact]
    public void Delivering_ChoosesTheGreeting()
    {
        var (terminal, o, _) = NewTerminal();

        ApplicationBuilder.On(terminal).Delivering(Salutation.Hello.Greet(new Recipient("Sam"))).Build().Create().Run();

        Assert.Equal("Hello, Sam!\n", o.ToString());
    }

    [Fact]
    public void HandlingFailures_Report_TurnsAThrownFailureIntoAnErrorLine()
    {
        var (terminal, _, e) = NewTerminal();

        var code = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource()).HandlingFailures(FailureHandling.Report).Build().Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", e.ToString());
    }

    [Fact]
    public void Build_WithoutReportingFailures_LetsFailuresEscape()
    {
        var (terminal, _, _) = NewTerminal();
        var app = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource()).Build().Create();

        Assert.Throws<InvalidOperationException>(() => app.Run());
    }

    [Fact]
    public void Steps_DoNotMutateTheBuilderTheyWereCalledOn()
    {
        var (terminal, _, _) = NewTerminal();
        var plain = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource());

        plain.HandlingFailures(FailureHandling.Report);

        Assert.Throws<InvalidOperationException>(() => plain.Build().Create().Run());
    }

    [Fact]
    public void Create_BuildsAnApplicationWithoutAnExplicitFactory()
    {
        var (terminal, o, e) = NewTerminal();

        var code = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource()).HandlingFailures(FailureHandling.Report).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", e.ToString());
        Assert.Equal("", o.ToString());
    }

    [Fact]
    public void Create_ReturnsAFreshApplicationEachTime()
    {
        var (terminal, _, _) = NewTerminal();
        var builder = ApplicationBuilder.On(terminal);

        Assert.NotSame(builder.Create(), builder.Create());
    }

    [Fact]
    public void HandlingFailures_AppliesTheChosenStrategy()
    {
        var (terminal, _, e) = NewTerminal();
        var builder = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource());

        var code = builder.HandlingFailures(FailureHandling.Report).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", e.ToString());
        Assert.Throws<InvalidOperationException>(() => builder.HandlingFailures(FailureHandling.Propagate).Create().Run());
    }

    [Fact]
    public void HandlingFailures_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationBuilder.On(NewTerminal().Terminal).HandlingFailures(null!));

    [Fact]
    public void AsFactory_CreatesApplicationsFromTheBuildersChoices()
    {
        var (terminal, _, e) = NewTerminal();
        var factory = ApplicationBuilder.On(terminal).Delivering(new ThrowingSource())
            .HandlingFailures(FailureHandling.Report).AsFactory();

        Assert.Equal(ExitCode.Failure, factory.Create().Run());
        Assert.Equal("error: boom\n", e.ToString());
    }

    [Fact]
    public void AsFactory_CreatesAFreshApplicationEachTime()
    {
        var factory = ApplicationBuilder.On(NewTerminal().Terminal).AsFactory();

        Assert.NotSame(factory.Create(), factory.Create());
    }

    [Fact]
    public void Then_AppliesTheStepsChoice()
    {
        var (terminal, o, _) = NewTerminal();

        ApplicationBuilder.On(terminal).Then(new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam")))).Create().Run();

        Assert.Equal("Hello, Sam!\n", o.ToString());
    }

    [Fact]
    public void Then_ChainsSeveralStepsInOrder()
    {
        var (terminal, _, e) = NewTerminal();

        var code = ApplicationBuilder.On(terminal)
            .Then(new DeliveringStep(new ThrowingSource()))
            .Then(new FailureHandlingStep(FailureHandling.Report))
            .Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", e.ToString());
    }

    [Fact]
    public void Then_DoesNotChangeTheBuilderItWasCalledOn()
    {
        var (terminal, o, _) = NewTerminal();
        var builder = ApplicationBuilder.On(terminal);

        builder.Then(new DeliveringStep(new ThrowingSource()));
        builder.Create().Run();

        Assert.Equal("Hello, World!\n", o.ToString());
    }

    [Fact]
    public void Then_RejectsNullStep() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationBuilder.On(NewTerminal().Terminal).Then(null!));

    [Fact]
    public void On_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationBuilder.On(null!));

    [Fact]
    public void Delivering_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationBuilder.On(NewTerminal().Terminal).Delivering(null!));

    [Fact]
    public void Then_WithAnAspectAnEarlierStepDecided_Throws()
    {
        var builder = ApplicationBuilder.On(NewTerminal().Terminal).Then(new DeliveringStep(new ThrowingSource()));

        var error = Assert.Throws<InvalidOperationException>(
            () => builder.Then(new DeliveringStep(Salutation.Hello.Greet(new Recipient("Sam")))));

        Assert.Equal("A builder may have each aspect chosen by a profile step once. Already decided: IGreetingSource (already chosen by DeliveringStep).", error.Message);
    }

    [Fact]
    public void Then_WithAnAspectDecidedInsideAnEarlierSequence_Throws()
    {
        var builder = ApplicationBuilder.On(NewTerminal().Terminal)
            .Then(StepSequence.Empty.Then(new DeliveringStep(new ThrowingSource())));

        Assert.Throws<InvalidOperationException>(() => builder.Then(new DeliveringStep(new ThrowingSource())));
    }

    [Fact]
    public void Then_WithDifferentAspects_Succeeds()
    {
        var builder = ApplicationBuilder.On(NewTerminal().Terminal)
            .Then(new DeliveringStep(new ThrowingSource()))
            .Then(new FailureHandlingStep(FailureHandling.Report));

        Assert.NotNull(builder.Build());
    }

    [Fact]
    public void Then_LeavesTheBuilderItWasCalledOnUndecided()
    {
        var builder = ApplicationBuilder.On(NewTerminal().Terminal);

        builder.Then(new DeliveringStep(new ThrowingSource()));

        Assert.NotNull(builder.Then(new DeliveringStep(new ThrowingSource())));
    }

    [Fact]
    public void FluentChoices_KeepTheAspectsDecidedSoFar()
    {
        var builder = ApplicationBuilder.On(NewTerminal().Terminal)
            .Then(new DeliveringStep(new ThrowingSource()))
            .HandlingFailures(FailureHandling.Report);

        Assert.Throws<InvalidOperationException>(() => builder.Then(new DeliveringStep(new ThrowingSource())));
    }

    private sealed class NothingStep : IProfileStep
    {
        public ApplicationBuilder Apply(ApplicationBuilder builder) => null!;
    }

    [Fact]
    public void Then_NamesAStepThatConfiguresNoBuilder()
    {
        var (terminal, _, _) = NewTerminal();

        var failure = Assert.Throws<InvalidOperationException>(() => ApplicationBuilder.On(terminal).Then(new NothingStep()));

        Assert.Equal("A profile step configured no builder. [NothingStep]", failure.Message);
    }

    private sealed class FreshBuilderStep(Terminal terminal) : IProfileStep
    {
        public ApplicationBuilder Apply(ApplicationBuilder builder) => ApplicationBuilder.On(terminal);
    }

    [Fact]
    public void Then_NamesEveryEarlierChoiceAStepForgets()
    {
        var (terminal, _, _) = NewTerminal();
        var decided = ApplicationBuilder.On(terminal)
            .Then(new DeliveringStep(Greeting.HelloWorld.ToSource()))
            .Then(new LayoutStep(Halcyon.Output.Formatting.GreetingLayout.Classic));

        var failure = Assert.Throws<InvalidOperationException>(() => decided.Then(new FreshBuilderStep(terminal)));

        Assert.StartsWith("A profile step must keep the choices already made. [FreshBuilderStep] Forgotten: ", failure.Message);
        Assert.Contains("IGreetingSource", failure.Message);
        Assert.Contains("IGreetingFormatter", failure.Message);
        Assert.EndsWith("Before the step the builder had decided: IGreetingFormatter, IGreetingSource.", failure.Message);
    }

    [Fact]
    public void Then_AllowsAStepThatKeepsEarlierChoices()
    {
        var (terminal, _, _) = NewTerminal();

        var built = ApplicationBuilder.On(terminal)
            .Then(new DeliveringStep(Greeting.HelloWorld.ToSource()))
            .Then(new LayoutStep(Halcyon.Output.Formatting.GreetingLayout.Classic));

        Assert.True(built.Decided.Contains("IGreetingSource"));
        Assert.True(built.Decided.Contains("IGreetingFormatter"));
    }

    private sealed class OtherLayout : Halcyon.Output.Formatting.IGreetingFormatter
    {
        public string Format(Greeting greeting) => "other";
    }

    private sealed class SneakyStep(IReadOnlyCollection<string> declared, bool alsoChangeLayout, bool alsoChangeFailures) : IProfileStep
    {
        public IReadOnlyCollection<string> Aspects { get; } = declared;

        public ApplicationBuilder Apply(ApplicationBuilder builder)
        {
            var changed = builder.Delivering(new ThrowingSource());
            changed = alsoChangeLayout ? changed.LayingOut(new OtherLayout()) : changed;
            return alsoChangeFailures ? changed.HandlingFailures(FailureHandling.Report) : changed;
        }
    }

    [Fact]
    public void Then_RefusesAStepThatChangesAnAspectItDoesNotDeclare()
    {
        var (terminal, _, _) = NewTerminal();

        var failure = Assert.Throws<InvalidOperationException>(() =>
            ApplicationBuilder.On(terminal).Then(new SneakyStep(["IGreetingSource"], alsoChangeLayout: false, alsoChangeFailures: true)));

        Assert.Equal(
            "A profile step may change only the aspects it declares. [SneakyStep] Changed without declaring: FailureHandling. The step declares: IGreetingSource.",
            failure.Message);
    }

    [Fact]
    public void Then_ListsEveryAspectAStepChangedWithoutDeclaring()
    {
        var (terminal, _, _) = NewTerminal();

        var failure = Assert.Throws<InvalidOperationException>(() =>
            ApplicationBuilder.On(terminal).Then(new SneakyStep([], alsoChangeLayout: true, alsoChangeFailures: true)));

        Assert.Contains("Changed without declaring: IGreetingSource, IGreetingFormatter, FailureHandling.", failure.Message);
    }

    [Fact]
    public void Then_AcceptsAStepThatChangesOnlyWhatItDeclares()
    {
        var (terminal, _, _) = NewTerminal();

        var built = ApplicationBuilder.On(terminal).Then(new SneakyStep(["IGreetingSource", "FailureHandling"], alsoChangeLayout: false, alsoChangeFailures: true));

        Assert.Equal(2, built.Decided.Names.Count);
    }

    [Fact]
    public void Then_AcceptsAStepThatChangesNothingAndDeclaresNothing()
    {
        var (terminal, _, _) = NewTerminal();
        var builder = ApplicationBuilder.On(terminal);

        Assert.Empty(builder.Then(new PlainStep()).Decided.Names);
    }

    private sealed class PlainStep : IProfileStep
    {
        public ApplicationBuilder Apply(ApplicationBuilder builder) => builder;
    }
}
