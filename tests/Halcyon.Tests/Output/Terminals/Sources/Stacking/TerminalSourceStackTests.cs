using Halcyon.Output.Terminals.Sources.Stacking;
using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Sources.Stacking;

public class TerminalSourceStackTests
{
    private sealed class Source(Terminal? terminal) : ITerminalSource
    {
        public Terminal Open() => terminal!;
    }

    private static Terminal NewTerminal() => Terminal.Over(new StringWriter(), new StringWriter());

    [Fact]
    public void Safe_OpensTheTerminalTheSourceOpens()
    {
        var terminal = NewTerminal();

        Assert.Same(terminal, TerminalSourceStack.Safe(new Source(terminal)).Open());
    }

    [Fact]
    public void Safe_FailsWhenTheSourceOpensNoTerminal() =>
        Assert.Throws<InvalidOperationException>(() => TerminalSourceStack.Safe(new Source(null)).Open());

    [Fact]
    public void Safe_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => TerminalSourceStack.Safe(null!));

    [Fact]
    public void Safe_PutsTheReentryGuardOutsideTheTerminalCheck() =>
        Assert.IsType<NonReentrantTerminalSource>(TerminalSourceStack.Safe(new Source(NewTerminal())));
}
