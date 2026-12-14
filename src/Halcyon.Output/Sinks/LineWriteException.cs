using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Output.Sinks;

/// <summary>
/// A line could not be written to its destination. A raw <see cref="IOException"/> from a writer
/// says only that a write failed ("The pipe is being closed"); this one says it was a line, how
/// long it was and what kind of writer refused it, with the writer's own exception kept as the
/// cause, so a failure reported to a person is traceable without a debugger.
/// </summary>
internal sealed class LineWriteException : IOException
{
    /// <summary>Creates the exception.</summary>
    /// <param name="line">The line that was being written.</param>
    /// <param name="writer">The writer that refused it.</param>
    /// <param name="cause">What the writer threw.</param>
    /// <param name="earlierLines">How many lines the sink wrote successfully before this one.</param>
    /// <param name="earlierFailures">How many lines the sink had already failed to write.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A count is negative.</exception>
    public LineWriteException(string line, TextWriter writer, Exception cause, long earlierLines = 0, long earlierFailures = 0)
        : this(line, writer, cause, "Could not write", earlierLines, earlierFailures)
    {
    }

    /// <summary>Creates the exception for a line that was written but could not be flushed to its destination.</summary>
    /// <param name="line">The line that was written.</param>
    /// <param name="writer">The writer that refused to flush.</param>
    /// <param name="cause">What the writer threw.</param>
    /// <param name="earlierLines">How many lines the sink wrote and flushed successfully before this one.</param>
    /// <param name="earlierFailures">How many lines the sink had already failed to flush.</param>
    /// <returns>An exception whose message says the line was written but not flushed, so a reader knows it may be lost rather than refused.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="earlierLines"/> is negative.</exception>
    public static LineWriteException WhileFlushing(string line, TextWriter writer, Exception cause, long earlierLines = 0, long earlierFailures = 0) =>
        new(line, writer, cause, "Wrote but could not flush", earlierLines, earlierFailures);

    /// <summary>Creates the exception with the opening words of its message.</summary>
    /// <param name="line">The line concerned.</param>
    /// <param name="writer">The writer that failed.</param>
    /// <param name="cause">What the writer threw.</param>
    /// <param name="did">What was being done: "Could not write" or "Wrote but could not flush".</param>
    /// <param name="earlierLines">How many lines went through the sink before this one.</param>
    /// <param name="earlierFailures">How many lines had already failed.</param>
    private LineWriteException(string line, TextWriter writer, Exception cause, string did, long earlierLines, long earlierFailures)
        : base(Wording(did, line, writer, cause) + History(earlierLines) + Repeats(earlierFailures), Argument.NotNull(cause, typeof(LineWriteException)))
    {
        LineLength = line.Length;
        EarlierLines = earlierLines;
        EarlierFailures = earlierFailures;
    }

    /// <summary>How many lines the sink had already failed to write before this failure.</summary>
    public long EarlierFailures { get; }

    /// <summary>Says whether this is a repeat, which separates a one-off hiccup from a destination that is gone for good.</summary>
    /// <param name="earlierFailures">How many lines had already failed.</param>
    /// <returns>An empty string for the first failure, else " [failure N of this sink]".</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="earlierFailures"/> is negative.</exception>
    private static string Repeats(long earlierFailures)
    {
        Bounds.NotNegative(earlierFailures, "The count of earlier failed line writes");
        return earlierFailures == 0 ? string.Empty : $" [failure {earlierFailures + 1} of this sink]";
    }

    /// <summary>How many lines the sink had written successfully before the one that failed.</summary>
    public long EarlierLines { get; }

    /// <summary>
    /// Says how the sink fared before the failure, which tells a destination that was never writable
    /// (nothing before it) from one that broke part-way (a closed pipe after some output).
    /// </summary>
    /// <param name="earlierLines">How many lines were written before.</param>
    /// <returns>An empty string for the first line, else " (it had written N line(s) without trouble)".</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="earlierLines"/> is negative.</exception>
    private static string History(long earlierLines)
    {
        Bounds.NotNegative(earlierLines, "The count of lines written before the failure");
        return earlierLines == 0 ? string.Empty : $" (it had written {earlierLines} line{(earlierLines == 1 ? string.Empty : "s")} without trouble)";
    }

    /// <summary>How many characters the line had, not counting its line terminator.</summary>
    public int LineLength { get; }

    /// <summary>
    /// Says whether a failure from a text writer is one this exception explains: an I/O failure, or the writer
    /// being closed or unable to write at all, which would otherwise reach the caller as a bare, unrelated type.
    /// </summary>
    /// <param name="failure">What the writer threw.</param>
    /// <returns><see langword="true"/> for an <see cref="IOException"/> (but not a <see cref="LineWriteException"/> already), an <see cref="ObjectDisposedException"/> or a <see cref="NotSupportedException"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Explains(Exception failure)
    {
        if (failure is null)
        {
            throw new ArgumentNullException(nameof(failure), "Deciding whether a line write explains a failure needs the failure, and 'failure' was null.");
        }
        return failure is not LineWriteException && failure is IOException or ObjectDisposedException or NotSupportedException;
    }

    /// <summary>The most characters of the line quoted in the message; a long line is cut with an ellipsis.</summary>
    private const int Quoted = 40;

    /// <summary>Words the failure.</summary>
    /// <param name="did">What was being done.</param>
    /// <param name="line">The line that was being written.</param>
    /// <param name="writer">The writer that refused it.</param>
    /// <param name="cause">What the writer threw.</param>
    /// <returns>"Could not write a line of 13 characters (\"Hello, World!\") to a StreamWriter: The pipe is being closed."</returns>
    private static string Wording(string did, string line, TextWriter writer, Exception cause) =>
        $"{did} a line of {Argument.NotNull(line).Length} characters (\"{Preview(line)}\") to a {TypeNames.Of(Argument.NotNull(writer))}: {Reason(Argument.NotNull(cause))}";

    /// <summary>Words what the writer failed with: the message of an I/O failure, or the type, message and likely cause of any other.</summary>
    /// <param name="cause">What the writer threw.</param>
    /// <returns>
    /// The bare message for an <see cref="IOException"/>; for the others the readable type name, the message and
    /// a hint at what probably went wrong (a closed writer, or one that cannot be written to).
    /// </returns>
    private static string Reason(Exception cause)
    {
        if (cause is IOException)
        {
            return cause.Message;
        }

        var hint = cause switch
        {
            ObjectDisposedException => "the writer was closed before the line was written",
            NotSupportedException => "the writer does not support writing",
            _ => string.Empty,
        };
        var described = $"{TypeNames.Of(cause)}: {cause.Message}";
        return hint.Length == 0 ? described : $"{described} (probably because {hint})";
    }

    /// <summary>Shortens a line to something that fits in a message.</summary>
    /// <param name="line">The line.</param>
    /// <returns>
    /// The line, or its first visible characters and an ellipsis when it has more than the limit. The cut is
    /// made between visible characters, so an emoji or an accented letter is never split in half.
    /// </returns>
    private static string Preview(string line)
    {
        var visible = new System.Globalization.StringInfo(line);
        return visible.LengthInTextElements <= Quoted ? line : $"{visible.SubstringByTextElements(0, Quoted - 1)}…";
    }
}
