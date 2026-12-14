using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Decorates an <see cref="ITextFormatter{T}"/> so it refuses to format a value from inside the
/// formatting of another. A formatter that formats a nested value through the very formatter that
/// is calling it would otherwise recurse until the stack overflowed; with this layer the loop is
/// reported by name, and the shared <see cref="ReentryGuard"/> releases itself even when
/// formatting fails.
/// </summary>
/// <typeparam name="T">The type of value formatted.</typeparam>
internal sealed class NonReentrantTextFormatter<T> : Decorator<ITextFormatter<T>>, ITextFormatter<T>
{
    /// <summary>The breach of a value formatted from inside the formatting of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("formatter", "to format", "formatting");

    /// <summary>Refuses a format started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantTextFormatter(ITextFormatter<T> inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a formatter so it cannot be re-entered.</summary>
    /// <param name="formatter">The formatter to guard.</param>
    /// <returns>A formatter that formats one value at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static NonReentrantTextFormatter<T> Over(ITextFormatter<T> formatter) => new(formatter);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A value is already being formatted.</exception>
    public string Format(T value) => _guard.Compute((Inner, value), FormatThrough);

    /// <summary>Formats a value with the wrapped formatter while the guard is held.</summary>
    /// <param name="call">The wrapped formatter and the value to format.</param>
    /// <returns>The text the wrapped formatter produced.</returns>
    private static string FormatThrough((ITextFormatter<T> Formatter, T Value) call)
    {
        var text = call.Formatter.Format(call.Value);
        return text;
    }
}
