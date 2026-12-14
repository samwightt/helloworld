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
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FormattingException(object formatter, object value, Exception cause)
        : base(Wording(formatter, value), Argument.NotNull(cause))
    {
        FormatterName = TypeNames.Of(formatter);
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
