using Halcyon.Domain.Patterns.Concurrency.Flags;
using System.Diagnostics;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Lines;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Application.Failures;

/// <summary>
/// What happened when an application was run, captured as a value (the Result pattern, with each
/// outcome a subclass: a State). Failure handling used to be a <c>try</c>/<c>catch</c> inside the
/// decorator that also called the policy from within the <c>catch</c> block, so "running" and
/// "deciding what a failure means" were tangled in one block. An attempt separates them: running
/// never throws and records either the exit code or the failure, and resolving the attempt asks
/// the policy only when there was a failure.
/// </summary>
internal abstract class RunAttempt
{
    /// <summary>Creates an attempt; private so the only attempts are the nested ones.</summary>
    private RunAttempt()
    {
    }

    /// <summary>Runs an application, recording how it ended instead of letting a failure escape.</summary>
    /// <param name="application">The application to run.</param>
    /// <returns>A completed attempt holding the exit code, or a failed one holding the exception.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    public static RunAttempt Of(IApplication application)
    {
        if (application is null)
        {
            throw new ArgumentNullException(nameof(application), "A run attempt needs an application to run.");
        }

        var started = Stopwatch.GetTimestamp();
        try
        {
            var code = application.Run();
            if (code is null)
            {
                throw Breach.Of($"{TypeNames.Of(application)} finished without an exit code. It ran for {Elapsed(started)}.").ToException();
            }

            return new CompletedAttempt(code) { _took = Stopwatch.GetElapsedTime(started) };
        }
        catch (Exception exception) when (!FatalFailures.Includes(exception))
        {
            return new FailedAttempt(exception) { _took = Stopwatch.GetElapsedTime(started) };
        }
    }

    /// <summary>How long the application ran, recorded when it ended; <see cref="TimeSpan.Zero"/> only for an attempt that is still being built.</summary>
    private TimeSpan _took;

    /// <summary>What <see cref="Resolve"/> returned the first time, once it has; used to say what a second resolution would have duplicated.</summary>
    private ExitCode? _resolvedTo;

    /// <summary>The readable type of the policy <see cref="Resolve"/> was first called with.</summary>
    private string? _resolvedBy;

    /// <summary>Words the first resolution for the message that refuses a second one.</summary>
    /// <returns>A sentence saying what the first resolution chose and with which policy, or that it did not finish.</returns>
    private string FirstResolution() => _resolvedTo is { } first
        ? $" It was resolved to {first.Describe()} using {_resolvedBy}."
        : $" Its first resolution, using {_resolvedBy}, is still in progress or failed.";

    /// <summary>Words how long a run took, in the unit that keeps the number short.</summary>
    /// <param name="started">The <see cref="Stopwatch.GetTimestamp"/> reading from when the run began.</param>
    /// <returns>"850 microseconds", "12 ms" or "2.5 s" or "3 min 5 s".</returns>
    private static string Elapsed(long started) => Say(Stopwatch.GetElapsedTime(started));

    /// <summary>Words a duration in the unit that keeps the number short.</summary>
    /// <param name="took">The duration to word.</param>
    /// <returns>"850 microseconds" under a millisecond, "12 ms" under a second, "2.5 s" under a minute, otherwise "3 min 5 s".</returns>
    internal static string Say(TimeSpan took) =>
        took.TotalMilliseconds < 1 ? $"{(long)(took.TotalMicroseconds)} microseconds"
        : took.TotalSeconds < 1 ? $"{(long)took.TotalMilliseconds} ms"
        : took.TotalMinutes < 1 ? $"{took.TotalSeconds:0.#} s"
        : $"{(long)took.TotalMinutes} min {took.Seconds} s";

    /// <summary>Turns the attempt into the exit code the process reports.</summary>
    /// <param name="policy">Decides what a failure ends with; not consulted when the application completed.</param>
    /// <returns>The application's own exit code if it completed, otherwise what <paramref name="policy"/> chooses for the failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the policy throws while handling a failure propagates.</exception>
    /// <exception cref="InvalidOperationException">The attempt was already resolved; resolving a failure twice would report it twice.</exception>
    public ExitCode Resolve(IFailurePolicy policy)
    {
        if (policy is null)
        {
            throw new ArgumentNullException(nameof(policy), "A failed run cannot be resolved without a failure policy to resolve it.");
        }

        if (!_resolved.TryRaise())
        {
            var again = IsFailure ? " Resolving it again would report the failure twice." : string.Empty;
            var before = FirstResolution();
            throw Breach.Of($"A run attempt is resolved once. This attempt ({Describe()} after {Say(_took)}) was already resolved.{before}{again}").ToException();
        }

        _resolvedBy = TypeNames.Of(policy);
        _resolvedTo = ResolveCore(policy);
        return _resolvedTo;
    }

    /// <summary>Whether <see cref="Resolve"/> has been called, successfully or not.</summary>
    private readonly AtomicFlag _resolved = new();

    /// <summary>Whether the application failed rather than completed.</summary>
    protected abstract bool IsFailure { get; }

    /// <summary>Words how the attempt went, for messages.</summary>
    /// <returns>"completed with 0 (success)" or "failed with InvalidOperationException".</returns>
    public abstract string Describe();

    /// <summary>Does the work of <see cref="Resolve"/> once it has checked the attempt is fresh.</summary>
    /// <param name="policy">Decides what a failure ends with; never <see langword="null"/>.</param>
    /// <returns>The application's own exit code if it completed, otherwise what <paramref name="policy"/> chooses for the failure.</returns>
    protected abstract ExitCode ResolveCore(IFailurePolicy policy);

    /// <summary>The attempt of an application that ran to completion.</summary>
    private sealed class CompletedAttempt : RunAttempt
    {
        /// <summary>What the application ended with.</summary>
        private readonly ExitCode _code;

        /// <summary>Creates a completed attempt.</summary>
        /// <param name="code">What the application ended with.</param>
        public CompletedAttempt(ExitCode code)
        {
            _code = code;
        }

        /// <inheritdoc />
        protected override bool IsFailure => false;

        public override string Describe() => $"completed with {_code.Describe()}";

        protected override ExitCode ResolveCore(IFailurePolicy policy) => _code;
    }

    /// <summary>The attempt of an application that threw.</summary>
    private sealed class FailedAttempt : RunAttempt
    {
        /// <summary>What the application threw.</summary>
        private readonly Exception _failure;

        /// <summary>Creates a failed attempt.</summary>
        /// <param name="failure">What the application threw.</param>
        public FailedAttempt(Exception failure)
        {
            _failure = failure;
        }

        /// <inheritdoc />
        protected override bool IsFailure => true;

        public override string Describe() => Failed(_failure);

        /// <summary>Words a failure as its type and, when it has one, its message on one line, cut short.</summary>
        /// <param name="failure">What the application threw.</param>
        /// <returns>"failed with ArgumentException: the message", or just the type when the message is blank.</returns>
        private static string Failed(Exception failure)
        {
            var message = LineText.Squeeze(failure.Message ?? string.Empty, LongestMessage);
            return message.Length == 0 ? $"failed with {TypeNames.Of(failure)}" : $"failed with {TypeNames.Of(failure)}: {message}";
        }

        /// <summary>The longest message <see cref="Describe"/> quotes, in visible characters.</summary>
        private const int LongestMessage = 60;

        protected override ExitCode ResolveCore(IFailurePolicy policy)
        {
            try
            {
                var chosen = policy.Handle(_failure);
                return chosen ?? throw Breach.Of($"{TypeNames.Of(policy)} chose no exit code for an attempt that {Describe()}.").ToException();
            }
            catch (Exception handling) when (!ReferenceEquals(handling, _failure) && !FatalFailures.Includes(handling))
            {
                throw new DoubleFailureException(_failure, handling);
            }
        }
    }
}
