namespace Halcyon.Domain.Patterns.Decoration;

/// <summary>
/// What every <see cref="Decorator{TInner}"/> can say without knowing its role: which object it wraps.
/// Lets code that assembles stacks of decorators check, for any role, that a layer really wrapped the
/// subject it was handed instead of quietly replacing it.
/// </summary>
internal interface IWrapping
{
    /// <summary>The object this decorator wraps.</summary>
    object Wrapped { get; }
}
