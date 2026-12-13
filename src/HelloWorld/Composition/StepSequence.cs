namespace HelloWorld.Composition;

/// <summary>
/// An ordered list of <see cref="IProfileStep"/>s that is itself a step (a Composite): applying
/// it applies each member in order. Profiles hand over their steps and never write the fold, and
/// a sequence can be used anywhere a single step is expected, including inside another sequence.
/// </summary>
internal sealed class StepSequence : IProfileStep
{
    /// <summary>The steps, in the order they are applied.</summary>
    private readonly IProfileStep[] _steps;

    /// <summary>A sequence with no steps: applying it returns the builder unchanged.</summary>
    public static StepSequence Empty { get; } = new([]);

    /// <summary>Creates a sequence from the given steps.</summary>
    /// <param name="steps">The steps in application order; copied, so later changes to the source do not affect the sequence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> or any step is <see langword="null"/>.</exception>
    public StepSequence(IEnumerable<IProfileStep> steps)
    {
        _steps = Require.NoNulls(steps);
    }

    /// <summary>Adds a step after every existing one, so a sequence reads as it will run.</summary>
    /// <param name="step">The step to apply last.</param>
    /// <returns>A new sequence ending with <paramref name="step"/>; this sequence is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    public StepSequence Then(IProfileStep step) => new(_steps.Append(Require.NotNull(step)));

    /// <summary>Applies every step to the builder, first to last.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>The builder after every step; <paramref name="builder"/> itself when the sequence is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Apply(ApplicationBuilder builder) =>
        _steps.Aggregate(Require.NotNull(builder), (configured, step) => configured.Then(step));
}
