using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Stacking;

/// <summary>
/// Base for decorators of an <see cref="IApplication"/> (the Decorator pattern): holds the wrapped
/// application and validates it once, so concrete decorators declare only the behaviour they add
/// around <see cref="Inner"/> instead of each re-implementing storage and null checks.
/// </summary>
internal abstract class ApplicationDecorator : Decorator<IApplication>, IApplication
{
    /// <summary>Wraps an application.</summary>
    /// <param name="inner">The application being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected ApplicationDecorator(IApplication inner) : base(inner)
    {
    }

    /// <inheritdoc />
    public abstract ExitCode Run();
}
