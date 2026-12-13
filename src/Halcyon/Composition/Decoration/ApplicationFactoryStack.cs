using Halcyon.Composition.Support;
namespace Halcyon.Composition.Decoration;

/// <summary>
/// Assembles the layers every application factory gets before it is used, in one place, as
/// <c>CommandStack</c> does for commands: today the check that the factory really creates an
/// application. The host asks the stack for "a factory, made safe" instead of choosing decorators
/// itself, so a layer added later is added once and every host gets it.
/// </summary>
internal static class ApplicationFactoryStack
{
    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s applications and verifies each one exists.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IApplicationFactory Safe(IApplicationFactory factory)
    {
        Require.NotNull(factory);
        var checkedApplications = CheckedApplicationFactory.Over(factory);
        return checkedApplications;
    }
}
