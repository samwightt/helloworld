using Halcyon.Domain.Text;
using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Application.Commands;

/// <summary>
/// An application that is exactly one command: it executes the command and, if that completes,
/// reports a fixed exit code. Separates "what work is done" (the command) from "what the process
/// reports" (the exit code), so new applications are made by supplying a command, not by
/// re-writing the run method.
/// </summary>
/// <typeparam name="TResult">What the command produces; it is discarded, only completion matters.</typeparam>
internal class CommandApplication<TResult> : IApplication
{
    /// <summary>The work performed on each run.</summary>
    private readonly ICommand<TResult> _command;

    /// <summary>Chooses the exit code reported when the command completes.</summary>
    private readonly IExitCodePolicy<TResult> _policy;

    /// <summary>Creates an application around a command that reports a fixed exit code.</summary>
    /// <param name="command">The work to perform on each run.</param>
    /// <param name="onCompletion">The exit code reported when the command completes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public CommandApplication(ICommand<TResult> command, ExitCode onCompletion)
        : this(command, new FixedExitCodePolicy<TResult>(onCompletion))
    {
    }

    /// <summary>Creates an application around a command whose exit code a policy chooses.</summary>
    /// <param name="command">The work to perform on each run.</param>
    /// <param name="policy">Chooses the exit code from the command's result.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public CommandApplication(ICommand<TResult> command, IExitCodePolicy<TResult> policy)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command), $"A {TypeNames.Of(GetType())} has no command to run.");
        }

        if (policy is null)
        {
            throw new ArgumentNullException(nameof(policy), $"A {TypeNames.Of(GetType())} cannot turn a {TypeNames.Of(typeof(TResult))} result into an exit code without a policy.");
        }

        _command = CommandStack.Safe(command);
        _policy = ExitCodePolicyStack.Safe(policy);
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the command throws propagates; no exit code is reported.</exception>
    public ExitCode Run() => Complete(_command.Execute());

    /// <summary>
    /// Chooses the exit code once the command has completed (a Template Method hook). The default
    /// asks the exit code policy; a subclass can override it to map what
    /// the command produced to an exit code.
    /// </summary>
    /// <param name="result">What the command produced.</param>
    /// <returns>The exit code to report; by default the one the policy chooses.</returns>
    protected virtual ExitCode Complete(TResult result) => CommandOutcome<TResult>.Of(result).CodeUnder(_policy);
}
