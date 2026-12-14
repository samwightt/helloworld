namespace Halcyon.Application.Failures;

/// <summary>
/// How a failure reads as text: a prefix followed by the exception's message. A value
/// object (the failure-side counterpart of the greeting layout) so the wording is data
/// that can be named, shared and compared instead of a string literal buried in a reporter.
/// </summary>
public sealed record FailureLayout : IFailureFormatter
{
    /// <summary>The standard layout: <c>error: message</c>.</summary>
    public static FailureLayout Error { get; } = new("error: ");

    /// <summary>Creates a layout with the given prefix.</summary>
    /// <param name="prefix">Text placed before the failure message.</param>
    /// <exception cref="ArgumentNullException"><paramref name="prefix"/> is <see langword="null"/>.</exception>
    public FailureLayout(string prefix)
    {
        if (prefix is null)
        {
            throw new ArgumentNullException(nameof(prefix), "A failure layout needs the prefix to print before a failure message; use an empty one for none.");
        }

        Prefix = prefix;
    }

    /// <summary>Text placed before the failure message.</summary>
    public string Prefix { get; }

    /// <inheritdoc />
    public string Format(Exception failure)
    {
        if (failure is null)
        {
            throw new ArgumentNullException(nameof(failure), "A failure layout has no failure to format.");
        }

        return $"{Prefix}{FailureMessage.From(failure)}";
    }
}
