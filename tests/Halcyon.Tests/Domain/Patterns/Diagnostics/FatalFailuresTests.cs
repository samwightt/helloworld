using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Failures.Policies;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class FatalFailuresTests
{
    private sealed class StubApp(Func<ExitCode> run) : IApplication
    {
        public ExitCode Run() => run();
    }

    private sealed class CountingPolicy : IFailurePolicy
    {
        public int Handled { get; private set; }

        public ExitCode Handle(Exception failure)
        {
            Handled++;
            return ExitCode.Failure;
        }
    }

    private sealed class ThrowingPolicy(Exception failure) : IFailurePolicy
    {
        public ExitCode Handle(Exception ignored) => throw failure;
    }

    public static IEnumerable<object[]> Fatal() =>
    [
        [new OutOfMemoryException()],
        [new InsufficientMemoryException()],
        [new AccessViolationException()],
        [new InvalidProgramException()],
        [new BadImageFormatException()],
        [new AppDomainUnloadedException()],
        [System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(ThreadAbortException))],
    ];

    [Theory]
    [MemberData(nameof(Fatal))]
    public void Includes_TheFatalFailures(Exception failure) => Assert.True(FatalFailures.Includes(failure));

    [Fact]
    public void Includes_IsFalseForOrdinaryFailures()
    {
        Assert.False(FatalFailures.Includes(new InvalidOperationException("x")));
        Assert.False(FatalFailures.Includes(new IOException("x", new ArgumentException("y"))));
        Assert.False(FatalFailures.Includes(new AggregateException(new Exception("a"), new Exception("b"))));
    }

    [Fact]
    public void Includes_SeesAFatalFailureWrappedInAnotherOrInAnAggregate()
    {
        Assert.True(FatalFailures.Includes(new InvalidOperationException("outer", new OutOfMemoryException())));
        Assert.True(FatalFailures.Includes(new AggregateException(new Exception("a"), new InvalidOperationException("b", new OutOfMemoryException()))));
    }

    [Fact]
    public void Includes_StopsLookingAfterTheDepthLimit()
    {
        Exception chain = new OutOfMemoryException();
        for (var level = 0; level < 20; level++)
        {
            chain = new Exception("wrap", chain);
        }

        Assert.False(FatalFailures.Includes(chain));
    }

    [Fact]
    public void Includes_RejectsNull() => Assert.Throws<ArgumentNullException>(() => FatalFailures.Includes(null!));

    [Fact]
    public void RunAttempt_LetsAFatalFailureOfTheApplicationPropagateWithoutHandlingIt()
    {
        var policy = new CountingPolicy();

        Assert.Throws<OutOfMemoryException>(() => RunAttempt.Of(new StubApp(() => throw new OutOfMemoryException())));
        Assert.Equal(0, policy.Handled);
    }

    [Fact]
    public void RunAttempt_StillHandlesAnOrdinaryFailure()
    {
        var policy = new CountingPolicy();

        Assert.Equal(ExitCode.Failure, RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("x"))).Resolve(policy));
        Assert.Equal(1, policy.Handled);
    }

    [Fact]
    public void Resolve_LetsAFatalFailureOfThePolicyPropagateInsteadOfBecomingADoubleFailure()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("run")));

        Assert.Throws<OutOfMemoryException>(() => attempt.Resolve(new ThrowingPolicy(new OutOfMemoryException())));
    }

    [Fact]
    public void Resolve_StillWrapsAnOrdinaryPolicyFailureAsADoubleFailure()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("run")));

        Assert.Throws<DoubleFailureException>(() => attempt.Resolve(new ThrowingPolicy(new IOException("report"))));
    }

    [Fact]
    public void Includes_NamesTheMissingFailure()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => FatalFailures.Includes(null!));
        Assert.Equal("failure", failure.ParamName);
        Assert.Contains("whether a failure is fatal", failure.Message);
    }
}
