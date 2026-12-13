using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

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
        Assert.IsAssignableFrom<WorkGate>(ReentryGuard.Reporting(HelloWorld.Domain.Breach.Of("again")));
    }
}
