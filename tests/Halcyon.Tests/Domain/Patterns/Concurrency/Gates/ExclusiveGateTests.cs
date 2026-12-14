using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Text;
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

    [Fact]
    public async Task Run_RefusesACallerKeptWaitingNamingTheHolder()
    {
        var gate = new ExclusiveGate(TimeSpan.FromMilliseconds(50));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = Task.Run(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        }));
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.StartsWith("The gate could not be entered within 0.05 seconds", failure.Message);
        Assert.Contains("held by thread", failure.Message);
        Assert.Contains("deadlock", failure.Message);
        release.Set();
        await holder;
    }

    [Fact]
    public void Run_CanBeEnteredAgainOnceTheHolderLeaves()
    {
        var gate = new ExclusiveGate(TimeSpan.FromMilliseconds(50));
        gate.Run(0, _ => { });

        var ran = false;
        gate.Run(0, _ => ran = true);

        Assert.True(ran);
    }

    private static T OnAnotherThread<T>(Func<T> work)
    {
        T result = default!;
        var thread = new Thread(() => result = work());
        thread.Start();
        thread.Join();
        return result;
    }

    [Fact]
    public void Run_StaysHeldWhileANestedRunLeaves()
    {
        var gate = new ExclusiveGate(TimeSpan.FromMilliseconds(50));
        var other = false;
        gate.Run(0, _ =>
        {
            gate.Run(0, _ => { });
            var failure = OnAnotherThread(() => Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => other = true)));
            Assert.Contains("held by thread", failure.Message);
        });

        Assert.False(other);
    }

    [Fact]
    public void Run_ReleasesTheGateWhenTheActionFails()
    {
        var gate = new ExclusiveGate(TimeSpan.FromMilliseconds(50));
        Assert.Throws<IOException>(() => gate.Run(0, _ => throw new IOException()));

        var ran = OnAnotherThread(() =>
        {
            var done = false;
            gate.Run(0, _ => done = true);
            return done;
        });

        Assert.True(ran);
    }

    [Fact]
    public void Constructor_RefusesAPatienceThatIsNotPositive() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExclusiveGate(TimeSpan.Zero));

    [Fact]
    public void DefaultPatience_IsThirtySeconds() =>
        Assert.Equal(TimeSpan.FromSeconds(30), ExclusiveGate.DefaultPatience);

    [Fact]
    public async Task Run_NamesWhatTheGateGuardsAndHowLongTheHolderHasBeenInside()
    {
        var gate = new ExclusiveGate("line sink", TimeSpan.FromMilliseconds(60));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = Task.Run(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        }));
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.StartsWith("The line sink could not be entered within 0.06 seconds", failure.Message);
        Assert.Matches(@"held by thread \d+( \(.+\))? for \d+(\.\d+)? seconds\.", failure.Message);
        release.Set();
        await holder;
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RefusesABlankSubject(string subject)
    {
        var failure = Assert.Throws<ArgumentException>(() => new ExclusiveGate(subject));

        Assert.Contains("A gate's subject cannot be blank", failure.Message);
    }

    [Fact]
    public void Constructor_RefusesANullSubject() => Assert.Throws<ArgumentNullException>(() => new ExclusiveGate(null!));

    [Fact]
    public void Run_NamesTheHoldingThreadWhenItHasAName()
    {
        var gate = new ExclusiveGate("gate", TimeSpan.FromMilliseconds(60));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = new Thread(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        })) { Name = " greeter " };
        holder.Start();
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.Matches(@"held by thread \d+ \(greeter\) for", failure.Message);
        release.Set();
        holder.Join();
    }

    [Fact]
    public void Run_CountsTheOtherCallersStillQueuedWhenOneGivesUp()
    {
        var gate = new ExclusiveGate("gate", TimeSpan.FromMilliseconds(600));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = new Thread(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        }));
        holder.Start();
        inside.Wait();

        // A later caller joins the queue while the test thread, which started waiting first, is still waiting.
        Exception? lateFailure = null;
        var late = new Thread(() =>
        {
            Thread.Sleep(200);
            lateFailure = Record.Exception(() => gate.Run(0, _ => { }));
        });
        late.Start();
        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.Contains(", with 1 other caller waiting", failure.Message);
        release.Set();
        holder.Join();
        late.Join();
        Assert.Null(lateFailure);
    }

    [Fact]
    public async Task Run_SaysNothingAboutQueuedCallersWhenItWaitedAlone()
    {
        var gate = new ExclusiveGate("gate", TimeSpan.FromMilliseconds(60));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = Task.Run(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        }));
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.DoesNotContain("other caller", failure.Message);
        release.Set();
        await holder;
    }

    [Fact]
    public async Task For_NamesTheGateAfterItsOwnerType()
    {
        var gate = ExclusiveGate.For(typeof(List<string>), TimeSpan.FromMilliseconds(40));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = Task.Run(() => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        }));
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.StartsWith($"The {TypeNames.Of(typeof(List<string>))} could not be entered", failure.Message);
        release.Set();
        await holder;
    }

    [Fact]
    public void For_RefusesAMissingOwner() =>
        Assert.Contains("owner that was not given", Assert.Throws<ArgumentNullException>(() => ExclusiveGate.For(null!)).Message);

    [Fact]
    public void Run_SaysHowDeepTheHolderHasNestedItself()
    {
        var gate = new ExclusiveGate("gate", TimeSpan.FromMilliseconds(60));
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = new Thread(() => gate.Run(0, _ => gate.Run(0, _ =>
        {
            inside.Set();
            release.Wait();
        })));
        holder.Start();
        inside.Wait();

        var failure = Assert.Throws<InvalidOperationException>(() => gate.Run(0, _ => { }));

        Assert.Contains(", nested 2 deep", failure.Message);
        release.Set();
        holder.Join();
    }
}
