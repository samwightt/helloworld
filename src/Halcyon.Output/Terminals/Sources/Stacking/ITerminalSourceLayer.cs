namespace Halcyon.Output.Terminals.Sources.Stacking;

/// <summary>
/// One layer of the standard terminal source stack (a Strategy for how to wrap a source): adds a
/// single concern around the source beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="TerminalSourceStack"/> alone.
/// </summary>
internal interface ITerminalSourceLayer
{
    /// <summary>Wraps a terminal source with this layer's concern.</summary>
    /// <param name="inner">The source beneath this layer.</param>
    /// <returns>A source that opens terminals through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    ITerminalSource Wrap(ITerminalSource inner);
}
