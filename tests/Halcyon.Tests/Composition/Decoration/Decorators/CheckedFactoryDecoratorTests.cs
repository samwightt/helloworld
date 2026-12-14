using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Composition.Decoration.Stacking;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Composition.Decoration;

public class CheckedFactoryDecoratorTests
{
    private sealed class FixedFactory : IApplicationFactory
    {
        public IApplication Create() => new FixedApplication();
    }

    private sealed class FixedApplication : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class ReturningDecorator(IApplicationFactory? result) : IApplicationFactoryDecorator
    {
        public IApplicationFactory Decorate(IApplicationFactory inner) => result!;
    }

    [Fact]
    public void Decorate_PassesTheStagesFactoryThrough()
    {
        var produced = new FixedFactory();

        Assert.Same(produced, CheckedFactoryDecorator.Over(new ReturningDecorator(produced)).Decorate(new FixedFactory()));
    }

    [Fact]
    public void Decorate_WhenTheStageReturnsNothing_FailsWithANamedBreach()
    {
        var checkedStage = CheckedFactoryDecorator.Over(new ReturningDecorator(null));

        var error = Assert.Throws<InvalidOperationException>(() => checkedStage.Decorate(new FixedFactory()));

        Assert.Equal("The factory decorator ReturningDecorator returned no factory when decorating FixedFactory.", error.Message);
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => CheckedFactoryDecorator.Over(null!));

    [Fact]
    public void Layer_WrapsInTheCheckedDecorator() =>
        Assert.IsType<CheckedFactoryDecorator>(FactoryDecoratorLayers.Checked.Wrap(new ReturningDecorator(new FixedFactory())));

    [Fact]
    public void Stack_ChecksTheDecorator() =>
        Assert.Throws<InvalidOperationException>(() => FactoryDecoratorStack.Safe(new ReturningDecorator(null)).Decorate(new FixedFactory()));

    [Fact]
    public void Stack_RejectsNull() => Assert.Throws<ArgumentNullException>(() => FactoryDecoratorStack.Safe(null!));

    [Fact]
    public void FailureHandling_Decorate_StillReturnsTheSameFactoryWhenNothingIsAdded()
    {
        var factory = new FixedFactory();
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.Same(factory, FailureHandling.Propagate.Decorate(factory, terminal));
    }

    [Fact]
    public void FailureHandling_Decorate_ReportingStillCreatesAnApplication()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.NotNull(FailureHandling.Report.Decorate(new FixedFactory(), terminal).Create());
    }
}
