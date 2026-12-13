using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Application.Commands;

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
    /// <summary>The breach of a command asked to execute from inside its own execution.</summary>
    private static readonly Breach Reentered = Breach.Of("The command was asked to execute while it was already executing.");

    /// <summary>The command that does the work.</summary>
    private readonly ICommand<TResult> _inner;

    /// <summary>Refuses an execution started while another is in progress, and always releases afterwards.</summary>
    private readonly ReentryGuard _guard = ReentryGuard.Reporting(Reentered);

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The command to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantCommand(ICommand<TResult> inner)
    {
        _inner = Argument.NotNull(inner);
    }

    /// <summary>Guards a command against re-entrant execution.</summary>
    /// <param name="command">The command to guard.</param>
    /// <returns>A command that executes <paramref name="command"/> one execution at a time on any one call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static NonReentrantCommand<TResult> Over(ICommand<TResult> command) => new(command);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">An execution is already in progress.</exception>
    public TResult Execute() => _guard.Compute(_inner, static command => command.Execute());
}
