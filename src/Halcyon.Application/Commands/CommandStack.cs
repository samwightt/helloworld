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
        StandardLayers<TResult>().Wrapped(Argument.NotNull(command), static (inner, layer) => layer.Wrap(inner));

    /// <summary>The standard layers, innermost first: check the result, refuse re-entry, then serialise callers.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <returns>The ordered chain of layers.</returns>
    private static Chain<ICommandLayer<TResult>> StandardLayers<TResult>()
    {
        var checkedResult = CommandLayers.Checked<TResult>();
        var nonReentrant = CommandLayers.NonReentrant<TResult>();
        var synchronized = CommandLayers.Synchronized<TResult>();
        return Chain<ICommandLayer<TResult>>.Of([checkedResult, nonReentrant, synchronized]);
    }
}
