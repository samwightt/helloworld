using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers.Decorators;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests.Domain.Patterns.Decoration;

public class DecoratorTests
{
    private sealed class Wrapper(string inner) : Decorator<string>(inner)
    {
        public string Wrapped => Inner;
    }

    [Fact]
    public void Inner_IsTheWrappedObject() => Assert.Equal("core", new Wrapper("core").Wrapped);

    [Fact]
    public void Constructor_RejectsANullInner() =>
        Assert.Throws<ArgumentNullException>(() => new Wrapper(null!));

    [Fact]
    public void DecoratorBases_AllRejectANullInner()
    {
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingSource.Over(null!));
        Assert.Throws<ArgumentNullException>(() => Halcyon.Output.Writers.Decorators.SynchronizedGreetingWriter.Over(null!));
    }
}
