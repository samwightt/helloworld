using HelloWorld.Application;
using HelloWorld.Composition;

namespace HelloWorld.Tests.Composition;

public class ApplicationHostTests
{
    private sealed class FixedApplication(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class CountingFactory(ExitCode code) : IApplicationFactory
    {
        public int Created { get; private set; }

        public IApplication Create()
        {
            Created++;
            return new FixedApplication(code);
        }
    }

    [Fact]
    public void Run_ReturnsTheCreatedApplicationsExitCode() =>
        Assert.Equal(new ExitCode(7), new ApplicationHost(new CountingFactory(new ExitCode(7))).Run());

    [Fact]
    public void Run_BuildsAFreshApplicationEachTime()
    {
        var factory = new CountingFactory(ExitCode.Success);
        var host = new ApplicationHost(factory);

        host.Run();
        host.Run();

        Assert.Equal(2, factory.Created);
    }

    [Fact]
    public void Prepare_BuildsAnApplicationWithoutRunningIt()
    {
        var factory = new CountingFactory(new ExitCode(9));
        var host = new ApplicationHost(factory);

        var app = host.Prepare();

        Assert.Equal(1, factory.Created);
        Assert.Equal(new ExitCode(9), app.Run());
        Assert.Equal(1, factory.Created);
    }

    [Fact]
    public void Prepare_ReturnsAFreshApplicationEachTime()
    {
        var host = new ApplicationHost(new CountingFactory(ExitCode.Success));

        Assert.NotSame(host.Prepare(), host.Prepare());
    }

    [Fact]
    public void Constructor_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => new ApplicationHost(null!));

    [Fact]
    public void Console_BuildsAHostOverTheStandardApplication() =>
        Assert.NotNull(ApplicationHost.Console());
}
