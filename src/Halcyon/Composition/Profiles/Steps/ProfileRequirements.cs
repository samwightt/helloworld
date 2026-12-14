using Halcyon.Composition.Decoration;
using Halcyon.Domain.Sources;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Rules;
using Halcyon.Output.Formatting;

using Halcyon.Composition.Profiles;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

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

    /// <summary>The breach of a requirement listed twice, which would be reported as missing twice.</summary>
    private static readonly Breach AspectRequiredTwice = Breach.Of("A profile may require each aspect once.");

    /// <summary>Every aspect a complete application profile decides: what to deliver, how to lay it out, and what to do on failure.</summary>
    public static ProfileRequirements Standard { get; } = new(
    [
        ChoiceStep<IGreetingSource>.Aspect,
        ChoiceStep<IGreetingFormatter>.Aspect,
        ChoiceStep<FailureHandling>.Aspect,
    ]);

    /// <summary>The aspects that must be chosen, in the order they are reported.</summary>
    private readonly IReadOnlyList<string> _required;

    /// <summary>Holds when a set of decided aspects includes every required one; each requirement is named for its aspect, so what a set lacks can be listed.</summary>
    private readonly Specification<IReadOnlyCollection<string>> _decided;

    /// <summary>Creates requirements over the given aspects.</summary>
    /// <param name="required">The aspects a complete profile decides; copied.</param>
    /// <exception cref="ArgumentNullException"><paramref name="required"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">An aspect is null, empty or blank.</exception>
    /// <exception cref="InvalidOperationException">An aspect is listed more than once; the message names it.</exception>
    private ProfileRequirements(IEnumerable<string> required)
    {
        if (required is null)
        {
            throw new ArgumentNullException(nameof(required), "A profile's requirements cannot be listed without the aspects it requires, and 'required' was null.");
        }
        _required = [.. required];
        foreach (var aspect in _required)
        {
            Presence.NotBlank(aspect, "A required aspect", nameof(required));
        }

        var repeated = new Offenders();
        repeated.AddEach(_required.GroupBy(aspect => aspect).Where(group => group.Count() > 1).Select(group => group.Key), static aspect => aspect);
        repeated.Report(() => AspectRequiredTwice, "Repeated");
        _decided = Specification<IReadOnlyCollection<string>>.AllOf(
            _required.Select(aspect => Specification<IReadOnlyCollection<string>>.Where(aspect, decided => decided.Contains(aspect))));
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
        if (steps is null)
        {
            throw new ArgumentNullException(nameof(steps), "There is no step sequence to find the undecided aspects of.");
        }

        return _decided.Unmet(steps.Aspects);
    }

    /// <summary>Checks that a sequence of steps decides every required aspect.</summary>
    /// <param name="steps">The steps to check.</param>
    /// <returns><paramref name="steps"/> itself, so the check can wrap the sequence where it is declared.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="steps"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A required aspect is not chosen; the message names the missing aspects.</exception>
    public StepSequence Verify(StepSequence steps)
    {
        Demand(MissingFrom(steps), () => $"{Decided(steps.Aspects)} Steps: {steps.Describe()}.");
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
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder), "A profile cannot be verified without the builder it configured.");
        }

        Presence.NotBlank(profile, "A profile's name");
        Demand(_decided.Unmet(builder.Decided.Names), () => $"Profile: {profile}. Decided: {builder.Decided.Provenance()}.");
        return builder;
    }

    /// <summary>Fails with the named breach when any required aspect is missing.</summary>
    /// <param name="missing">The undecided aspects.</param>
    /// <param name="context">Text appended to the message to say where the gap is; empty for none.</param>
    /// <exception cref="InvalidOperationException"><paramref name="missing"/> is not empty; the message names the aspects.</exception>
    /// <summary>Lists what has been decided, so a message about what is missing also shows what is there.</summary>
    /// <param name="aspects">The aspects chosen so far.</param>
    /// <returns>"Decided: a, b." in the order given, or "Decided: nothing." when there are none.</returns>
    private static string Decided(IReadOnlyCollection<string> aspects) =>
        aspects.Count == 0 ? "Decided: nothing." : $"Decided: {string.Join(", ", aspects)}.";

    private void Demand(IReadOnlyList<string> missing, Func<string> context)
    {
        if (missing.Count == 0)
        {
            return;
        }

        var undecided = new Offenders();
        undecided.AddEach(missing, static aspect => aspect);
        undecided.Report(() => AspectUndecided, "Missing", () => $"{context()} {Tally(missing)} {Remedy(missing)}");
    }

    /// <summary>Says which kind of step decides each missing aspect, so a profile can be completed without searching.</summary>
    private static readonly IReadOnlyDictionary<string, string> Deciders = new Dictionary<string, string>
    {
        [ChoiceStep<IGreetingSource>.Aspect] = nameof(DeliveringStep),
        [ChoiceStep<IGreetingFormatter>.Aspect] = nameof(LayoutStep),
        [ChoiceStep<FailureHandling>.Aspect] = nameof(FailureHandlingStep),
    };

    /// <summary>Says how much of what is required is still undecided.</summary>
    /// <param name="missing">The aspects no step decided.</param>
    /// <returns>For example "2 of 3 required aspects are undecided." (or "1 of 1 required aspect is undecided.").</returns>
    private string Tally(IReadOnlyList<string> missing)
    {
        var noun = _required.Count == 1 ? "aspect" : "aspects";
        var verb = missing.Count == 1 ? "is" : "are";
        return $"{missing.Count} of {_required.Count} required {noun} {verb} undecided.";
    }

    /// <summary>Words how each missing aspect can be decided.</summary>
    /// <param name="missing">The aspects no step decided.</param>
    /// <returns>For each aspect, "X is decided by a LayoutStep." or "No known step decides X.", joined by spaces.</returns>
    private static string Remedy(IReadOnlyList<string> missing) =>
        string.Join(' ', missing.Select(aspect =>
            Deciders.TryGetValue(aspect, out var step) ? $"{aspect} is decided by a {step}." : $"No known step decides {aspect}."));
}
