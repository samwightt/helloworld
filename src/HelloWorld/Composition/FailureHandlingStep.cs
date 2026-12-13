namespace HelloWorld.Composition;

/// <summary>The profile step that chooses how the application handles failures.</summary>
internal sealed class FailureHandlingStep : IProfileStep
{
    /// <summary>The failure handling the step chooses.</summary>
    private readonly FailureHandling _failureHandling;

    /// <summary>Creates a step that chooses the given failure handling.</summary>
    /// <param name="failureHandling">What happens when the application fails.</param>
    /// <exception cref="ArgumentNullException"><paramref name="failureHandling"/> is <see langword="null"/>.</exception>
    public FailureHandlingStep(FailureHandling failureHandling)
    {
        _failureHandling = Require.NotNull(failureHandling);
    }

    /// <inheritdoc />
    public ApplicationBuilder Apply(ApplicationBuilder builder) =>
        Require.NotNull(builder).HandlingFailures(_failureHandling);
}
