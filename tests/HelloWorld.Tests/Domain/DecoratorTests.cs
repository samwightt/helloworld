using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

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
        Assert.Throws<ArgumentNullException>(() => HelloWorld.Output.SynchronizedGreetingWriter.Over(null!));
    }
}
