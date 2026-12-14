using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Application.Commands.Decorators;

/// <summary>
/// Decorates an <see cref="ICommand{TResult}"/> so concurrent callers execute it one at a time.
/// Commands are the application's unit of work and may touch shared sinks, so serialising them
/// here gives every command the same thread-safety the application and its factory already have,
/// through the shared <see cref="ExclusiveGate"/>.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal sealed class SynchronizedCommand<TResult> : ICommand<TResult>
{
    /// <summary>The command that does the work.</summary>
    private readonly ICommand<TResult> _inner;

    /// <summary>Admits one execution at a time.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(SynchronizedCommand<TResult>));

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The command to serialise.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedCommand(ICommand<TResult> inner)
    {
        _inner = Argument.NotNull(inner);
    }

    /// <summary>Serialises a command's executions.</summary>
    /// <param name="command">The command to serialise.</param>
    /// <returns>A command executing <paramref name="command"/> one caller at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static SynchronizedCommand<TResult> Over(ICommand<TResult> command) => new(command);

    /// <inheritdoc />
    public TResult Execute() => _gate.Compute(_inner, static command => command.Execute());
}
