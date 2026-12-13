using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Factories;

public class NonReentrantGreetingWriterFactoryTests
{
    private sealed class FuncFactory(Func<ILineSink, IGreetingFormatter, IGreetingWriter> work) : IGreetingWriterFactory
    {
        public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) => work(output, formatter);
    }

    private static IGreetingWriter Standard(ILineSink sink, IGreetingFormatter formatter) =>
        StandardGreetingWriterFactory.Instance.Create(sink, formatter);

    private static ILineSink Sink() => new TextWriterLineSink(new StringWriter());

    [Fact]
    public void Create_ServesSequentialRequests()
    {
        var factory = NonReentrantGreetingWriterFactory.Over(new FuncFactory(Standard));

        Assert.NotNull(factory.Create(Sink(), GreetingLayout.Classic));
        Assert.NotNull(factory.Create(Sink(), GreetingLayout.Classic));
    }

    [Fact]
    public void Create_WhenCreatingCreatesAgain_NamesTheLoop()
    {
        NonReentrantGreetingWriterFactory? factory = null;
        factory = NonReentrantGreetingWriterFactory.Over(new FuncFactory((s, f) => factory!.Create(s, f)));

        var ex = Assert.Throws<InvalidOperationException>(() => factory.Create(Sink(), GreetingLayout.Classic));

        Assert.Contains("already creating one", ex.Message);
    }

    [Fact]
    public void Create_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var factory = NonReentrantGreetingWriterFactory.Over(new FuncFactory((s, f) => fail ? throw new IOException("x") : Standard(s, f)));

        Assert.Throws<IOException>(() => factory.Create(Sink(), GreetingLayout.Classic));
        fail = false;

        Assert.NotNull(factory.Create(Sink(), GreetingLayout.Classic));
    }

    [Fact]
    public void Stack_Safe_PutsTheGuardOutermost_AndIsIdempotent()
    {
        var once = GreetingWriterFactoryStack.Safe(StandardGreetingWriterFactory.Instance);

        Assert.IsType<NonReentrantGreetingWriterFactory>(once);
        Assert.Same(once, GreetingWriterFactoryStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingWriterFactory.Over(null!));
}
