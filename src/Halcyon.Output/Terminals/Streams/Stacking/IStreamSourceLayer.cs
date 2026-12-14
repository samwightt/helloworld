namespace Halcyon.Output.Terminals.Streams.Stacking;

/// <summary>
/// One layer of the standard stream source stack (a Strategy for how to wrap a stream source): adds a
/// single concern around the stream source beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="StreamSourceStack"/> alone.
/// </summary>
internal interface IStreamSourceLayer
{
    /// <summary>Wraps a stream source with this layer's concern.</summary>
    /// <param name="inner">The stream source beneath this layer.</param>
    /// <returns>A stream source that delegates to <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IStreamSource Wrap(IStreamSource inner);
}
