using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Composition.Factories;

public class DelegatingApplicationFactoryTests
{
    private sealed class App : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class RecordingFactory : IApplicationFactory
    {
        public List<IApplication> Created { get; } = [];

        public IApplication Create()
        {
            var app = new App();
            Created.Add(app);
            return app;
        }
    }

    private sealed class Front(IApplicationFactory target) : DelegatingApplicationFactory(target);

    [Fact]
    public void Create_ReturnsWhatTheTargetCreated()
    {
        var target = new RecordingFactory();

        var app = new Front(target).Create();

        Assert.Same(target.Created.Single(), app);
    }

    [Fact]
    public void Create_ForwardsEveryCallToTheTarget()
    {
        var target = new RecordingFactory();
        var front = new Front(target);

        front.Create();
        front.Create();

        Assert.Equal(2, target.Created.Count);
    }

    [Fact]
    public void Constructor_RejectsNullTarget() =>
        Assert.Throws<ArgumentNullException>(() => new Front(null!));

    [Fact]
    public void ConsoleApplicationFactory_IsADelegatingFactory() =>
        Assert.IsAssignableFrom<DelegatingApplicationFactory>(
            new ConsoleApplicationFactory(Halcyon.Output.Terminals.Terminal.Over(new StringWriter(), new StringWriter())));
}
