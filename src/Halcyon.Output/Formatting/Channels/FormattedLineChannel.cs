using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Output.Failures;
using Halcyon.Output.Formatting.Stacking;
using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Formatting.Channels;

/// <summary>
/// The "format, then write one line" pipeline as an object of its own: a value goes in, a
/// formatter turns it into text, and the text goes to a sink as one line. Writers use it by
/// composition, so the behaviour is not tied to a base class and can be used and tested alone.
/// </summary>
/// <typeparam name="T">The type of value sent through the channel.</typeparam>
internal sealed class FormattedLineChannel<T>
{
    /// <summary>The destination each line is written to.</summary>
    private readonly ILineSink _output;

    /// <summary>Renders each value to the text that gets written.</summary>
    private readonly ITextFormatter<T> _formatter;

    /// <summary>The formatter the caller chose, before any layers, kept to name it in a failure.</summary>
    private readonly ITextFormatter<T> _chosen;

    /// <summary>How many values have been offered for formatting; bumped with <see cref="Interlocked"/>.</summary>
    private long _requests;

    /// <summary>How many requests have failed in the formatter; bumped with <see cref="Interlocked"/>.</summary>
    private long _failed;

    /// <summary>Creates a channel from its sink and formatter.</summary>
    /// <param name="output">The destination for lines.</param>
    /// <param name="formatter">Renders each value to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FormattedLineChannel(ILineSink output, ITextFormatter<T> formatter)
    {
        _output = Argument.NotNull(output);
        _chosen = formatter;
        _formatter = FormatterStack.Safe(formatter);
    }

    /// <summary>Creates a channel through a named factory, so callers say what they are building rather than calling the constructor.</summary>
    /// <param name="output">The destination for lines.</param>
    /// <param name="formatter">Renders each value to text.</param>
    /// <returns>A channel that formats values with <paramref name="formatter"/> and writes them to <paramref name="output"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FormattedLineChannel<T> Over(ILineSink output, ITextFormatter<T> formatter) => new(output, formatter);

    /// <summary>Renders a value to the text of its line without writing it.</summary>
    /// <param name="value">The value to render.</param>
    /// <returns>The text the formatter produces for <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Render(T value) => Format(value).Text;

    /// <summary>Formats a value into a <see cref="FormattedLine"/> without writing it.</summary>
    /// <param name="value">The value to format.</param>
    /// <returns>The line the formatter produces for <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormattingException">The formatter or one of its layers failed, other than fatally.</exception>
    public FormattedLine Format(T value)
    {
        if (value is null)
        {
            throw Absence.Asked($"The formatting channel for {TypeNames.Of(typeof(T))}", "to format", "value", nameof(value));
        }

        var sequence = Interlocked.Increment(ref _requests);
        try
        {
            return FormattedLine.Of(_formatter.Format(value));
        }
        catch (Exception failure) when (OutputFailure.Dresses<FormattingException>(failure))
        {
            throw new FormattingException(_chosen, value, failure, sequence, Interlocked.Increment(ref _failed) - 1);
        }
    }

    /// <summary>Renders a value and writes the text as one line.</summary>
    /// <param name="value">The value to send.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public void Send(T value) => Format(value).WriteTo(_output);
}
