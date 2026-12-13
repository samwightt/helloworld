using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// An ordered list of <see cref="IProfileStep"/>s that is itself a step (a Composite): applying
/// it applies each member in order. Profiles hand over their steps and never write the fold, and
/// a sequence can be used anywhere a single step is expected, including inside another sequence.
/// </summary>
internal sealed class StepSequence : OrderedChain<IProfileStep>, IProfileStep
{
    /// <summary>A sequence with no steps: applying it returns the builder unchanged.</summary>
    public static StepSequence Empty { get; } = new([]);

    /// <summary>Creates a sequence from the given steps.</summary>
    /// <param name="steps">The steps in application order; copied, so later changes to the source do not affect the sequence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> or any step is <see langword="null"/>.</exception>
    public StepSequence(IEnumerable<IProfileStep> steps) : base(steps)
    {
    }

    /// <summary>Adds a step after every existing one, so a sequence reads as it will run.</summary>
    /// <param name="step">The step to apply last.</param>
    /// <returns>A new sequence ending with <paramref name="step"/>; this sequence is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    public StepSequence Then(IProfileStep step) => new(Extended(step));

    /// <summary>Creates a sequence over a chain that has already been checked.</summary>
    /// <param name="steps">The checked steps, owned by the sequence from now on.</param>
    private StepSequence(Chain<IProfileStep> steps) : base(steps)
    {
    }

    /// <summary>Applies every step to the builder, first to last.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>The builder after every step; <paramref name="builder"/> itself when the sequence is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Apply(ApplicationBuilder builder) =>
        Fold(Require.NotNull(builder), (configured, step) => configured.Then(step));
}
