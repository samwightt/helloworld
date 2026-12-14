using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Factories;

public class CheckedGreetingWriterFactoryTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class Factory(IGreetingWriter? writer) : IGreetingWriterFactory
    {
        public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) => writer!;
    }

    private static readonly ILineSink Sink = TextWriterLineSink.Over(new StringWriter());

    [Fact]
    public void Create_ReturnsTheWriterTheFactoryCreates()
    {
        var writer = new Writer();

        Assert.Same(writer, CheckedGreetingWriterFactory.Over(new Factory(writer)).Create(Sink, GreetingLayout.Classic));
    }

    [Fact]
    public void Create_FailsWhenTheFactoryCreatesNoWriter()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() =>
            CheckedGreetingWriterFactory.Over(new Factory(null)).Create(Sink, GreetingLayout.Classic));

        Assert.Equal("The greeting writer factory Factory created no writer. It created nothing itself.", thrown.Message);
    }

    [Fact]
    public void Create_RejectsNullArgumentsBeforeAskingTheFactory()
    {
        var checkedFactory = CheckedGreetingWriterFactory.Over(new Factory(new Writer()));

        Assert.Throws<ArgumentNullException>(() => checkedFactory.Create(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => checkedFactory.Create(Sink, null!));
    }

    [Fact]
    public void Over_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingWriterFactory.Over(null!));

    [Fact]
    public void Terminal_WriterFrom_RejectsAFactoryThatCreatesNoWriter() =>
        Assert.ThrowsAny<InvalidOperationException>(() =>
            Terminal.Over(new StringWriter(), new StringWriter()).WriterFrom(new Factory(null), GreetingLayout.Classic));

    [Fact]
    public void Create_SaysWhichRequestCreatedNothing()
    {
        var factory = CheckedGreetingWriterFactory.Over(new Factory(null));

        Assert.Throws<InvalidOperationException>(() => factory.Create(Sink, GreetingLayout.Classic));
        var second = Assert.Throws<InvalidOperationException>(() => factory.Create(Sink, GreetingLayout.Classic));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }

    [Fact]
    public void Create_NamesTheMissingParts()
    {
        var factory = CheckedGreetingWriterFactory.Over(new Factory(new Writer()));

        var sink = Assert.Throws<ArgumentNullException>(() => factory.Create(null!, GreetingLayout.Classic));
        var formatter = Assert.Throws<ArgumentNullException>(() => factory.Create(Sink, null!));

        Assert.Contains("CheckedGreetingWriterFactory cannot create a writer without a sink to write to.", sink.Message);
        Assert.Contains("cannot create a writer without a formatter.", formatter.Message);
    }
}
