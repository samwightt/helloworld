using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Failures;

/// <summary>
/// A formatter failed to turn a value into a line. Names the formatter the caller handed in and the kind of
/// value it was given, so a failed run says which formatting step broke without the layers around the
/// formatter showing through.
/// </summary>
internal sealed class FormattingException : OutputFailure
{
    /// <summary>Creates the exception.</summary>
    /// <param name="formatter">The formatter the caller chose, before any layers.</param>
    /// <param name="value">The value that was being formatted.</param>
    /// <param name="cause">What the formatter threw.</param>
    /// <param name="sequence">Which request to the channel this was, counting from 1.</param>
    /// <param name="earlierFailures">How many requests to the channel had already failed.</param>
    /// <exception cref="ArgumentNullException">Any of the first four arguments is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is below 1 or <paramref name="earlierFailures"/> is negative.</exception>
    public FormattingException(object formatter, object value, Exception cause, long sequence = 1, long earlierFailures = 0)
        : base(Wording(formatter, value) + Place(sequence, earlierFailures), Argument.NotNull(cause))
    {
        FormatterName = TypeNames.Of(formatter);
        Sequence = sequence;
        EarlierFailures = earlierFailures;
    }

    /// <summary>Which request to the channel failed, counting from 1.</summary>
    public long Sequence { get; }

    /// <summary>How many requests to the channel had already failed.</summary>
    public long EarlierFailures { get; }

    /// <summary>
    /// Says where in the channel's life the failure fell, which separates a formatter that never worked
    /// from one that broke after working. The very first request failing says nothing extra.
    /// </summary>
    /// <param name="sequence">Which request this was.</param>
    /// <param name="earlierFailures">How many had failed before it.</param>
    /// <returns>An empty string for a first request with no earlier failure, else " (request 3, after 1 earlier failure)".</returns>
    /// <exception cref="ArgumentOutOfRangeException">A count is out of range.</exception>
    private static string Place(long sequence, long earlierFailures)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(earlierFailures);
        if (sequence == 1 && earlierFailures == 0)
        {
            return string.Empty;
        }

        var after = earlierFailures == 0 ? string.Empty : $", after {earlierFailures} earlier failure{(earlierFailures == 1 ? string.Empty : "s")}";
        return $" (request {sequence}{after})";
    }

    /// <summary>The readable type name of the formatter that failed.</summary>
    public string FormatterName { get; }

    /// <inheritdoc />
    protected override string Doing => "formatting a line";

    /// <summary>Words the failure; the cause is reported by whoever formats the failure, so it is not repeated.</summary>
    /// <param name="formatter">The formatter that failed.</param>
    /// <param name="value">The value it was given.</param>
    /// <returns>"Could not format a Greeting with GreetingLayout".</returns>
    private static string Wording(object formatter, object value) =>
        $"Could not format a {TypeNames.Of(Argument.NotNull(value))} with {TypeNames.Of(Argument.NotNull(formatter))}";
}
