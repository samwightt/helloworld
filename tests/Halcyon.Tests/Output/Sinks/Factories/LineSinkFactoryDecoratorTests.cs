using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class LineSinkFactoryDecoratorTests
{
    private sealed class NullSink : ILineSink
    {
        public void WriteLine(string line)
        {
        }
    }

    private sealed class JournalFactory(List<string> journal) : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer)
        {
            journal.Add("created");
            return new NullSink();
        }
    }

    private sealed class FailingFactory : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => throw new IOException("down");
    }

    private sealed class Reviewing(ILineSinkFactory inner, List<string> journal) : LineSinkFactoryDecorator(inner)
    {
        public ILineSink? Reviewed { get; private set; }

        protected override ILineSink Review(ILineSink? sink)
        {
            journal.Add("reviewed");
            Reviewed = sink;
            return sink!;
        }
    }

    [Fact]
    public void Create_CreatesThenReviewsTheCreatedSink()
    {
        var journal = new List<string>();
        var decorator = new Reviewing(new JournalFactory(journal), journal);

        var sink = decorator.Create(new StringWriter());

        Assert.Equal(["created", "reviewed"], journal);
        Assert.Same(decorator.Reviewed, sink);
    }

    [Fact]
    public void Create_RejectsANullWriterBeforeCreatingAnything()
    {
        var journal = new List<string>();

        Assert.Throws<ArgumentNullException>(() => new Reviewing(new JournalFactory(journal), journal).Create(null!));
        Assert.Empty(journal);
    }

    [Fact]
    public void Create_DoesNotReviewWhenTheWrappedFactoryFails()
    {
        var journal = new List<string>();

        Assert.Throws<IOException>(() => new Reviewing(new FailingFactory(), journal).Create(new StringWriter()));
        Assert.Empty(journal);
    }

    [Fact]
    public void Constructor_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => new Reviewing(null!, []));

    [Fact]
    public void CheckedLineSinkFactory_IsALineSinkFactoryDecorator() =>
        Assert.IsAssignableFrom<LineSinkFactoryDecorator>(CheckedLineSinkFactory.Over(new JournalFactory([])));
}
