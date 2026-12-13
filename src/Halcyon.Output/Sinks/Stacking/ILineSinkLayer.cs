namespace Halcyon.Output.Sinks.Stacking;

/// <summary>
/// One layer of the standard line sink stack (a Strategy for how to wrap a sink): adds a single
/// concern around the sink beneath it. A layer is given the writer the whole stack ends in, because
/// some concerns (flushing) act on that writer rather than on the sink beneath, and it knows what it
/// adds but not where in the stack it sits, so the order lives in one place.
/// </summary>
internal interface ILineSinkLayer
{
    /// <summary>Wraps a sink with this layer's concern.</summary>
    /// <param name="inner">The sink beneath this layer.</param>
    /// <param name="writer">The text writer the stack's innermost sink writes to.</param>
    /// <returns>A sink that writes through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    ILineSink Wrap(ILineSink inner, TextWriter writer);
}
