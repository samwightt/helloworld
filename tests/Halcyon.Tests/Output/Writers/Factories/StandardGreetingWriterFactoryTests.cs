using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Factories;

public class StandardGreetingWriterFactoryTests
{
    [Fact]
    public void Create_WritesGreetingsToTheSinkInTheGivenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };

        StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(output), new GreetingLayout(" ~ ", ".")).Write(Greeting.HelloWorld);

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void Create_ReturnsASynchronizedWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(new StringWriter()), GreetingLayout.Classic));

    [Fact]
    public void Create_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => StandardGreetingWriterFactory.Instance.Create(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(new StringWriter()), null!));
    }

    [Fact]
    public void Instance_IsAGreetingWriterFactoryAndIsShared()
    {
        IGreetingWriterFactory factory = StandardGreetingWriterFactory.Instance;

        Assert.Same(factory, StandardGreetingWriterFactory.Instance);
    }

    [Fact]
    public void Terminal_HandsOutTheSameKindOfWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(Terminal.Over(new StringWriter(), new StringWriter()).GreetingWriter(GreetingLayout.Classic));

    private sealed class RecordingFactory : IGreetingWriterFactory
    {
        public ILineSink? Output { get; private set; }

        public IGreetingFormatter? Formatter { get; private set; }

        public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter)
        {
            Output = output;
            Formatter = formatter;
            return StandardGreetingWriterFactory.Instance.Create(output, formatter);
        }
    }

    [Fact]
    public void Terminal_WriterFrom_AsksTheFactoryToWriteToItsOutput()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        var factory = new RecordingFactory();

        terminal.WriterFrom(factory, GreetingLayout.Classic);

        Assert.Same(terminal.Output, factory.Output);
        Assert.Same(GreetingLayout.Classic, factory.Formatter);
    }

    [Fact]
    public void Terminal_WriterFrom_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() =>
            Terminal.Over(new StringWriter(), new StringWriter()).WriterFrom(null!, GreetingLayout.Classic));

    [Fact]
    public void Terminal_GreetingWriter_IsWriterFromTheStandardFactory()
    {
        var output = new StringWriter { NewLine = "\n" };

        Terminal.Over(output, new StringWriter()).WriterFrom(StandardGreetingWriterFactory.Instance, GreetingLayout.Classic).Write(Greeting.HelloWorld);

        Assert.Equal("Hello, World!\n", output.ToString());
    }
}
