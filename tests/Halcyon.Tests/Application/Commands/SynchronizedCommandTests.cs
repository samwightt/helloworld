using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;

namespace Halcyon.Tests.Application.Commands;

public class SynchronizedCommandTests
{
    private sealed class FuncCommand(Func<int> work) : ICommand<int>
    {
        public int Execute() => work();
    }

    [Fact]
    public void Execute_UnderRacingCallers_NeverOverlapsExecutions()
    {
        var active = 0;
        var overlapped = false;
        var command = SynchronizedCommand<int>.Over(new FuncCommand(() =>
        {
            if (Interlocked.Increment(ref active) > 1) overlapped = true;
            Thread.Sleep(5);
            Interlocked.Decrement(ref active);
            return 1;
        }));

        var results = Enumerable.Range(0, 8).AsParallel().Select(_ => command.Execute()).ToArray();

        Assert.False(overlapped);
        Assert.All(results, r => Assert.Equal(1, r));
    }

    [Fact]
    public void Execute_ReleasesTheGateWhenTheWorkFails()
    {
        var fail = true;
        var command = SynchronizedCommand<int>.Over(new FuncCommand(() => fail ? throw new IOException("x") : 3));

        Assert.Throws<IOException>(() => command.Execute());
        fail = false;

        Assert.Equal(3, command.Execute());
    }

    [Fact]
    public void Over_RejectsNullCommand() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedCommand<int>.Over(null!));
}
