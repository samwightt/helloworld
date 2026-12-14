using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class WorkGateTests
{
    private sealed class RecordingGate : WorkGate
    {
        public int Executions { get; private set; }

        protected override void Execute<TState>(TState state, Action<TState> work)
        {
            Executions++;
            work(state);
        }
    }

    [Fact]
    public void Run_RejectsNullWorkWithoutConsultingTheRule()
    {
        var gate = new RecordingGate();

        Assert.Throws<ArgumentNullException>(() => gate.Run("x", null!));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Run_HandsTheStateToTheWorkThroughTheRule()
    {
        var gate = new RecordingGate();
        string? seen = null;

        gate.Run("state", s => seen = s);

        Assert.Equal("state", seen);
        Assert.Equal(1, gate.Executions);
    }

    [Fact]
    public void Admit_RejectsAMissingValueBeforeTheRule()
    {
        var gate = new RecordingGate();

        Assert.Throws<ArgumentNullException>(() => gate.Admit<string>(null!, _ => { }));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Admit_RunsWorkOnTheValueThroughTheRule()
    {
        var gate = new RecordingGate();
        var seen = new List<string>();

        gate.Admit("line", seen.Add);

        Assert.Equal(["line"], seen);
        Assert.Equal(1, gate.Executions);
    }

    [Fact]
    public void GatesShareTheBase()
    {
        Assert.IsAssignableFrom<WorkGate>(new ExclusiveGate());
        Assert.IsAssignableFrom<WorkGate>(ReentryGuard.Reporting(Halcyon.Domain.Patterns.Diagnostics.Breach.Of("again")));
    }

    [Fact]
    public void Admitting_ReturnsWorkThatRunsThroughTheRuleEachTime()
    {
        var gate = new RecordingGate();
        var seen = new List<string>();
        var admit = gate.Admitting<string>(seen.Add);

        admit("a");
        admit("b");

        Assert.Equal(["a", "b"], seen);
        Assert.Equal(2, gate.Executions);
    }

    [Fact]
    public void Admitting_RejectsNullWork() =>
        Assert.Throws<ArgumentNullException>(() => new RecordingGate().Admitting<string>(null!));

    [Fact]
    public void Admitting_ReturnedActionRejectsAMissingValueBeforeTheRule()
    {
        var gate = new RecordingGate();

        Assert.Throws<ArgumentNullException>(() => gate.Admitting<string>(_ => { })(null!));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Compute_ReturnsWhatTheWorkProducedThroughTheRule()
    {
        var gate = new RecordingGate();

        var result = gate.Compute(20, n => n + 1);

        Assert.Equal(21, result);
        Assert.Equal(1, gate.Executions);
    }

    [Fact]
    public void Compute_RejectsNullWorkWithoutConsultingTheRule()
    {
        var gate = new RecordingGate();

        Assert.Throws<ArgumentNullException>(() => gate.Compute<int, int>(1, null!));

        Assert.Equal(0, gate.Executions);
    }

    [Fact]
    public void Compute_PropagatesWhatTheWorkThrows() =>
        Assert.Throws<InvalidOperationException>(() => new RecordingGate().Compute<int, int>(1, _ => throw new InvalidOperationException()));

    [Fact]
    public void Compute_OnAReentryGuard_RefusesANestedComputation()
    {
        var guard = ReentryGuard.Reporting(Halcyon.Domain.Patterns.Diagnostics.Breach.Of("nested"));

        var error = Assert.Throws<InvalidOperationException>(
            () => guard.Compute(guard, outer => outer.Compute(1, n => n)));

        Assert.Equal("nested It is being re-entered on the thread that is already running it.", error.Message);
    }

    [Fact]
    public void MissingWork_IsNamedPerOperation()
    {
        var gate = new RecordingGate();

        Assert.Contains("cannot compute without the work", Assert.Throws<ArgumentNullException>(() => gate.Compute<int, int>(1, null!)).Message);
        Assert.Contains("cannot run without the work", Assert.Throws<ArgumentNullException>(() => gate.Run<int>(1, null!)).Message);
        Assert.Contains("cannot admit a missing value", Assert.Throws<ArgumentNullException>(() => gate.Admit<string>(null!, _ => { })).Message);
        Assert.Contains("cannot run without the work", Assert.Throws<ArgumentNullException>(() => gate.Admit("a", null!)).Message);
        Assert.Contains("cannot admit a value without the work", Assert.Throws<ArgumentNullException>(() => gate.Admitting<string>(null!)).Message);
    }
}
