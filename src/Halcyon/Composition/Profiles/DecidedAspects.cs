using Halcyon.Domain.Patterns;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// The aspects of an application that profile steps have decided so far on one builder (an
/// immutable value object). It owns the rule that an aspect is decided once, so
/// <see cref="ApplicationBuilder"/> asks it instead of keeping a set and a breach of its own, and
/// the same rule that <see cref="StepSequence"/> applies inside one sequence holds across the
/// separate <c>Then</c> calls of a builder.
/// </summary>
internal sealed class DecidedAspects
{
    /// <summary>The breach of a step that decides an aspect an earlier step already decided.</summary>
    private static readonly Breach AlreadyDecided = Breach.Of("A builder may have each aspect chosen by a profile step once.");

    /// <summary>No aspect decided yet.</summary>
    public static DecidedAspects None { get; } = new(new HashSet<string>(StringComparer.Ordinal));

    /// <summary>The decided aspect names.</summary>
    private readonly IReadOnlySet<string> _names;

    /// <summary>Creates the value over a set it owns.</summary>
    /// <param name="names">The decided aspect names; never changed afterwards.</param>
    private DecidedAspects(IReadOnlySet<string> names)
    {
        _names = names;
    }

    /// <summary>Whether an aspect has been decided.</summary>
    /// <param name="aspect">The aspect's name.</param>
    /// <returns><see langword="true"/> when a step has decided <paramref name="aspect"/>.</returns>
    public bool Contains(string aspect) => _names.Contains(aspect);

    /// <summary>Checks that a step would decide only aspects not decided yet.</summary>
    /// <param name="step">The step about to be applied.</param>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="step"/> decides an aspect that is already decided.</exception>
    public void Admit(IProfileStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        AlreadyDecided.UnlessHolds(!step.Aspects.Any(Contains));
    }

    /// <summary>Adds the aspects a step decides.</summary>
    /// <param name="step">The step that was applied.</param>
    /// <returns>A new value that also holds <paramref name="step"/>'s aspects; this one is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    public DecidedAspects Including(IProfileStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        return new(new HashSet<string>(_names.Concat(step.Aspects), StringComparer.Ordinal));
    }
}
