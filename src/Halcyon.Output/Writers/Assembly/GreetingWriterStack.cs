using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Writers.Decorators;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// Assembles the program's full greeting writer around a text writer, in one place: the text
/// writer sits inside a composite (so more destinations can be added later), inside a re-entrancy
/// guard, inside a synchronising decorator, behind an outermost null guard. The order matters (the guard's flag is only safe to
/// read because the gate outside it admits one delivery at a time), and knowing it is this class's
/// whole job, as <see cref="LineSinkStack"/> does for sinks. The builder keeps what was chosen; the
/// stack keeps how the choices are layered.
/// </summary>
internal static class GreetingWriterStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingWriterLayer> Layers = Chain<IGreetingWriterLayer>.Of(
    [
        GreetingWriterLayers.Destinations,
        GreetingWriterLayers.NonReentrant,
        GreetingWriterLayers.Synchronized,
        GreetingWriterLayers.Guarded,
    ]).LockOutsideGuard(GreetingWriterLayers.Synchronized, GreetingWriterLayers.NonReentrant)
     .ArgumentGuardOutermost(GreetingWriterLayers.Guarded);

    /// <summary>Builds the standard stack of writers around a text writer.</summary>
    /// <param name="text">The writer that renders and writes each greeting.</param>
    /// <returns>A synchronised, re-entrancy-guarded composite whose only destination is <paramref name="text"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static IGreetingWriter Around(IGreetingWriter text) =>
        Layers.WrappedOnce<IGreetingWriter, GuardedGreetingWriter>(Argument.NotNull(text, typeof(GreetingWriterStack)), static (writer, layer) => layer.Wrap(writer));
}
