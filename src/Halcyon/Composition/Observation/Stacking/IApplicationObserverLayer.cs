using Halcyon.Composition.Observation;
namespace Halcyon.Composition.Observation.Stacking;

/// <summary>
/// One layer of the standard application observer stack (a Strategy for how to wrap an observer):
/// adds a single concern around the observer beneath it. A layer knows what it adds but not where in
/// the stack it sits, so the order lives in <see cref="ApplicationObserverStack"/> alone.
/// </summary>
internal interface IApplicationObserverLayer
{
    /// <summary>Wraps an observer with this layer's concern.</summary>
    /// <param name="inner">The observer beneath this layer.</param>
    /// <returns>An observer that tells <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IApplicationObserver Wrap(IApplicationObserver inner);
}
