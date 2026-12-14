using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Sources.Decorators;

public class CheckedTerminalSourceTests
{
    private sealed class OpensNothing : ITerminalSource
    {
        public Terminal Open() => null!;
    }

    private sealed class OpensTerminal(Terminal terminal) : ITerminalSource
    {
        public Terminal Open() => terminal;
    }

    private sealed class Failing : ITerminalSource
    {
        public Terminal Open() => throw new IOException("no console");
    }

    [Fact]
    public void Open_ReturnsTheTerminalTheSourceOpens()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.Same(terminal, CheckedTerminalSource.Over(new OpensTerminal(terminal)).Open());
    }

    [Fact]
    public void Open_FailsClearlyWhenTheSourceOpensNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTerminalSource.Over(new OpensNothing()).Open());

        Assert.StartsWith("The terminal source OpensNothing opened no terminal. It opened nothing itself.", failure.Message);
    }

    [Fact]
    public void Open_LetsTheSourcesFailurePropagate() =>
        Assert.Throws<IOException>(() => CheckedTerminalSource.Over(new Failing()).Open());

    [Fact]
    public void Over_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => CheckedTerminalSource.Over(null!));

    [Fact]
    public void TerminalFrom_UsesTheCheck()
    {
        Assert.ThrowsAny<InvalidOperationException>(() => Terminal.From(new OpensNothing()));
        Assert.Throws<ArgumentNullException>(() => Terminal.From(null!));
    }

    [Fact]
    public void Open_SaysWhichRequestOpenedNothing()
    {
        var source = CheckedTerminalSource.Over(new OpensNothing());

        Assert.Throws<InvalidOperationException>(() => source.Open());
        var second = Assert.Throws<InvalidOperationException>(() => source.Open());

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
