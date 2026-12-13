using Halcyon.Domain.Patterns.Sequencing;

namespace Halcyon.Application.Commands;

/// <summary>
/// Assembles the production layers around a command, in one place, like the application's other
/// stacks: the standard layers are folded innermost first. Command applications ask for "a command,
/// made safe" instead of choosing decorators themselves.
/// </summary>
internal static class CommandStack
{
    /// <summary>Wraps a command in the standard layers.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <param name="command">The command to make safe.</param>
    /// <returns>A command that runs <paramref name="command"/> and verifies the result it produces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static ICommand<TResult> Safe<TResult>(ICommand<TResult> command) =>
        Chain<ICommandLayer<TResult>>.Of([CommandLayers.Checked<TResult>()])
            .Wrapped(Argument.NotNull(command), static (inner, layer) => layer.Wrap(inner));
}
