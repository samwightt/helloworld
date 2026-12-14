using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class CheckedLineSinkFactoryTests
{
    private sealed class NullFactory : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => null!;
    }

    [Fact]
    public void Create_PassesTheWrappedSinkThrough()
    {
        var writer = new StringWriter { NewLine = "\n" };

        CheckedLineSinkFactory.Over(SynchronizedLineSinkFactory.Instance).Create(writer).WriteLine("x");

        Assert.Equal("x\n", writer.ToString());
    }

    [Fact]
    public void Create_FailsClearlyWhenTheWrappedFactoryCreatesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedLineSinkFactory.Over(new NullFactory()).Create(new StringWriter()));

        Assert.Contains("created no sink. It created nothing itself.", failure.Message);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedLineSinkFactory.Over(null!));

    [Fact]
    public void Pair_FailsWhenTheFactoryCreatesNoSink() =>
        Assert.ThrowsAny<InvalidOperationException>(() => LineSinkPair.Create(new StringWriter(), new StringWriter(), new NullFactory()));

    [Fact]
    public void Create_SaysWhichRequestCreatedNothing()
    {
        var factory = CheckedLineSinkFactory.Over(new NullFactory());

        Assert.Throws<InvalidOperationException>(() => factory.Create(new StringWriter()));
        var second = Assert.Throws<InvalidOperationException>(() => factory.Create(new StringWriter()));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }

    [Fact]
    public void Create_NamesTheFactoryWhenTheWriterIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CheckedLineSinkFactory.Over(new NullFactory()).Create(null!));

        Assert.Contains("CheckedLineSinkFactory cannot create a sink without a writer to write to.", failure.Message);
    }
}
