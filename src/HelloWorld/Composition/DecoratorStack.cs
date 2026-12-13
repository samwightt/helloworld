namespace HelloWorld.Composition;

/// <summary>
/// An ordered list of <see cref="IApplicationFactoryDecorator"/> stages applied to a factory,
/// innermost first. A pipeline object that owns the one rule of stacking (the first stage wraps
/// the factory, each later stage wraps the result of the one before) so callers hand over the
/// stages and never write the fold themselves.
/// </summary>
internal sealed class DecoratorStack
{
    /// <summary>The stages, in the order they are applied.</summary>
    private readonly IApplicationFactoryDecorator[] _stages;

    /// <summary>A stack with no stages: applying it returns the factory unchanged.</summary>
    public static DecoratorStack Empty { get; } = new([]);

    /// <summary>Creates a stack from the given stages.</summary>
    /// <param name="stages">The stages in application order; copied, so later changes to the source do not affect the stack.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stages"/> or any stage is <see langword="null"/>.</exception>
    public DecoratorStack(IEnumerable<IApplicationFactoryDecorator> stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        _stages = stages.ToArray();
        if (Array.Exists(_stages, stage => stage is null))
        {
            throw new ArgumentNullException(nameof(stages), "A stage must not be null.");
        }
    }

    /// <summary>Adds a stage outside every existing one.</summary>
    /// <param name="stage">The stage to apply after the current ones.</param>
    /// <returns>A new stack ending with <paramref name="stage"/>; this stack is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stage"/> is <see langword="null"/>.</exception>
    public DecoratorStack Then(IApplicationFactoryDecorator stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        return new DecoratorStack(_stages.Append(stage));
    }

    /// <summary>Wraps a factory in every stage, the first stage innermost.</summary>
    /// <param name="factory">The factory to decorate.</param>
    /// <returns>The decorated factory, or <paramref name="factory"/> itself when the stack is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public IApplicationFactory Apply(IApplicationFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return _stages.Aggregate(factory, (inner, stage) => stage.Decorate(inner));
    }
}
