using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Composition.Support;

namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// The marker of a factory that already carries the standard layers (an Identity Map for safety):
/// it wraps the fully layered factory and says so by its type, so anything that would layer it again
/// can see it is done and keep the factory as it is. Without the marker, every hand-over between hosts
/// would stack another copy of every layer, each copy checking what the one inside it already checked.
/// </summary>
internal sealed class SafeApplicationFactory : IApplicationFactory
{
    /// <summary>The factory with the standard layers already applied.</summary>
    private readonly IApplicationFactory _layered;

    /// <summary>Marks a layered factory as safe.</summary>
    /// <param name="layered">The factory with the standard layers already applied.</param>
    /// <exception cref="ArgumentNullException"><paramref name="layered"/> is <see langword="null"/>.</exception>
    private SafeApplicationFactory(IApplicationFactory layered)
    {
        _layered = Require.NotNull(layered, typeof(SafeApplicationFactory));
    }

    /// <summary>Marks an already layered factory as safe.</summary>
    /// <param name="layered">The factory with the standard layers already applied.</param>
    /// <returns>A factory that creates through <paramref name="layered"/> and is recognised as safe.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layered"/> is <see langword="null"/>.</exception>
    public static SafeApplicationFactory Marking(IApplicationFactory layered) => new(layered);

    /// <summary>Creates an application through the layered factory.</summary>
    /// <returns>Whatever the layered factory creates.</returns>
    public IApplication Create() => _layered.Create();
}
