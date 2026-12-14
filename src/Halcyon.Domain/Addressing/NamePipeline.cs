using Halcyon.Domain.Patterns.Layering;

namespace Halcyon.Domain.Addressing;

/// <summary>
/// Runs a list of names through a chain of <see cref="INameStep"/>s, each receiving what the one before
/// produced, and reports who is left, or which step left no one.
/// </summary>
internal sealed class NamePipeline
{
    /// <summary>What a run produced.</summary>
    /// <param name="Names">The names after the last step that ran; the names given when a step failed.</param>
    /// <param name="EmptiedBy">The label of the step that left no one, or <see langword="null"/> when someone is left.</param>
    internal readonly record struct Outcome(IReadOnlyList<string> Names, string? EmptiedBy);

    /// <summary>The steps, in the order they run.</summary>
    private readonly Chain<INameStep> steps;

    /// <summary>Creates a pipeline.</summary>
    /// <param name="steps">The steps, in the order they run; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> or one of its elements is <see langword="null"/>.</exception>
    public NamePipeline(IEnumerable<INameStep> steps) => this.steps = Chain<INameStep>.Of(steps);

    /// <summary>The steps, in the order they run.</summary>
    public IReadOnlyList<INameStep> Steps => steps.Links;

    /// <summary>Runs the names through every step.</summary>
    /// <param name="names">The names to start from.</param>
    /// <returns>The names that are left, or the label of the first step that left no one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public Outcome Run(IReadOnlyList<string> names) =>
        steps.Fold(new Outcome(Argument.NotNull(names, typeof(NamePipeline)), null), (so, step) =>
        {
            if (so.EmptiedBy is not null)
            {
                return so;
            }

            var next = step.Apply(so.Names);
            return step.MustLeaveSomeone && next.Count == 0 ? so with { EmptiedBy = step.Label } : so with { Names = next };
        });
}
