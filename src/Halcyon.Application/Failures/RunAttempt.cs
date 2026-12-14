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
        ArgumentNullException.ThrowIfNull(application);
        try
        {
            var code = application.Run();
            Breach.Of($"{TypeNames.Of(application)} finished without an exit code.").UnlessHolds(code is not null);
            return new CompletedAttempt(code!);
        }
        catch (Exception exception) when (!FatalFailures.Includes(exception))
        {
            return new FailedAttempt(exception);
        }
    }

    /// <summary>Turns the attempt into the exit code the process reports.</summary>
    /// <param name="policy">Decides what a failure ends with; not consulted when the application completed.</param>
    /// <returns>The application's own exit code if it completed, otherwise what <paramref name="policy"/> chooses for the failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the policy throws while handling a failure propagates.</exception>
    /// <exception cref="InvalidOperationException">The attempt was already resolved; resolving a failure twice would report it twice.</exception>
    public ExitCode Resolve(IFailurePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var again = IsFailure ? " Resolving it again would report the failure twice." : string.Empty;
        Breach.Of($"A run attempt is resolved once. This attempt ({Describe()}) was already resolved.{again}")
            .UnlessHolds(_resolved.TryRaise());
        return ResolveCore(policy);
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
                Breach.Of($"{TypeNames.Of(policy)} chose no exit code for an attempt that {Describe()}.").UnlessHolds(chosen is not null);
                return chosen!;
            }
            catch (Exception handling) when (!ReferenceEquals(handling, _failure) && !FatalFailures.Includes(handling))
            {
                throw new DoubleFailureException(_failure, handling);
            }
        }
    }
}
