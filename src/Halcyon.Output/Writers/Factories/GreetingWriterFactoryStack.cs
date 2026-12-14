using Halcyon.Domain.Text;
using Halcyon.Output.Failures;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Assembles the production layers around a greeting writer factory, in one place, like the other
/// stacks: the standard layers are folded innermost first. Terminals ask for "a factory, made safe"
/// instead of choosing decorators themselves.
/// </summary>
internal static class GreetingWriterFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingWriterFactoryLayer> Layers =
        Chain<IGreetingWriterFactoryLayer>.Of([GreetingWriterFactoryLayers.Checked, GreetingWriterFactoryLayers.NonReentrant])
            .ValidatorInnermost(GreetingWriterFactoryLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(GreetingWriterFactoryLayers.NonReentrant);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s writers and verifies each one exists.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IGreetingWriterFactory Safe(IGreetingWriterFactory factory) =>
        Layers.WrappedOnce<IGreetingWriterFactory, NonReentrantGreetingWriterFactory>(Argument.NotNull(factory, typeof(GreetingWriterFactoryStack)), static (inner, layer) => layer.Wrap(inner));

    /// <summary>Creates a writer through a factory made safe, naming the factory and formatter if that fails.</summary>
    /// <param name="factory">The factory the caller chose, before any layers.</param>
    /// <param name="output">Where the writer writes.</param>
    /// <param name="formatter">How the writer words greetings.</param>
    /// <returns>The writer the safe factory creates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/>, <paramref name="output"/> or <paramref name="formatter"/> is <see langword="null"/>; a missing sink is named in the message.</exception>
    /// <exception cref="WriterCreationException">The factory or one of its layers failed, other than fatally.</exception>
    public static IGreetingWriter Create(IGreetingWriterFactory factory, ILineSink output, IGreetingFormatter formatter)
    {
        var safe = Safe(factory);
        if (output is null)
        {
            throw new ArgumentNullException(nameof(output), $"{TypeNames.Of(factory)} cannot create a greeting writer without a sink to write to.");
        }

        if (formatter is null)
        {
            throw new ArgumentNullException(nameof(formatter), $"{TypeNames.Of(factory)} cannot create a greeting writer without a formatter.");
        }

        try
        {
            return safe.Create(output, formatter);
        }
        catch (Exception failure) when (OutputFailure.Dresses<WriterCreationException>(failure))
        {
            throw new WriterCreationException(factory, formatter, failure);
        }
    }
}
