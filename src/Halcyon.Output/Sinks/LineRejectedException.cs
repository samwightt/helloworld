using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Lines;

namespace Halcyon.Output.Sinks;

/// <summary>
/// A sink refused a line because the text itself was unfit to write (it holds a line break, or a
/// character that cannot be shown), as opposed to a destination that failed. The exception is still an
/// <see cref="ArgumentException"/> about the <c>line</c> argument, as the bare check used to throw, but
/// it now says which sink refused, how many lines the sink had judged and refused before, and shows the
/// start of the line with its invisible characters made visible, so a rejected line can be found
/// without a debugger.
/// </summary>
internal sealed class LineRejectedException : ArgumentException
{
    /// <summary>The most characters of the refused line shown in the message.</summary>
    private const int PreviewLength = 40;

    /// <summary>Creates the exception.</summary>
    /// <param name="message">The full message.</param>
    /// <param name="cause">The check that refused the line; kept as the inner exception.</param>
    private LineRejectedException(string message, ArgumentException cause)
        : base(message, cause.ParamName, cause)
    {
    }

    /// <summary>Makes the exception for a refused line.</summary>
    /// <param name="sink">The sink that refused the line.</param>
    /// <param name="line">The refused line.</param>
    /// <param name="cause">The check that refused it.</param>
    /// <param name="history">Where this refusal fell in the sink's life, as <see cref="Halcyon.Domain.Patterns.Requests.RequestHistory"/> words it.</param>
    /// <returns>An exception saying which sink refused how long a line, and why.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static LineRejectedException By(object sink, string line, ArgumentException cause, string history)
    {
        Argument.NotNull(sink, typeof(LineRejectedException));
        Argument.NotNull(line, typeof(LineRejectedException));
        Argument.NotNull(cause, typeof(LineRejectedException));
        Argument.NotNull(history, typeof(LineRejectedException));
        var shown = LineText.Verbatim(line, PreviewLength);
        return new LineRejectedException(
            $"{TypeNames.Of(sink)} refused a line of {line.Length} characters (\"{shown}\"){history}: {ArgumentFailures.Reason(cause)}",
            cause);
    }
}
