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
        : base($"The failure policy failed while handling a failure: {Argument.NotNull(original).Message}", original, Argument.NotNull(handling))
    {
        Original = original;
        Handling = handling;
    }

    /// <summary>What the run failed with.</summary>
    public Exception Original { get; }

    /// <summary>What the failure policy failed with while handling <see cref="Original"/>.</summary>
    public Exception Handling { get; }
}
