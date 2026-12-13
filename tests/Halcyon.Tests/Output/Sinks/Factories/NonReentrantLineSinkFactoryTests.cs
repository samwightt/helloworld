using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class NonReentrantLineSinkFactoryTests
{
    private sealed class FuncFactory(Func<TextWriter, ILineSink> work) : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => work(writer);
    }

    private static ILineSink NewSink(TextWriter writer) => new TextWriterLineSink(writer);

    [Fact]
    public void Create_ServesSequentialRequests()
    {
        var factory = NonReentrantLineSinkFactory.Over(new FuncFactory(NewSink));

        Assert.NotNull(factory.Create(new StringWriter()));
        Assert.NotNull(factory.Create(new StringWriter()));
    }

    [Fact]
    public void Create_WhenCreatingCreatesAgain_NamesTheLoop()
    {
        NonReentrantLineSinkFactory? factory = null;
        factory = NonReentrantLineSinkFactory.Over(new FuncFactory(w => factory!.Create(w)));

        var ex = Assert.Throws<InvalidOperationException>(() => factory.Create(new StringWriter()));

        Assert.Contains("already creating one", ex.Message);
    }

    [Fact]
    public void Create_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var factory = NonReentrantLineSinkFactory.Over(new FuncFactory(w => fail ? throw new IOException("x") : NewSink(w)));

        Assert.Throws<IOException>(() => factory.Create(new StringWriter()));
        fail = false;

        Assert.NotNull(factory.Create(new StringWriter()));
    }

    [Fact]
    public void Stack_Safe_PutsTheGuardOutermost_AndIsIdempotent()
    {
        var once = LineSinkFactoryStack.Safe(new FuncFactory(NewSink));

        Assert.IsType<NonReentrantLineSinkFactory>(once);
        Assert.Same(once, LineSinkFactoryStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantLineSinkFactory.Over(null!));
}
