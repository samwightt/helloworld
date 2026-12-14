using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Commands.Decorators;
namespace Halcyon.Application.Commands.Stacking;

/// <summary>The standard layers of the command stack, one named instance per concern.</summary>
internal static class CommandLayers
{
    /// <summary>Creates the layer that turns a command producing no result into a named failure.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <returns>A layer wrapping commands in <see cref="ResultCheckedCommand{TResult}"/>.</returns>
    public static ICommandLayer<TResult> Checked<TResult>() => new CheckedLayer<TResult>();

    /// <summary>Creates the layer that refuses to execute from inside an execution, reporting a looping command by name.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <returns>A layer wrapping commands in <see cref="NonReentrantCommand{TResult}"/>.</returns>
    public static ICommandLayer<TResult> NonReentrant<TResult>() => new NonReentrantLayer<TResult>();

    /// <summary>Creates the layer that lets one caller at a time execute a command.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <returns>A layer wrapping commands in <see cref="SynchronizedCommand{TResult}"/>.</returns>
    public static ICommandLayer<TResult> Synchronized<TResult>() => new SynchronizedLayer<TResult>();

    /// <summary>The layer that checks the results commands produce.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    private sealed class CheckedLayer<TResult>() : Named("Checked"), ICommandLayer<TResult>
    {
        /// <inheritdoc />
        public ICommand<TResult> Wrap(ICommand<TResult> inner) => ResultCheckedCommand<TResult>.Over(inner);
    }

    /// <summary>The layer that guards against re-entrant execution.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    private sealed class NonReentrantLayer<TResult>() : Named("NonReentrant"), ICommandLayer<TResult>
    {
        /// <inheritdoc />
        public ICommand<TResult> Wrap(ICommand<TResult> inner) => NonReentrantCommand<TResult>.Over(inner);
    }

    /// <summary>The layer that serialises executions.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    private sealed class SynchronizedLayer<TResult>() : Named("Synchronized"), ICommandLayer<TResult>
    {
        /// <inheritdoc />
        public ICommand<TResult> Wrap(ICommand<TResult> inner) => SynchronizedCommand<TResult>.Over(inner);
    }
}
