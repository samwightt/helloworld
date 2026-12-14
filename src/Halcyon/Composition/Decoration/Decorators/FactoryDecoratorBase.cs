using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Composition.Factories;
using Halcyon.Domain.Text;

namespace Halcyon.Composition.Decoration.Decorators;

/// <summary>
/// Template Method base for <see cref="IApplicationFactoryDecorator"/> stages. It owns the contract
/// every stage shares (the factory to wrap must not be <see langword="null"/>, and the result
/// is never <see langword="null"/>) so concrete stages implement only <see cref="DecorateCore"/>
/// and cannot forget or reorder those checks.
/// </summary>
internal abstract class FactoryDecoratorBase : IApplicationFactoryDecorator
{
    /// <summary>Validates the factory, wraps it with the stage's concern, and validates the result.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <returns>A factory whose applications carry this stage's concern.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The stage produced no factory.</exception>
    public IApplicationFactory Decorate(IApplicationFactory inner)
    {
        if (inner is null)
        {
            throw new ArgumentNullException(nameof(inner), $"{TypeNames.Of(this)} has no factory to decorate.");
        }

        return DecorateCore(inner)
            ?? throw Breach.Produced(this, "factory").ToException();
    }

    /// <summary>Wraps an already validated factory with the stage's concern.</summary>
    /// <param name="inner">The factory to wrap; never <see langword="null"/>.</param>
    /// <returns>The wrapping factory.</returns>
    protected abstract IApplicationFactory DecorateCore(IApplicationFactory inner);
}
