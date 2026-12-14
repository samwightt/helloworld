using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Stacking;

/// <summary>
/// Assembles the production layers around an application, in one place, like the stacks beneath it
/// (<see cref="Commands.CommandStack"/>, the deliverer, writer and formatter stacks): the standard
/// layers are folded innermost first, so an application that returns no exit code fails where it
/// happened. The entry point asks for "an application, made safe" instead of choosing decorators.
/// </summary>
internal static class ApplicationStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IApplicationLayer> Layers = Chain<IApplicationLayer>.Of([ApplicationLayers.Checked, ApplicationLayers.NonReentrant, ApplicationLayers.Synchronized])
            .ValidatorInnermost(ApplicationLayers.Checked)
            .DistinctLayerTypes()
            .LockOutsideGuard(ApplicationLayers.Synchronized, ApplicationLayers.NonReentrant);

    /// <summary>Wraps an application in the standard layers.</summary>
    /// <param name="application">The application to make safe.</param>
    /// <returns>An application that runs <paramref name="application"/> and verifies the exit code it returns; <paramref name="application"/> itself when it is already made safe.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    public static IApplication Safe(IApplication application) =>
        Layers.WrappedOnce<IApplication, SynchronizedApplication>(Argument.NotNull(application, typeof(ApplicationStack)), static (inner, layer) => layer.Wrap(inner));
}
