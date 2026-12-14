namespace Halcyon.Domain.Patterns.Decoration;

/// <summary>
/// The part every decorator shares (the Decorator pattern): it wraps one other object that plays
/// the same role, and that object must exist. The decorator bases for applications, greeting
/// writers, line sinks, greeting sources and text formatters each used to hold and check their
/// wrapped object themselves; here it is written once, and each base only adds what its role needs.
/// </summary>
/// <typeparam name="TInner">The role being decorated, which the decorator also plays.</typeparam>
internal abstract class Decorator<TInner> : IWrapping
    where TInner : class
{
    /// <summary>Stores the wrapped object.</summary>
    /// <param name="inner">The object being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected Decorator(TInner inner)
    {
        Inner = Argument.NotNull(inner);
    }

    /// <summary>The object being decorated.</summary>
    protected TInner Inner { get; }

    /// <inheritdoc />
    object IWrapping.Wrapped => Inner;
}
