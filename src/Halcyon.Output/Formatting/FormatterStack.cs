namespace Halcyon.Output.Formatting;

/// <summary>
/// Assembles the production layers around a text formatter, in one place, as
/// <see cref="LineSinkStack"/> does for sinks and <see cref="GreetingWriterStack"/> does for
/// writers: today a formatter's text is checked, so a formatter that returns nothing fails where
/// it happened rather than writing a missing line. Channels ask the stack for "a formatter, made
/// safe" instead of choosing decorators themselves, so a layer added later is added once.
/// </summary>
internal static class FormatterStack
{
    /// <summary>Wraps a formatter in the standard layers.</summary>
    /// <typeparam name="T">The type of value the formatter renders.</typeparam>
    /// <param name="formatter">The formatter to make safe.</param>
    /// <returns>A formatter that renders with <paramref name="formatter"/> and verifies the text it returns.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static ITextFormatter<T> Safe<T>(ITextFormatter<T> formatter)
    {
        ArgumentNullException.ThrowIfNull(formatter);
        var checkedText = CheckedTextFormatter<T>.Over(formatter);
        return checkedText;
    }
}
