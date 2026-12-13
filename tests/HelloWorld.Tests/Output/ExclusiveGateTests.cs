using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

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
}
