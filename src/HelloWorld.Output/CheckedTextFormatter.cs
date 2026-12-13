using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ITextFormatter{T}"/> so a formatter that breaks its contract by
/// returning no text fails at the formatter, with a clear message, instead of surfacing later as
/// a null passed to a sink.
/// </summary>
/// <typeparam name="T">The type of value rendered.</typeparam>
internal sealed class CheckedTextFormatter<T> : ITextFormatter<T>
{
    /// <summary>The formatter whose output is checked.</summary>
    private readonly ITextFormatter<T> _inner;

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The formatter to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedTextFormatter(ITextFormatter<T> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Wraps a formatter so its output is checked.</summary>
    /// <param name="formatter">The formatter to check.</param>
    /// <returns>A formatter that renders as <paramref name="formatter"/> does, or fails if it renders no text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static CheckedTextFormatter<T> Over(ITextFormatter<T> formatter) => new(formatter);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped formatter returned no text.</exception>
    public string Format(T value) =>
        Contract.Honoured(_inner.Format(value), "The formatter returned no text.");
}
