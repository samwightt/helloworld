using Halcyon.Domain.Patterns.Diagnostics;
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
            return new CompletedAttempt(application.Run());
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
    public abstract ExitCode Resolve(IFailurePolicy policy);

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
        public override ExitCode Resolve(IFailurePolicy policy)
        {
            ArgumentNullException.ThrowIfNull(policy);
            return _code;
        }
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
        public override ExitCode Resolve(IFailurePolicy policy)
        {
            ArgumentNullException.ThrowIfNull(policy);
            try
            {
                return policy.Handle(_failure);
            }
            catch (Exception handling) when (!ReferenceEquals(handling, _failure) && !FatalFailures.Includes(handling))
            {
                throw new DoubleFailureException(_failure, handling);
            }
        }
    }
}
