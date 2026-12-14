using Halcyon.Output.Terminals.Sources.Stacking;
using Halcyon.Output.Terminals.Sources.Decorators;
using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;

namespace Halcyon.Tests.Output.Terminals.Sources.Decorators;

public class NonReentrantTerminalSourceTests
{
    private sealed class FuncSource(Func<Terminal> work) : ITerminalSource
    {
        public Terminal Open() => work();
    }

    private static Terminal NewTerminal() => Terminal.Over(new StringWriter(), new StringWriter());

    [Fact]
    public void Open_ServesSequentialRequests()
    {
        var source = NonReentrantTerminalSource.Over(new FuncSource(NewTerminal));

        Assert.NotNull(source.Open());
        Assert.NotNull(source.Open());
    }

    [Fact]
    public void Open_WhenOpeningOpensAgain_NamesTheLoop()
    {
        NonReentrantTerminalSource? source = null;
        source = NonReentrantTerminalSource.Over(new FuncSource(() => source!.Open()));

        var ex = Assert.Throws<InvalidOperationException>(() => source.Open());

        Assert.Contains("already opening one", ex.Message);
    }

    [Fact]
    public void Open_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var source = NonReentrantTerminalSource.Over(new FuncSource(() => fail ? throw new IOException("no console") : NewTerminal()));

        Assert.Throws<IOException>(() => source.Open());
        fail = false;

        Assert.NotNull(source.Open());
    }

    [Fact]
    public void Stack_Safe_IsIdempotent()
    {
        var once = TerminalSourceStack.Safe(new FuncSource(NewTerminal));

        Assert.Same(once, TerminalSourceStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantTerminalSource.Over(null!));
}
