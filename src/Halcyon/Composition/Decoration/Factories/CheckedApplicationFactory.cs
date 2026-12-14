using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// Decorates an <see cref="IApplicationFactory"/> so a factory that breaks its contract by creating
/// no application fails where it happened, with a clear message, instead of surfacing as a null
/// reference when the host tries to run it. The factory-side counterpart of the checked greeting
/// sources and renderers, and the safety net the host puts under whatever factory it is given.
/// </summary>
internal sealed class CheckedApplicationFactory : WrappingApplicationFactory
{
    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedApplicationFactory(IApplicationFactory inner) : base(inner)
    {
    }

    /// <summary>Wraps a factory so the applications it creates are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s applications, or fails if it creates none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedApplicationFactory Over(IApplicationFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory created no application.</exception>
    protected override IApplication Wrap(IApplication application) =>
        application ?? throw NoApplication().ToException();

    /// <summary>Words the failure of a factory that creates nothing, naming the factory and where to look.</summary>
    /// <returns>
    /// The breach naming the whole chain of the wrapped factory; in a chain, either the innermost factory created nothing or
    /// one of the factories wrapped around it replaced the application with nothing.
    /// </returns>
    private Breach NoApplication()
    {
        return Breach.Of($"The application factory {Decorations.Describe(Inner)} created no application. {Decorations.Blame(Inner, "created nothing", "dropped the application")}");
    }
}
