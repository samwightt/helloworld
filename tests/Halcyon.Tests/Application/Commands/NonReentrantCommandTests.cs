using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;

namespace Halcyon.Tests.Application.Commands;

public class NonReentrantCommandTests
{
    private sealed class FuncCommand(Func<int> work) : ICommand<int>
    {
        public int Execute() => work();
    }

    [Fact]
    public void Execute_RunsTheInnerCommandEachTimeItIsCalledSequentially()
    {
        var calls = 0;
        var command = NonReentrantCommand<int>.Over(new FuncCommand(() => ++calls));

        Assert.Equal(1, command.Execute());
        Assert.Equal(2, command.Execute());
    }

    [Fact]
    public void Execute_WhenTheWorkReentersTheCommand_ReportsTheLoop()
    {
        NonReentrantCommand<int>? command = null;
        command = NonReentrantCommand<int>.Over(new FuncCommand(() => command!.Execute()));

        var ex = Assert.Throws<InvalidOperationException>(() => command.Execute());

        Assert.Contains("already executing", ex.Message);
        Assert.Contains("FuncCommand", ex.Message);
    }

    [Fact]
    public void Execute_ReleasesTheGuardWhenTheWorkFails()
    {
        var fail = true;
        var command = NonReentrantCommand<int>.Over(new FuncCommand(() => fail ? throw new IOException("boom") : 7));

        Assert.Throws<IOException>(() => command.Execute());
        fail = false;

        Assert.Equal(7, command.Execute());
    }

    [Fact]
    public void Over_RejectsNullCommand() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantCommand<int>.Over(null!));
}
