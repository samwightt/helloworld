namespace HelloWorld.Output;

/// <summary>
/// Base for writers that turn a value into text with an <see cref="ITextFormatter{T}"/> and
/// write that text as one line to an <see cref="ILineSink"/>. Owns the shared
/// "format, then write a line" behaviour so subclasses only add their own vocabulary
/// (writing a greeting, reporting a failure, ...).
/// </summary>
/// <typeparam name="T">The type of value written.</typeparam>
public abstract class FormattedLineWriter<T>
{
    /// <summary>The destination each line is written to.</summary>
    private readonly ILineSink _output;

    /// <summary>Renders each value to the text that gets written.</summary>
    private readonly ITextFormatter<T> _formatter;

    /// <summary>Stores the sink and formatter.</summary>
    /// <param name="output">The destination for lines.</param>
    /// <param name="formatter">Renders each value to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    protected FormattedLineWriter(ILineSink output, ITextFormatter<T> formatter)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(formatter);
        _output = output;
        _formatter = formatter;
    }

    /// <summary>
    /// Renders a value to the text of its line without writing it, so the "format" half of the
    /// work is a step of its own that subclasses can reuse or tests can observe.
    /// </summary>
    /// <param name="value">The value to render.</param>
    /// <returns>The text the formatter produces for <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    protected string Render(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return _formatter.Format(value);
    }

    /// <summary>Formats the value and writes it as one line.</summary>
    /// <param name="value">The value to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    protected void WriteFormatted(T value) => _output.WriteLine(Render(value));
}
