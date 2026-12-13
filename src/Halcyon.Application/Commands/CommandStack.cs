using Halcyon.Application.Delivery.Deliverers.Stacking;
namespace Halcyon.Application.Commands;

/// <summary>
/// Assembles the production layers around a command, in one place, as <see cref="DelivererStack"/>
/// does for deliverers: today a command's result is checked so that a command that completes
/// without producing one fails where it happened. Applications ask the stack for "a command, made
/// safe" instead of choosing the decorators themselves, so a layer added later is added once and
/// every application gets it.
/// </summary>
internal static class CommandStack
{
    /// <summary>Wraps a command in the standard layers.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <param name="command">The command to make safe.</param>
    /// <returns>A command that executes <paramref name="command"/> and verifies its result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="command"/> is <see langword="null"/>.</exception>
    public static ICommand<TResult> Safe<TResult>(ICommand<TResult> command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var checkedResults = ResultCheckedCommand<TResult>.Over(command);
        return checkedResults;
    }
}
