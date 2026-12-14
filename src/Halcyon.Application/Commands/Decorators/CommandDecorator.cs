using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Commands.Decorators;

/// <summary>
/// Base for commands that wrap another <see cref="ICommand{TResult}"/> and act on what it
/// produces (the Decorator pattern joined to a Template Method). It holds and validates the wrapped
/// command once, as the decorator bases for applications, writers, deliverers and policies do,
/// executes it, and hands the result to <see cref="Review"/>. A concrete decorator supplies only
/// what it does with a result, and the order "execute first, then review" is fixed here.
/// </summary>
/// <typeparam name="TResult">What the command produces.</typeparam>
internal abstract class CommandDecorator<TResult> : Decorator<ICommand<TResult>>, ICommand<TResult>
{
    /// <summary>Stores the wrapped command.</summary>
    /// <param name="inner">The command being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected CommandDecorator(ICommand<TResult> inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped command or <see cref="Review"/> throws propagates.</exception>
    public TResult Execute() => Review(Inner.Execute());

    /// <summary>Acts on what the wrapped command produced.</summary>
    /// <param name="result">What the wrapped command returned, which may be missing if it broke its contract.</param>
    /// <returns>The result to hand back to the caller.</returns>
    protected abstract TResult Review(TResult result);
}
