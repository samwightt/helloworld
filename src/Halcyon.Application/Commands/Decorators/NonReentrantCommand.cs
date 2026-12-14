using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Application.Commands.Decorators;

/// <summary>
/// Decorates an <see cref="ICommand{TResult}"/> so it refuses to be executed again while it is still
/// executing: a command whose work reaches back to itself is reported by name instead of recursing
/// until the stack overflows. Commands are the application's unit of work, so they get the same
/// protection the application, its factory and the writers already have, built on the shared
/// <see cref="ReentryGuard"/> so the release is guaranteed even when the work fails.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal sealed class NonReentrantCommand<TResult> : ICommand<TResult>
{
    /// <summary>The command that does the work.</summary>
    private readonly ICommand<TResult> _inner;

    /// <summary>Refuses an execution started while another is in progress, and always releases afterwards.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The command to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantCommand(ICommand<TResult> inner)
    {
        _inner = Argument.NotNull(inner);
        _guard = ReentryGuard.Reporting(ReenteredBy(inner));
    }

    /// <summary>Words the breach of a command asked to execute from inside its own execution, naming the command.</summary>
    /// <param name="command">The command being guarded.</param>
    /// <returns>The breach naming the type of <paramref name="command"/>, so a loop through several commands says which one.</returns>
    private static Breach ReenteredBy(ICommand<TResult> command) =>
        Breach.WhileBusy($"command {TypeNames.Of(command)}", "to execute", "executing");

    /// <summary>Guards a command against re-entrant execution.</summary>
    /// <param name="command">The command to guard.</param>
    /// <returns>A command that executes <paramref name="command"/> one execution at a time on any one call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static NonReentrantCommand<TResult> Over(ICommand<TResult> command) => new(command);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">An execution is already in progress.</exception>
    public TResult Execute() => _guard.Compute(_inner, static command => command.Execute());
}
