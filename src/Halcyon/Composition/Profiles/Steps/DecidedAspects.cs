using Halcyon.Domain.Patterns;

using Halcyon.Composition.Profiles;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>
/// The aspects of an application that profile steps have decided so far on one builder, and which
/// step decided each (an immutable value object). It owns the rule that an aspect is decided once, so
/// <see cref="ApplicationBuilder"/> asks it instead of keeping a set and a breach of its own, and
/// the same rule that <see cref="StepSequence"/> applies inside one sequence holds across the
/// separate <c>Then</c> calls of a builder.
/// </summary>
internal sealed class DecidedAspects
{
    /// <summary>The breach of a step that decides an aspect an earlier step already decided.</summary>
    private static readonly Breach AlreadyDecided = Breach.Of("A builder may have each aspect chosen by a profile step once.");

    /// <summary>The breach of a step that lists the same aspect more than once.</summary>
    private static readonly Breach StepRepeatsAnAspect = Breach.Of("A profile step may name each aspect it decides once.");

    /// <summary>The most aspects a builder may have decided.</summary>
    public const int MostAspects = 16;

    /// <summary>No aspect decided yet.</summary>
    public static DecidedAspects None { get; } = new(new Dictionary<string, string>(StringComparer.Ordinal));

    /// <summary>The decided aspect names, each with the readable name of the step type that decided it.</summary>
    private readonly IReadOnlyDictionary<string, string> _deciders;

    /// <summary>Creates the value over a dictionary it owns.</summary>
    /// <param name="deciders">Each decided aspect name and its deciding step's name; never changed afterwards.</param>
    private DecidedAspects(IReadOnlyDictionary<string, string> deciders)
    {
        _deciders = deciders;
    }

    /// <summary>The names of the aspects decided so far.</summary>
    public IReadOnlyCollection<string> Names => _deciders.Keys.ToList();

    /// <summary>Lists the decided aspects, for failures that need to say where a builder stood.</summary>
    /// <returns>The aspect names in alphabetical order, or "nothing" when none has been decided.</returns>
    public string Describe()
    {
        if (_deciders.Count == 0)
        {
            return "nothing";
        }

        return string.Join(", ", _deciders.Keys.Order(StringComparer.Ordinal));
    }

    /// <summary>Lists the decided aspects with the step that decided each.</summary>
    /// <returns>"IGreetingSource (by DeliveringStep), ..." in alphabetical order of aspect, or "nothing" when none has been decided.</returns>
    public string Provenance() => _deciders.Count == 0
        ? "nothing"
        : string.Join(", ", _deciders.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key} (by {pair.Value})"));

    /// <summary>Whether an aspect has been decided.</summary>
    /// <param name="aspect">The aspect's name.</param>
    /// <returns><see langword="true"/> when a step has decided <paramref name="aspect"/>.</returns>
    public bool Contains(string aspect) => _deciders.ContainsKey(aspect);

    /// <summary>Picks out the aspects that no step has decided.</summary>
    /// <param name="required">The aspects a profile needs.</param>
    /// <returns>The members of <paramref name="required"/> not yet decided, in the order given.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="required"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Lacking(IEnumerable<string> required)
    {
        if (required is null)
        {
            throw new ArgumentNullException(nameof(required), "There is no list of required aspects to check against the decided ones.");
        }

        return [.. required.Where(aspect => !Contains(aspect))];
    }

    /// <summary>Checks that a step may be applied: none of its aspects is already decided.</summary>
    /// <param name="step">The step about to be applied.</param>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">An aspect of <paramref name="step"/> was already decided (the message names it and the step that decided it), or the step names one of its own aspects twice.</exception>
    public void Admit(IProfileStep step)
    {
        if (step is null)
        {
            throw new ArgumentNullException(nameof(step), "A profile step is needed to record which aspect it decides.");
        }

        var own = new Offenders();
        own.AddEach(step.Aspects.GroupBy(aspect => aspect).Where(group => group.Count() > 1).Select(group => group.Key), static aspect => aspect);
        own.Report(() => StepRepeatsAnAspect, "Repeated", () => $"Step: {TypeNames.Of(step)}.");
        var repeated = new Offenders();
        repeated.AddEach(step.Aspects.Where(Contains), aspect => $"{aspect} (already chosen by {_deciders[aspect]})");
        repeated.Report(() => AlreadyDecided, "Already decided");
    }

    /// <summary>Records a step's aspects as decided.</summary>
    /// <param name="step">The step that has been applied.</param>
    /// <returns>A new value with the step's aspects decided by it; an aspect decided earlier keeps its first decider. This value is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The result would have more than <see cref="MostAspects"/> aspects.</exception>
    public DecidedAspects Including(IProfileStep step)
    {
        if (step is null)
        {
            throw new ArgumentNullException(nameof(step), "A profile step is needed to say which aspect the decided ones now include.");
        }

        return new(Grown(step));
    }

    /// <summary>Works out what the decided aspects would be once a step has decided its own.</summary>
    /// <param name="step">The step that has been applied.</param>
    /// <returns>A new dictionary of every decided aspect and its first decider.</returns>
    /// <exception cref="InvalidOperationException">The result would have more than <see cref="MostAspects"/> aspects.</exception>
    private Dictionary<string, string> Grown(IProfileStep step)
    {
        var grown = new Dictionary<string, string>(_deciders, StringComparer.Ordinal);
        foreach (var aspect in step.Aspects)
        {
            grown.TryAdd(aspect, TypeNames.Of(step));
        }

        if (grown.Count > MostAspects)
        {
            throw Breach.Of($"A builder may have at most {MostAspects} aspects decided, but {TypeNames.Of(step)} would make it {grown.Count}. Decided: {Provenance()}.").ToException();
        }

        return grown;
    }
}
