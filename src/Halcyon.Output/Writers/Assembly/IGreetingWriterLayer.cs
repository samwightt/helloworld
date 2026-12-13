namespace Halcyon.Output.Writers.Assembly;

/// <summary>
/// One layer of the standard greeting writer stack (a Strategy for how to wrap a writer): adds a
/// single concern around the writer beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order of the stack is data held in one place and each concern can be
/// tested, reordered or omitted without touching the others.
/// </summary>
internal interface IGreetingWriterLayer
{
    /// <summary>Wraps a writer with this layer's concern.</summary>
    /// <param name="inner">The writer beneath this layer.</param>
    /// <returns>A writer that delivers through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IGreetingWriter Wrap(IGreetingWriter inner);
}
