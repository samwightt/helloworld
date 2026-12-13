using Halcyon.Composition.Decoration;

using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>The profile step that chooses how the application handles failures.</summary>
internal sealed class FailureHandlingStep : ChoiceStep<FailureHandling>
{
    /// <summary>Creates a step that chooses the given failure handling.</summary>
    /// <param name="failureHandling">What happens when the application fails.</param>
    /// <exception cref="ArgumentNullException"><paramref name="failureHandling"/> is <see langword="null"/>.</exception>
    public FailureHandlingStep(FailureHandling failureHandling) : base(failureHandling)
    {
    }

    /// <inheritdoc />
    protected override ApplicationBuilder Choose(ApplicationBuilder builder, FailureHandling choice) =>
        builder.HandlingFailures(choice);
}
