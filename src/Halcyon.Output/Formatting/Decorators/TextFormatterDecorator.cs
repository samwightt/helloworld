using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Base for formatters that wrap another <see cref="ITextFormatter{T}"/> and add behaviour around
/// it (the Decorator pattern, with a Template Method hook). Holds and validates the wrapped
/// formatter once and fixes the "ask the inner formatter" step, as the greeting source decorator
/// does for sources, so each concrete decorator supplies only what it does to the text.
/// </summary>
/// <typeparam name="T">The type of value rendered.</typeparam>
internal abstract class TextFormatterDecorator<T> : Decorator<ITextFormatter<T>>, ITextFormatter<T>
{
    /// <summary>Stores the wrapped formatter.</summary>
    /// <param name="inner">The formatter being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected TextFormatterDecorator(ITextFormatter<T> inner) : base(inner)
    {
    }

    /// <summary>Renders the value with the wrapped formatter and passes the text through <see cref="Review"/>.</summary>
    /// <param name="value">The value to render.</param>
    /// <returns>The reviewed text.</returns>
    /// <exception cref="Exception">Whatever the wrapped formatter or <see cref="Review"/> throws propagates.</exception>
    public string Format(T value) => Review(Inner.Format(value));

    /// <summary>
    /// The one step a concrete decorator supplies: what to do with the text the wrapped formatter
    /// produced.
    /// </summary>
    /// <param name="text">What the wrapped formatter returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The text this decorator supplies.</returns>
    protected abstract string Review(string? text);
}
