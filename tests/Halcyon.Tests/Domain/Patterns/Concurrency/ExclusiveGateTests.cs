using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class ExclusiveGateTests
{
    [Fact]
    public void Run_PassesTheStateToTheAction()
    {
        var received = "";

        new ExclusiveGate().Run("state", s => received = s);

        Assert.Equal("state", received);
    }

    [Fact]
    public void Run_RejectsNullAction() =>
        Assert.Throws<ArgumentNullException>(() => new ExclusiveGate().Run(1, null!));

    [Fact]
    public void Run_ReleasesTheGateWhenTheActionThrows()
    {
        var gate = new ExclusiveGate();
        Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => throw new InvalidOperationException()));

        var ran = false;
        var thread = new Thread(() => gate.Run(0, _ => ran = true));
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromSeconds(5)));
        Assert.True(ran);
    }

    [Fact]
    public void Run_NeverLetsTwoCallersInsideAtOnce()
    {
        var gate = new ExclusiveGate();
        var inside = 0;
        var overlapped = false;

        Parallel.For(0, 200, i => gate.Run(i, _ =>
        {
            if (Interlocked.Increment(ref inside) > 1)
            {
                overlapped = true;
            }

            Thread.SpinWait(200);
            Interlocked.Decrement(ref inside);
        }));

        Assert.False(overlapped);
    }

    [Fact]
    public void Admit_RunsTheActionOnTheValue()
    {
        var seen = new List<string>();

        new ExclusiveGate().Admit("line", seen.Add);

        Assert.Equal(["line"], seen);
    }

    [Fact]
    public void Admit_RejectsANullValueWithoutRunningTheAction()
    {
        var ran = false;

        Assert.Throws<ArgumentNullException>(() => new ExclusiveGate().Admit<string>(null!, _ => ran = true));
        Assert.False(ran);
    }

    [Fact]
    public void Admit_RejectsANullAction() =>
        Assert.Throws<ArgumentNullException>(() => new ExclusiveGate().Admit("line", null!));

    [Fact]
    public void Admit_ReleasesTheGateWhenTheActionThrows()
    {
        var gate = new ExclusiveGate();
        Assert.Throws<IOException>(() => gate.Admit("line", _ => throw new IOException("boom")));

        var ran = false;
        gate.Admit("again", _ => ran = true);

        Assert.True(ran);
    }

    [Fact]
    public void Admit_SerialisesConcurrentCallers()
    {
        var gate = new ExclusiveGate();
        var inside = 0;
        var overlapped = false;

        Parallel.For(0, 200, _ => gate.Admit("x", _ =>
        {
            if (Interlocked.Increment(ref inside) > 1)
            {
                overlapped = true;
            }

            Interlocked.Decrement(ref inside);
        }));

        Assert.False(overlapped);
    }
}
