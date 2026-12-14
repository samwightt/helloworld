using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Lines;

namespace Halcyon.Application.Failures;

/// <summary>
/// What a run reports when its failure policy fails while handling the run's own failure. Without
/// it the policy's exception would replace the original and the cause of the run failing would be
/// lost; this keeps both, the original first, under one type a caller can recognise and
/// <see cref="FailureMessage"/> can word.
/// </summary>
internal sealed class DoubleFailureException : AggregateException
{
    /// <summary>Joins a run's failure to the failure of the policy that was handling it.</summary>
    /// <param name="original">What the run failed with.</param>
    /// <param name="handling">What the failure policy failed with while handling <paramref name="original"/>.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DoubleFailureException(Exception original, Exception handling)
        : base(Word(Argument.NotNull(original, typeof(DoubleFailureException)), Argument.NotNull(handling)), original, handling)
    {
        Original = original;
        Handling = handling;
        Depth = original is DoubleFailureException earlier ? earlier.Depth + 1 : 1;
        Root = original is DoubleFailureException first ? first.Root : original;
    }

    /// <summary>How many failed attempts at handling failures this exception sums up: one, unless the original was itself a double failure.</summary>
    public int Depth { get; }

    /// <summary>The run's own first failure, however many handlers failed after it.</summary>
    public Exception Root { get; }

    /// <summary>What the run failed with.</summary>
    public Exception Original { get; }

    /// <summary>What the failure policy failed with while handling <see cref="Original"/>.</summary>
    public Exception Handling { get; }

    /// <summary>The longest a quoted failure message may be in the summary, in visible characters.</summary>
    public const int LongestQuote = 120;

    /// <summary>Words both failures on one line, so the summary says what failed and how handling it failed.</summary>
    /// <param name="original">What the run failed with.</param>
    /// <param name="handling">What the failure policy failed with.</param>
    /// <returns>
    /// "The failure policy failed while handling a failure: Type: message. Handling it threw Type: message." or,
    /// when the policy failed with the same type and message, "... Handling it failed the same way again."; when the original was
    /// itself a double failure, followed by "The run first failed with Type: message."
    /// </returns>
    private static string Word(Exception original, Exception handling)
    {
        var outcome = Quote(original) == Quote(handling) ? "failed the same way again" : $"threw {Quote(handling)}";
        var first = original is DoubleFailureException earlier ? $" The run first failed with {Quote(earlier.Root)}; {earlier.Depth + 1} handlers have failed since." : string.Empty;
        return $"The failure policy failed while handling a failure: {Quote(original)}. Handling it {outcome}.{first}";
    }

    /// <summary>Names a failure by type and, when it has one, its message on one line, cut short.</summary>
    /// <param name="failure">The failure to quote.</param>
    /// <returns>"Type: message", or just the type when the message is blank.</returns>
    private static string Quote(Exception failure)
    {
        var message = LineText.Squeeze(failure.Message ?? string.Empty, LongestQuote).TrimEnd('.');
        return message.Length == 0 ? TypeNames.Of(failure) : $"{TypeNames.Of(failure)}: {message}";
    }
}
