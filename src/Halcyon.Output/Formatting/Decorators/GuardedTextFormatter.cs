using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Output.Formatting.Stacking;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Decorates an <see cref="ITextFormatter{T}"/> so a missing value is refused before it reaches the
/// formatter, with the same <see cref="ArgumentNullException"/> whichever formatter is behind it.
/// The channels used to check the value inline before formatting; it is a property of "a formatter
/// made safe", not of one channel, so it is a layer of the <see cref="FormatterStack"/> and a formatter
/// implementation never has to guard its own input.
/// </summary>
/// <typeparam name="T">The type of value the formatter renders.</typeparam>
internal sealed class GuardedTextFormatter<T> : Decorator<ITextFormatter<T>>, ITextFormatter<T>
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedTextFormatter(ITextFormatter<T> inner) : base(inner)
    {
    }

    /// <summary>Wraps a formatter so values are checked before it sees them.</summary>
    /// <param name="formatter">The formatter to guard.</param>
    /// <returns>A formatter that refuses a missing value and otherwise formats with <paramref name="formatter"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static GuardedTextFormatter<T> Over(ITextFormatter<T> formatter) => new(formatter);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(T value)
    {
        if (value is null)
        {
            throw Absence.Asked($"The formatter {Decorations.Describe(Inner)}", "to format", TypeNames.Of(typeof(T)), nameof(value));
        }

        return Inner.Format(value);
    }
}
