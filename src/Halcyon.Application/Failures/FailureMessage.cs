using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;

namespace Halcyon.Application.Failures;

/// <summary>
/// The human-readable message describing a failure (a value object). It is the one place that
/// decides which part of an <see cref="Exception"/> is shown to the user, so layouts and
/// reporters format a message instead of each reaching into the exception themselves.
/// </summary>
internal sealed record FailureMessage
{
    /// <summary>Creates a message from its text.</summary>
    /// <param name="text">The message text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    private FailureMessage(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "A failure message cannot be made from missing text.");
        }

        Text = text;
    }

    /// <summary>The message text, on one line.</summary>
    public string Text { get; }

    /// <summary>The longest message shown whole; a failure that explains itself at greater length is cut short with an ellipsis.</summary>
    public const int LongestShown = 400;

    /// <summary>Extracts the message that describes a failure.</summary>
    /// <param name="failure">The failure to describe.</param>
    /// <returns>
    /// A message carrying <paramref name="failure"/>'s <see cref="Exception.Message"/> on one line: runs of
    /// white space (line breaks included) become a single space, a blank message is replaced by the
    /// failure's type name, and a very long one is cut at <see cref="LongestShown"/> characters.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static FailureMessage From(Exception failure)
    {
        if (failure is null)
        {
            throw Absence.Cannot("A failure message", "be made from", "failure", nameof(failure));
        }

        var text = failure is DoubleFailureException doubled ? Describe(doubled) : Say(failure);
        return new FailureMessage(LineText.Squeeze(text, LongestShown));
    }

    /// <summary>Words a failure whose handling failed as well: both causes, the run's first.</summary>
    /// <param name="doubled">The failure holding the run's failure and the policy's.</param>
    /// <returns>The run's message followed by the policy's, so a reader sees what failed and that reporting it failed too.</returns>
    private static string Describe(DoubleFailureException doubled)
    {
        var text = $"{Say(doubled.Original)} (and handling it failed: {Say(doubled.Handling)})";
        return doubled.Depth > 1 ? $"{text} {Lineage(doubled)}" : text;
    }

    /// <summary>Says how many handlers failed in turn and what the run first failed with.</summary>
    /// <param name="doubled">A double failure whose original was itself a double failure.</param>
    /// <returns>"[2 handlers failed in turn, after: the run's message]".</returns>
    private static string Lineage(DoubleFailureException doubled)
    {
        return $"[{doubled.Depth} handlers failed in turn, after: {Plain(doubled.Root)}]";
    }

    /// <summary>How many causes are followed down a failure's chain of inner exceptions.</summary>
    private const int CausesFollowed = 3;

    /// <summary>Says what one failure's message is, on a single line, even when it supplied none, followed by what caused it.</summary>
    /// <param name="failure">The failure to read.</param>
    /// <returns>
    /// The message with white space collapsed (or the failure's readable type name when it is blank), then
    /// " (caused by: ...)" for each inner exception, up to <see cref="CausesFollowed"/> deep; an aggregate
    /// already words its members in its own message, so its inner exceptions are not repeated.
    /// </returns>
    private static string Say(Exception failure)
    {
        var parts = new List<string> { Plain(failure) };
        var cause = failure is AggregateException ? null : failure.InnerException;
        while (cause is not null && parts.Count <= CausesFollowed)
        {
            parts.Add(Plain(cause));
            cause = cause is AggregateException ? null : cause.InnerException;
        }

        return string.Join(" (caused by: ", parts) + new string(')', parts.Count - 1);
    }

    /// <summary>Reads one exception's own message on a single line.</summary>
    /// <param name="failure">The failure to read.</param>
    /// <returns>The message with white space collapsed, or the failure's readable type name when it is blank.</returns>
    private static string Plain(Exception failure)
    {
        var collapsed = LineText.Squeeze(failure.Message);
        return collapsed.Length == 0 ? TypeNames.Of(failure) : collapsed;
    }

    public override string ToString() => Text;
}
