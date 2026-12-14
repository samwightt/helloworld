using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class FactoryDecoratorBaseTests
{
    private sealed class App : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class Factory : IApplicationFactory
    {
        public IApplication Create() => new App();
    }

    private sealed class Stage(Func<IApplicationFactory, IApplicationFactory?> core) : FactoryDecoratorBase
    {
        public int Calls { get; private set; }

        protected override IApplicationFactory DecorateCore(IApplicationFactory inner)
        {
            Calls++;
            return core(inner)!;
        }
    }

    [Fact]
    public void Decorate_ReturnsWhatTheStageProduces()
    {
        var wrapped = new Factory();

        Assert.Same(wrapped, new Stage(_ => wrapped).Decorate(new Factory()));
    }

    [Fact]
    public void Decorate_PassesTheInnerFactoryToTheStage()
    {
        var inner = new Factory();
        IApplicationFactory? seen = null;

        new Stage(f => seen = f).Decorate(inner);

        Assert.Same(inner, seen);
    }

    [Fact]
    public void Decorate_RejectsNullWithoutCallingTheStage()
    {
        var stage = new Stage(f => f);

        Assert.Throws<ArgumentNullException>(() => stage.Decorate(null!));
        Assert.Equal(0, stage.Calls);
    }

    [Fact]
    public void Decorate_RejectsAStageThatProducesNothing()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => new Stage(_ => null).Decorate(new Factory()));

        Assert.Contains("Stage", ex.Message);
    }
}
