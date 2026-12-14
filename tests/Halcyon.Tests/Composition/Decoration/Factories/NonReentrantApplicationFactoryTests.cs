using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Decoration.Stacking;

namespace Halcyon.Tests.Composition.Decoration;

public class NonReentrantApplicationFactoryTests
{
    private sealed class FixedApplication : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class CountingFactory : IApplicationFactory
    {
        public int Calls { get; private set; }

        public IApplication Create()
        {
            Calls++;
            return new FixedApplication();
        }
    }

    private sealed class LoopingFactory : IApplicationFactory
    {
        public IApplicationFactory? Outer { get; set; }

        public IApplication Create() => Outer!.Create();
    }

    private sealed class FailingOnceFactory : IApplicationFactory
    {
        private bool _failed;

        public IApplication Create()
        {
            if (!_failed)
            {
                _failed = true;
                throw new InvalidOperationException("boom");
            }

            return new FixedApplication();
        }
    }

    [Fact]
    public void Create_DelegatesToTheInnerFactory()
    {
        var inner = new CountingFactory();

        var application = NonReentrantApplicationFactory.Over(inner).Create();

        Assert.IsType<FixedApplication>(application);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Create_CanBeCalledAgainOnceTheFirstCreationFinished()
    {
        var inner = new CountingFactory();
        var guarded = NonReentrantApplicationFactory.Over(inner);

        guarded.Create();
        guarded.Create();

        Assert.Equal(2, inner.Calls);
    }

    [Fact]
    public void Create_FromInsideItsOwnCreation_ThrowsANamedBreach()
    {
        var looping = new LoopingFactory();
        var guarded = NonReentrantApplicationFactory.Over(looping);
        looping.Outer = guarded;

        var error = Assert.Throws<InvalidOperationException>(guarded.Create);

        Assert.Equal("The application factory was asked to create an application while it was already creating one. [LoopingFactory] It called back into the stack itself. It is being re-entered on the thread that is already running it.", error.Message);
    }

    [Fact]
    public void Create_AfterAFailedCreation_WorksAgain()
    {
        var guarded = NonReentrantApplicationFactory.Over(new FailingOnceFactory());

        Assert.Throws<InvalidOperationException>(guarded.Create);

        Assert.IsType<FixedApplication>(guarded.Create());
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => NonReentrantApplicationFactory.Over(null!));

    [Fact]
    public void Layer_WrapsInTheNonReentrantFactory() =>
        Assert.IsType<NonReentrantApplicationFactory>(ApplicationFactoryLayers.NonReentrant.Wrap(new CountingFactory()));

    [Fact]
    public void Stack_MarksTheLayeredFactoryAsSafe() =>
        Assert.IsType<SafeApplicationFactory>(ApplicationFactoryStack.Safe(new CountingFactory()));

    [Fact]
    public void Stack_DoesNotLayerAnAlreadySafeFactoryAgain()
    {
        var safe = ApplicationFactoryStack.Safe(new CountingFactory());

        Assert.Same(safe, ApplicationFactoryStack.Safe(safe));
    }

    [Fact]
    public void Safe_StillCreatesThroughTheInnerFactoryOnce()
    {
        var inner = new CountingFactory();

        ApplicationFactoryStack.Safe(ApplicationFactoryStack.Safe(inner)).Create();

        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Marking_RejectsNull() => Assert.Throws<ArgumentNullException>(() => SafeApplicationFactory.Marking(null!));

    [Fact]
    public void Marking_CreatesThroughTheLayeredFactory()
    {
        var inner = new CountingFactory();

        SafeApplicationFactory.Marking(inner).Create();

        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Stack_RefusesALoopThroughItself()
    {
        var looping = new LoopingFactory();
        var safe = ApplicationFactoryStack.Safe(looping);
        looping.Outer = safe;

        Assert.Throws<InvalidOperationException>(safe.Create);
    }
}
