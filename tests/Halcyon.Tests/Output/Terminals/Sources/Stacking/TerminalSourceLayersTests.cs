using Halcyon.Output.Terminals.Sources.Stacking;
using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;

namespace Halcyon.Tests.Output.Terminals.Sources.Stacking;

public class TerminalSourceLayersTests
{
    private sealed class Source(Terminal? terminal) : ITerminalSource
    {
        public Terminal Open() => terminal!;
    }

    [Fact]
    public void Checked_PassesTheTerminalThrough()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.Same(terminal, TerminalSourceLayers.Checked.Wrap(new Source(terminal)).Open());
    }

    [Fact]
    public void Checked_FailsWhenTheSourceOpensNothing() =>
        Assert.Throws<InvalidOperationException>(() => TerminalSourceLayers.Checked.Wrap(new Source(null)).Open());

    [Fact]
    public void Checked_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => TerminalSourceLayers.Checked.Wrap(null!));

    [Fact]
    public void Checked_ProducesACheckedSource() =>
        Assert.IsType<CheckedTerminalSource>(TerminalSourceLayers.Checked.Wrap(new Source(null)));
}
