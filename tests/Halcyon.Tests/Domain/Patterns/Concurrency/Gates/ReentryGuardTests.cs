using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class ReentryGuardTests
{
    private static readonly Breach Reentered = Breach.Of("Re-entered.");

    [Fact]
    public void Run_RunsTheWorkOnTheState()
    {
        var seen = new List<string>();

        ReentryGuard.Reporting(Reentered).Run("a", seen.Add);

        Assert.Equal(["a"], seen);
    }

    private sealed class Inner;

    private sealed class Layer(object inner) : Halcyon.Domain.Patterns.Decoration.Decorator<object>(inner);

    [Fact]
    public void Beneath_OfALoneObject_NamesItAndBlamesItAlone()
    {
        var guard = ReentryGuard.Beneath(Reentered, new Inner());
        var failure = Assert.Throws<InvalidOperationException>(() => guard.Run(0, _ => guard.Run(0, _ => { })));

        Assert.StartsWith("Re-entered. [Inner] It called back into the stack itself.", failure.Message);
    }

    [Fact]
    public void Beneath_OfAChain_NamesTheChainAndTheSuspects()
    {
        var guard = ReentryGuard.Beneath(Reentered, new Layer(new Inner()));
        var failure = Assert.Throws<InvalidOperationException>(() => guard.Run(0, _ => guard.Run(0, _ => { })));

        Assert.StartsWith("Re-entered. [Layer > Inner] Either Inner, the innermost, called back into the stack or the decorator Layer called back into it. The stack beneath has 2 layers.", failure.Message);
    }

    [Fact]
    public void Beneath_OfAVeryDeepChain_SaysTheCountIsAtLeastWhatWasCounted()
    {
        object stack = new Inner();
        for (var i = 0; i < 30; i++)
        {
            stack = new Layer(stack);
        }

        var guard = ReentryGuard.Beneath(Reentered, stack);
        var failure = Assert.Throws<InvalidOperationException>(() => guard.Run(0, _ => guard.Run(0, _ => { })));

        Assert.Contains("The stack beneath has at least 16 layers.", failure.Message);
    }

    [Fact]
    public void Beneath_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => ReentryGuard.Beneath(null!, new Inner()));
        Assert.Throws<ArgumentNullException>(() => ReentryGuard.Beneath(Reentered, null!));
    }

    [Fact]
    public void Run_AllowsSuccessiveRuns()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        var count = 0;

        guard.Run(0, _ => count++);
        guard.Run(0, _ => count++);

        Assert.Equal(2, count);
    }

    [Fact]
    public void Run_RefusesAReentrantRunWithTheBreachsMessage()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        InvalidOperationException? refused = null;

        guard.Run(0, _ =>
        {
            try
            {
                guard.Run(0, _ => { });
            }
            catch (InvalidOperationException failure)
            {
                refused = failure;
            }
        });

        Assert.Equal("Re-entered. It is being re-entered on the thread that is already running it.", refused?.Message);
    }

    [Fact]
    public void Run_CanBeUsedAgainAfterTheWorkFails()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        Assert.Throws<IOException>(() => guard.Run(0, _ => throw new IOException("down")));

        var ran = false;
        guard.Run(0, _ => ran = true);

        Assert.True(ran);
    }

    [Fact]
    public void Run_CanBeUsedAgainAfterARefusedReentry()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        Assert.Throws<InvalidOperationException>(() => guard.Run(0, _ => guard.Run(0, _ => { })));

        var ran = false;
        guard.Run(0, _ => ran = true);

        Assert.True(ran);
    }

    [Fact]
    public void Run_RejectsNullWork() =>
        Assert.Throws<ArgumentNullException>(() => ReentryGuard.Reporting(Reentered).Run(0, null!));

    [Fact]
    public void Reporting_RejectsANullBreach() =>
        Assert.Throws<ArgumentNullException>(() => ReentryGuard.Reporting(null!));

    [Fact]
    public void Admit_RunsTheWorkOnTheValue()
    {
        var seen = new List<string>();

        ReentryGuard.Reporting(Reentered).Admit("a", seen.Add);

        Assert.Equal(["a"], seen);
    }

    [Fact]
    public void Admit_RejectsANullValueWithoutRunningOrMarkingTheGuard()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        var ran = false;

        Assert.Throws<ArgumentNullException>(() => guard.Admit<string>(null!, _ => ran = true));
        Assert.False(ran);

        guard.Admit("a", _ => ran = true);
        Assert.True(ran);
    }

    [Fact]
    public void Admit_RefusesReentryWithTheBreachsMessage()
    {
        var guard = ReentryGuard.Reporting(Reentered);

        var failure = Assert.Throws<InvalidOperationException>(() => guard.Admit("a", _ => guard.Admit("b", _ => { })));

        Assert.Equal("Re-entered. It is being re-entered on the thread that is already running it.", failure.Message);
    }

    [Fact]
    public void Admit_RejectsNullWork() =>
        Assert.Throws<ArgumentNullException>(() => ReentryGuard.Reporting(Reentered).Admit("a", null!));

    [Fact]
    public void Run_BlamesAnotherThreadWhenAnotherThreadIsRunningTheWork()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        string? message = null;
        var holder = ThreadLabel.Current();
        var refused = string.Empty;

        guard.Run(0, _ =>
        {
            var other = new Thread(() =>
            {
                refused = ThreadLabel.Current();
                message = Assert.Throws<InvalidOperationException>(() => guard.Run(0, _ => { })).Message;
            });
            other.Start();
            other.Join();
        });

        Assert.Matches($"^Re-entered\\. It is in use by {System.Text.RegularExpressions.Regex.Escape(holder)}( for [0-9.]+ seconds)?, and this is {System.Text.RegularExpressions.Regex.Escape(refused)}\\.$", message);
    }

    [Fact]
    public void Run_ForgetsTheHolderOnceTheWorkEndsEvenWhenItFails()
    {
        var guard = ReentryGuard.Reporting(Reentered);
        Assert.Throws<IOException>(() => guard.Run(0, _ => throw new IOException()));

        var ran = false;
        guard.Run(0, _ => ran = true);

        Assert.True(ran);
    }

    [Fact]
    public void Beneath_SaysWhatTheGuardNeeds()
    {
        var breach = Assert.Throws<ArgumentNullException>(() => ReentryGuard.Beneath(null!, new Inner()));
        var inner = Assert.Throws<ArgumentNullException>(() => ReentryGuard.Beneath(Reentered, null!));

        Assert.Contains("needs the breach to raise when it is re-entered", breach.Message);
        Assert.Contains("needs the object it guards", inner.Message);
    }
}
