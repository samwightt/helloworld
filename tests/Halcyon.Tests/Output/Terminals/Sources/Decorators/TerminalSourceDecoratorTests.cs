using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Sources.Decorators;

public class TerminalSourceDecoratorTests
{
    private sealed class JournalSource(List<string> journal, Terminal terminal) : ITerminalSource
    {
        public Terminal Open()
        {
            journal.Add("opened");
            return terminal;
        }
    }

    private sealed class Failing : ITerminalSource
    {
        public Terminal Open() => throw new IOException("no console");
    }

    private sealed class Reviewing(ITerminalSource inner, List<string> journal) : TerminalSourceDecorator(inner)
    {
        public Terminal? Reviewed { get; private set; }

        protected override Terminal Review(Terminal? terminal)
        {
            journal.Add("reviewed");
            Reviewed = terminal;
            return terminal!;
        }
    }

    private static Terminal NewTerminal() => Terminal.Over(new StringWriter(), new StringWriter());

    [Fact]
    public void Open_OpensThenReviewsTheOpenedTerminal()
    {
        var journal = new List<string>();
        var terminal = NewTerminal();
        var decorator = new Reviewing(new JournalSource(journal, terminal), journal);

        var opened = decorator.Open();

        Assert.Equal(["opened", "reviewed"], journal);
        Assert.Same(terminal, opened);
        Assert.Same(terminal, decorator.Reviewed);
    }

    [Fact]
    public void Open_DoesNotReviewWhenTheWrappedSourceFails()
    {
        var journal = new List<string>();

        Assert.Throws<IOException>(() => new Reviewing(new Failing(), journal).Open());
        Assert.Empty(journal);
    }

    [Fact]
    public void Constructor_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => new Reviewing(null!, []));

    [Fact]
    public void CheckedTerminalSource_IsATerminalSourceDecorator() =>
        Assert.IsAssignableFrom<TerminalSourceDecorator>(CheckedTerminalSource.Over(new Failing()));
}
