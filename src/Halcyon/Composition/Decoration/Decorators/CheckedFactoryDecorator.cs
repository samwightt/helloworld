using Halcyon.Composition.Factories;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Decoration.Decorators;

/// <summary>
/// Decorates an <see cref="IApplicationFactoryDecorator"/> so a stage that breaks its contract by
/// returning no factory fails at the stage, with a message naming the problem, instead of handing
/// the next stage (or the host) a missing factory that only fails when something is created from it.
/// <see cref="FactoryDecoratorBase"/> gives its own subclasses this check; this one gives it to every
/// stage, including stacks and stages written without the base.
/// </summary>
internal sealed class CheckedFactoryDecorator : IApplicationFactoryDecorator
{
    /// <summary>The breach of a stage that returns nothing.</summary>

    /// <summary>The stage whose results are checked.</summary>
    private readonly IApplicationFactoryDecorator _stage;

    /// <summary>Creates the decorator.</summary>
    /// <param name="stage">The stage to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stage"/> is <see langword="null"/>.</exception>
    private CheckedFactoryDecorator(IApplicationFactoryDecorator stage)
    {
        _stage = Require.NotNull(stage, typeof(CheckedFactoryDecorator));
    }

    /// <summary>Wraps a stage so the factories it returns are checked.</summary>
    /// <param name="stage">The stage to check.</param>
    /// <returns>A stage that decorates with <paramref name="stage"/> and fails if it returns no factory.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stage"/> is <see langword="null"/>.</exception>
    public static CheckedFactoryDecorator Over(IApplicationFactoryDecorator stage) => new(stage);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped stage returned no factory.</exception>
    public IApplicationFactory Decorate(IApplicationFactory inner) =>
        _stage.Decorate(inner) ?? throw NoFactory(inner).ToException();

    /// <summary>Words the failure of a decorator that returns no factory, naming the decorator and the factory it was given.</summary>
    /// <param name="inner">The factory the decorator was asked to decorate.</param>
    /// <returns>The breach naming the type of the decorator and the whole chain of <paramref name="inner"/>.</returns>
    private Breach NoFactory(IApplicationFactory inner) =>
        Breach.Of($"The factory decorator {TypeNames.Of(_stage)} returned no factory when decorating {Decorations.Describe(inner)}.");
}
