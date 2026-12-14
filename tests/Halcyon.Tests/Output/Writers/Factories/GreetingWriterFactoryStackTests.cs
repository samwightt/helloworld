using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Factories;

public class GreetingWriterFactoryStackTests
{
    private sealed class NullFactory : IGreetingWriterFactory
    {
        public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) => null!;
    }

    [Fact]
    public void Layer_WrapsInTheCheckedFactory() =>
        Assert.IsType<CheckedGreetingWriterFactory>(GreetingWriterFactoryLayers.Checked.Wrap(StandardGreetingWriterFactory.Instance));

    [Fact]
    public void Safe_FailsWhenTheInnerFactoryCreatesNoWriter()
    {
        var sink = new TextWriterLineSink(new StringWriter());

        var error = Assert.Throws<InvalidOperationException>(
            () => GreetingWriterFactoryStack.Safe(new NullFactory()).Create(sink, GreetingLayout.Classic));

        Assert.Equal("The greeting writer factory NullFactory created no writer. It created nothing itself.", error.Message);
    }

    [Fact]
    public void Safe_StillCreatesWritersThroughTheInnerFactory()
    {
        var writer = new StringWriter { NewLine = "\n" };
        var sink = new TextWriterLineSink(writer);

        GreetingWriterFactoryStack.Safe(StandardGreetingWriterFactory.Instance).Create(sink, GreetingLayout.Classic)
            .Write(Halcyon.Domain.Greeting.HelloWorld);

        Assert.Equal("Hello, World!\n", writer.ToString());
    }

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => GreetingWriterFactoryStack.Safe(null!));

    [Fact]
    public void Terminal_WriterFrom_ChecksTheFactoryThroughTheStack()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.ThrowsAny<InvalidOperationException>(() => terminal.WriterFrom(new NullFactory(), GreetingLayout.Classic));
    }

    [Fact]
    public void Safe_WhenAlreadySafe_DoesNotLayerAgain()
    {
        var once = GreetingWriterFactoryStack.Safe(StandardGreetingWriterFactory.Instance);

        Assert.Same(once, GreetingWriterFactoryStack.Safe(once));
    }

    [Fact]
    public void Create_NamesTheFactoryWhenTheSinkIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() =>
            GreetingWriterFactoryStack.Create(StandardGreetingWriterFactory.Instance, null!, GreetingLayout.Classic));

        Assert.Equal("output", failure.ParamName);
        Assert.Contains("StandardGreetingWriterFactory cannot create a greeting writer without a sink", failure.Message);
    }

    [Fact]
    public void Create_NamesTheFactoryWhenTheFormatterIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() =>
            GreetingWriterFactoryStack.Create(StandardGreetingWriterFactory.Instance, TextWriterLineSink.Over(new StringWriter()), null!));

        Assert.Equal("formatter", failure.ParamName);
        Assert.Contains("without a formatter", failure.Message);
    }
}
