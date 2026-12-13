namespace Halcyon.Output.Sinks.Factories;

/// <summary>
/// One layer of the standard line sink factory stack (a Strategy for how to wrap a factory): adds a
/// single concern around the factory beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="LineSinkFactoryStack"/> alone.
/// </summary>
internal interface ILineSinkFactoryLayer
{
    /// <summary>Wraps a factory with this layer's concern.</summary>
    /// <param name="inner">The factory beneath this layer.</param>
    /// <returns>A factory that creates through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    ILineSinkFactory Wrap(ILineSinkFactory inner);
}
