namespace Halcyon.Domain.Sources.Stacking;

using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Sources;

/// <summary>
/// One layer of the standard greeting source stack (a Strategy for how to wrap a greeting source): adds a
/// single concern around the greeting source beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="GreetingSourceStack"/> alone.
/// </summary>
internal interface IGreetingSourceLayer
{
    /// <summary>Wraps a greeting source with this layer's concern.</summary>
    /// <param name="inner">The greeting source beneath this layer.</param>
    /// <returns>A greeting source that delegates to <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IGreetingSource Wrap(IGreetingSource inner);
}
