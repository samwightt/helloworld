using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Sources.Decorators;

using Halcyon.Domain.Sources;

/// <summary>
/// Base for sources that wrap another <see cref="IGreetingSource"/> and add behaviour around it
/// (the Decorator pattern). Holds and validates the wrapped source once, as the application and
/// line sink decorators do, so each concrete decorator supplies only what it adds.
/// </summary>
internal abstract class GreetingSourceDecorator : Decorator<IGreetingSource>, IGreetingSource
{
    /// <summary>Stores the wrapped source.</summary>
    /// <param name="inner">The source being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingSourceDecorator(IGreetingSource inner) : base(inner)
    {
    }

    /// <summary>Takes the next greeting from the wrapped source and passes it through <see cref="Review"/>.</summary>
    /// <returns>The reviewed greeting.</returns>
    /// <exception cref="Exception">Whatever the wrapped source or <see cref="Review"/> throws propagates.</exception>
    public Greeting Next() => Review(Inner.Next());

    /// <summary>
    /// The one step a concrete decorator supplies (a Template Method hook): what to do with the
    /// greeting the wrapped source returned. The base keeps the "ask the inner source" step fixed.
    /// </summary>
    /// <param name="greeting">What the wrapped source returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The greeting this decorator supplies.</returns>
    protected abstract Greeting Review(Greeting? greeting);
}
