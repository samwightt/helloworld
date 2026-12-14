using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;

using Halcyon.Composition.Profiles;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Composition.Profiles.Steps;

/// <summary>
/// An ordered list of <see cref="IProfileStep"/>s that is itself a step (a Composite): applying
/// it applies each member in order. Profiles hand over their steps and never write the fold, and
/// a sequence can be used anywhere a single step is expected, including inside another sequence.
/// </summary>
internal sealed class StepSequence : OrderedChain<IProfileStep>, IProfileStep
{
    /// <summary>The breach of a profile that decides one aspect of the application twice.</summary>
    private static readonly Breach AspectChosenTwice = Breach.Of("A profile may choose each aspect once.");

    /// <summary>A sequence with no steps: applying it returns the builder unchanged.</summary>
    /// <summary>The most steps a profile may have.</summary>
    public const int MostSteps = 12;

    public static StepSequence Empty { get; } = new([]);

    /// <summary>Creates a sequence from the given steps.</summary>
    /// <param name="steps">The steps in application order; copied, so later changes to the source do not affect the sequence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> or any step is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Two steps choose the same aspect.</exception>
    public StepSequence(IEnumerable<IProfileStep> steps) : base(steps)
    {
        Aspects = Collected();
    }

    /// <summary>Every aspect the member steps choose, in application order.</summary>
    public IReadOnlyCollection<string> Aspects { get; }

    /// <summary>Gathers the aspects of every step and refuses a repeat, since the later choice would silently overwrite the earlier.</summary>
    /// <returns>The distinct aspects, in application order.</returns>
    /// <exception cref="InvalidOperationException">Two steps choose the same aspect.</exception>
    private List<string> Collected()
    {
        var chosenBy = new Dictionary<string, string>(StringComparer.Ordinal);
        var ordered = new List<string>();
        var repeated = new Offenders();
        Fold(ordered, (all, step) =>
        {
            var chooser = TypeNames.Of(step);
            foreach (var aspect in step.Aspects)
            {
                var first = chosenBy.GetValueOrDefault(aspect);
                chosenBy.TryAdd(aspect, chooser);
                repeated.Add(first is not null, $"{aspect} (chosen by {first} and {chooser})");
                all.Add(aspect);
            }

            return all;
        });
        repeated.Report(() => AspectChosenTwice, "Repeated", () => $"Steps: {Describe()}.");
        if (Fold(0, static (count, _) => count + 1) > MostSteps)
        {
            throw Breach.Of($"A profile may have at most {MostSteps} steps. Steps: {Describe()}.").ToException();
        }

        return ordered;
    }

    /// <summary>Lists the steps in the order they apply, each with the aspects it chooses, for messages.</summary>
    /// <returns>"DeliveringStep (IGreetingSource) > FailureHandlingStep (FailureHandling)", or "no steps" for an empty sequence.</returns>
    public string Describe()
    {
        var steps = Fold(new List<string>(), (named, step) =>
        {
            var aspects = step.Aspects.Count == 0 ? string.Empty : $" ({string.Join(", ", step.Aspects)})";
            named.Add($"{TypeNames.Of(step)}{aspects}");
            return named;
        });
        return steps.Count == 0 ? "no steps" : string.Join(" > ", steps);
    }

    /// <summary>Adds a step after every existing one, so a sequence reads as it will run.</summary>
    /// <param name="step">The step to apply last.</param>
    /// <returns>A new sequence ending with <paramref name="step"/>; this sequence is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="step"/> chooses an aspect an earlier step already chose.</exception>
    public StepSequence Then(IProfileStep step) => new(Extended(step));

    /// <summary>Creates a sequence over a chain that has already been checked.</summary>
    /// <param name="steps">The checked steps, owned by the sequence from now on.</param>
    /// <exception cref="InvalidOperationException">Two steps choose the same aspect.</exception>
    private StepSequence(Chain<IProfileStep> steps) : base(steps)
    {
        Aspects = Collected();
    }

    /// <summary>Applies every step to the builder, first to last.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>The builder after every step; <paramref name="builder"/> itself when the sequence is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Apply(ApplicationBuilder builder) =>
        Fold(Require.NotNull(builder), (configured, step) => configured.Then(step));
}
