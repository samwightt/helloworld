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
        ArgumentNullException.ThrowIfNull(text);
        Text = text;
    }

    /// <summary>The message text, exactly as the failure supplied it.</summary>
    public string Text { get; }

    /// <summary>Extracts the message that describes a failure.</summary>
    /// <param name="failure">The failure to describe.</param>
    /// <returns>A message carrying <paramref name="failure"/>'s <see cref="Exception.Message"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static FailureMessage From(Exception failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        return new FailureMessage(failure is DoubleFailureException doubled ? Describe(doubled) : failure.Message);
    }

    /// <inheritdoc />
    /// <summary>Words a failure whose handling failed as well: both causes, the run's first.</summary>
    /// <param name="doubled">The failure holding the run's failure and the policy's.</param>
    /// <returns>The run's message followed by the policy's, so a reader sees what failed and that reporting it failed too.</returns>
    private static string Describe(DoubleFailureException doubled) =>
        $"{doubled.Original.Message} (and handling it failed: {doubled.Handling.Message})";

    public override string ToString() => Text;
}
