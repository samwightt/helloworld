using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class SynchronizedLineSinkFactoryTests
{
    private sealed class RecordingFactory : ILineSinkFactory
    {
        public List<TextWriter> Requested { get; } = [];

        public ILineSink Create(TextWriter writer)
        {
            Requested.Add(writer);
            return TextWriterLineSink.Over(writer);
        }
    }

    [Fact]
    public void Create_ProducesASinkThatWritesLinesToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };

        SynchronizedLineSinkFactory.Instance.Create(writer).WriteLine("hi");

        Assert.Equal("hi\n", writer.ToString());
    }

    [Fact]
    public void Create_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedLineSinkFactory.Instance.Create(null!));

    [Fact]
    public void Instance_IsShared() =>
        Assert.Same(SynchronizedLineSinkFactory.Instance, SynchronizedLineSinkFactory.Instance);

    [Fact]
    public void Terminal_UsesTheGivenFactoryForOutputAtOnceAndForErrorOnFirstUse()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var factory = new RecordingFactory();

        var terminal = Terminal.Over(output, error, factory);
        Assert.Equal([output], factory.Requested);

        terminal.Error.WriteLine("e");

        Assert.Equal([output, error], factory.Requested);
    }

    [Fact]
    public void Terminal_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => Terminal.Over(new StringWriter(), new StringWriter(), null!));
}
