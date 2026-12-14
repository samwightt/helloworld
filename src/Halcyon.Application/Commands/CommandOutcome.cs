using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Application.Commands;

/// <summary>
/// What a command produced, ready to be turned into an exit code (a value object). The
/// application used to hand the raw result straight to a policy; wrapping it names the step
/// between "the command ran" and "the process gets a code", and puts the question "which code does
/// this outcome deserve?" on the outcome itself, so the application only has to run a command and
/// ask.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class CommandOutcome<TResult>
{
    /// <summary>What the command produced; the policy decides whether it may be absent.</summary>
    private readonly TResult _result;

    /// <summary>Creates an outcome around a command's result.</summary>
    /// <param name="result">What the command produced.</param>
    private CommandOutcome(TResult result) => _result = result;

    /// <summary>Records what a command produced.</summary>
    /// <param name="result">What the command produced.</param>
    /// <returns>An outcome carrying <paramref name="result"/>.</returns>
    public static CommandOutcome<TResult> Of(TResult result) => new(result);

    /// <summary>Asks a policy which exit code this outcome deserves.</summary>
    /// <param name="policy">Decides the code for a result.</param>
    /// <returns>The code <paramref name="policy"/> chooses for the result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the policy throws for this result propagates.</exception>
    /// <exception cref="InvalidOperationException">The policy threw something that is not fatal; the message names the policy and the kind of result, and the original is the inner exception.</exception>
    public ExitCode CodeUnder(IExitCodePolicy<TResult> policy)
    {
        Argument.NotNull(policy);
        try
        {
            return policy.CodeFor(_result);
        }
        catch (Exception failure) when (failure is not CommandOutcomeException && !FatalFailures.Includes(failure))
        {
            throw new CommandOutcomeException(
                Explanations.Of(policy),
                TypeNames.Of(typeof(TResult)),
                failure,
                FailureMessage.From(failure).ToString());
        }
    }
}
