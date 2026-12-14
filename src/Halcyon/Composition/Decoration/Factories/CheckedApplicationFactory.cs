using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Domain.Patterns;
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
    /// <summary>The breach of a factory that creates nothing.</summary>
    private static readonly Breach NoApplication = Breach.Of("The application factory created no application.");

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
    protected override IApplication Wrap(IApplication application) => NoApplication.Unless(application);
}
