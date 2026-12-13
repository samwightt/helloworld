using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
namespace Halcyon.Output.Formatting.Stacking;

using Halcyon.Output.Formatting.Decorators;

/// <summary>
/// One layer of the standard formatter stack (a Strategy for how to wrap a formatter): adds a single
/// concern around the formatter beneath it, whatever that formatter formats. A layer knows what it
/// adds but not where in the stack it sits, so the order lives in <see cref="FormatterStack"/> alone.
/// </summary>
internal interface ITextFormatterLayer
{
    /// <summary>Wraps a formatter with this layer's concern.</summary>
    /// <typeparam name="T">What the formatter formats.</typeparam>
    /// <param name="inner">The formatter beneath this layer.</param>
    /// <returns>A formatter that formats through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    ITextFormatter<T> Wrap<T>(ITextFormatter<T> inner);
}
