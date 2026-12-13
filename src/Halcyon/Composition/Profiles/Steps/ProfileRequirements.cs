using Halcyon.Composition.Decoration;
using Halcyon.Domain.Sources;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Formatting;

using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>
/// The aspects a profile must decide before it can describe a whole application (a Specification
/// over a sequence of steps). <see cref="StepSequence"/> already refuses to decide an aspect twice;
/// this is the other half, refusing a profile that leaves one undecided, so a forgotten step is
/// reported by name when the profile is built instead of surfacing as a silent default.
/// </summary>
internal sealed class ProfileRequirements
{
    /// <summary>The breach of a profile that leaves a required aspect undecided.</summary>
    private static readonly Breach AspectUndecided = Breach.Of("A profile must choose every required aspect.");

    /// <summary>Every aspect a complete application profile decides: what to deliver, how to lay it out, and what to do on failure.</summary>
    public static ProfileRequirements Standard { get; } = new(
    [
        ChoiceStep<IGreetingSource>.Aspect,
        ChoiceStep<IGreetingFormatter>.Aspect,
        ChoiceStep<FailureHandling>.Aspect,
    ]);

    /// <summary>The aspects that must be chosen, in the order they are reported.</summary>
    private readonly IReadOnlyList<string> _required;

    /// <summary>Creates requirements over the given aspects.</summary>
    /// <param name="required">The aspects a complete profile decides; copied.</param>
    /// <exception cref="ArgumentNullException"><paramref name="required"/> is <see langword="null"/>.</exception>
    private ProfileRequirements(IEnumerable<string> required)
    {
        ArgumentNullException.ThrowIfNull(required);
        _required = [.. required];
    }

    /// <summary>Creates requirements over the given aspects.</summary>
    /// <param name="required">The aspects a complete profile decides.</param>
    /// <returns>Requirements demanding every one of <paramref name="required"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="required"/> is <see langword="null"/>.</exception>
    public static ProfileRequirements Of(params string[] required) => new(required);

    /// <summary>Lists the required aspects a sequence of steps does not choose.</summary>
    /// <param name="steps">The steps to inspect.</param>
    /// <returns>The undecided aspects, in the order they are required; empty when the profile is complete.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> MissingFrom(StepSequence steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        return [.. _required.Where(aspect => !steps.Aspects.Contains(aspect))];
    }

    /// <summary>Checks that a sequence of steps decides every required aspect.</summary>
    /// <param name="steps">The steps to check.</param>
    /// <returns><paramref name="steps"/> itself, so the check can wrap the sequence where it is declared.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A required aspect is not chosen; the message names the missing aspects.</exception>
    public StepSequence Verify(StepSequence steps)
    {
        Demand(MissingFrom(steps), string.Empty);
        return steps;
    }

    /// <summary>
    /// Checks that a configured builder has every required aspect decided by a profile step, whichever
    /// way the profile reached it, so the guarantee holds for the builder a profile actually produced
    /// and not only for the sequence it declared.
    /// </summary>
    /// <param name="builder">The builder a profile configured.</param>
    /// <param name="profile">The name of the profile that configured it, so the failure says which profile is incomplete.</param>
    /// <returns><paramref name="builder"/> itself.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="profile"/> is null, empty or only whitespace.</exception>
    /// <exception cref="InvalidOperationException">A required aspect is not decided; the message names the missing aspects.</exception>
    public ApplicationBuilder Verify(ApplicationBuilder builder, string profile)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrWhiteSpace(profile);
        Demand(builder.Decided.Lacking(_required), $" Profile: {profile}.");
        return builder;
    }

    /// <summary>Fails with the named breach when any required aspect is missing.</summary>
    /// <param name="missing">The undecided aspects.</param>
    /// <param name="context">Text appended to the message to say where the gap is; empty for none.</param>
    /// <exception cref="InvalidOperationException"><paramref name="missing"/> is not empty; the message names the aspects.</exception>
    private static void Demand(IReadOnlyList<string> missing, string context)
    {
        if (missing.Count > 0)
        {
            throw new InvalidOperationException($"{AspectUndecided.Message} Missing: {string.Join(", ", missing)}.{context}");
        }
    }
}
