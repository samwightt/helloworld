using Halcyon.Application.Commands.Decorators;
namespace Halcyon.Application.Commands.Stacking;

/// <summary>
/// One layer of the standard command stack (a Strategy for how to wrap a command): adds a single
/// concern around the command beneath it. A layer knows what it adds but not where in the stack it
/// sits, so the order lives in <see cref="CommandStack"/> alone.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal interface ICommandLayer<TResult>
{
    /// <summary>Wraps a command with this layer's concern.</summary>
    /// <param name="inner">The command beneath this layer.</param>
    /// <returns>A command that delegates to <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    ICommand<TResult> Wrap(ICommand<TResult> inner);
}
