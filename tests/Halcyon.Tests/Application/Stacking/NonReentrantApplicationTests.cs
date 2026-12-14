using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Stacking;

namespace Halcyon.Tests.Application.Stacking;

public class NonReentrantApplicationTests
{
    private sealed class CountingApplication(ExitCode code) : IApplication
    {
        public int Runs { get; private set; }

        public ExitCode Run()
        {
            Runs++;
            return code;
        }
    }

    private sealed class LoopingApplication : IApplication
    {
        public IApplication? Outer { get; set; }

        public ExitCode Run() => Outer!.Run();
    }

    private sealed class FailingOnceApplication : IApplication
    {
        private bool _failed;

        public ExitCode Run()
        {
            if (!_failed)
            {
                _failed = true;
                throw new InvalidOperationException("boom");
            }

            return ExitCode.Success;
        }
    }

    [Fact]
    public void Run_ReturnsTheInnerApplicationsCode()
    {
        var inner = new CountingApplication(new ExitCode(5));

        Assert.Equal(new ExitCode(5), NonReentrantApplication.Over(inner).Run());
        Assert.Equal(1, inner.Runs);
    }

    [Fact]
    public void Run_CanBeRepeatedOnceTheFirstRunFinished()
    {
        var inner = new CountingApplication(ExitCode.Success);
        var guarded = NonReentrantApplication.Over(inner);

        guarded.Run();
        guarded.Run();

        Assert.Equal(2, inner.Runs);
    }

    [Fact]
    public void Run_FromInsideItsOwnRun_ThrowsANamedBreach()
    {
        var looping = new LoopingApplication();
        var guarded = NonReentrantApplication.Over(looping);
        looping.Outer = guarded;

        var error = Assert.Throws<InvalidOperationException>(guarded.Run);

        Assert.Equal("The application LoopingApplication was asked to run while it was already running. It is being re-entered on the thread that is already running it.", error.Message);
    }

    [Fact]
    public void Run_AfterAFailedRun_WorksAgain()
    {
        var guarded = NonReentrantApplication.Over(new FailingOnceApplication());

        Assert.Throws<InvalidOperationException>(guarded.Run);

        Assert.Equal(ExitCode.Success, guarded.Run());
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => NonReentrantApplication.Over(null!));

    [Fact]
    public void Layer_WrapsInTheNonReentrantApplication() =>
        Assert.IsType<NonReentrantApplication>(ApplicationLayers.NonReentrant.Wrap(new CountingApplication(ExitCode.Success)));

    [Fact]
    public void Stack_PutsTheSynchronizingLayerOutsideTheNonReentrantGuard() =>
        Assert.IsType<SynchronizedApplication>(ApplicationStack.Safe(new CountingApplication(ExitCode.Success)));

    [Fact]
    public void Stack_RefusesALoopThroughItself()
    {
        var looping = new LoopingApplication();
        var safe = ApplicationStack.Safe(looping);
        looping.Outer = safe;

        Assert.Throws<InvalidOperationException>(safe.Run);
    }
}
