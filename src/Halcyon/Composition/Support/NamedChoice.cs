using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Support;

/// <summary>
/// Base for the small, fixed "choice" objects of the composition root (a failure-handling
/// strategy, an application profile, ...): each is a singleton-style value with a name used in
/// diagnostics. Builds on <see cref="Named"/>, so a name is validated the same way as every layer's
/// (not blank, one line, at most <see cref="Named.LongestName"/> characters) and a choice explains
/// itself to <see cref="Explanations"/>; on top of that, a family of choices (every choice that
/// derives from the same direct subclass) may use each name once, so two profiles can never be
/// confused for each other in a message. Owns the text form so each choice declares only its behaviour.
/// </summary>
internal abstract class NamedChoice : Named
{
    /// <summary>The names claimed so far by each family, in the order they were claimed, so a name is not given out twice.</summary>
    private static readonly Dictionary<Type, List<string>> Claimed = [];

    /// <summary>Guards <see cref="Claimed"/>, since choices may be created on any thread.</summary>
    private static readonly object ClaimedGate = new();

    /// <summary>Checks and stores the name, and claims it for the choice's family.</summary>
    /// <param name="name">The choice's name; must not be blank, may not span lines, and must be unique within its family.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/>, empty, white space, or spans several lines.</exception>
    /// <exception cref="InvalidOperationException">Another choice of the same family already has this name.</exception>
    protected NamedChoice(string name) : base(name)
    {
        var family = FamilyOf(GetType());
        lock (ClaimedGate)
        {
            if (!Claimed.TryGetValue(family, out var names))
            {
                Claimed[family] = names = [];
            }

            if (names.Contains(Explain(), StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Two {family.Name} choices are both called \"{Explain()}\". Already named: {string.Join(", ", names)}.");
            }

            names.Add(Explain());
        }
    }

    /// <summary>Finds the family a choice belongs to: the type that derives directly from <see cref="NamedChoice"/>.</summary>
    /// <param name="type">The concrete type of the choice.</param>
    /// <returns>The ancestor of <paramref name="type"/> (or the type itself) whose base type is <see cref="NamedChoice"/>.</returns>
    private static Type FamilyOf(Type type)
    {
        while (type.BaseType is { } parent && parent != typeof(NamedChoice))
        {
            type = parent;
        }

        return type;
    }

    /// <summary>The choice's name.</summary>
    /// <returns>The name given at construction, trimmed.</returns>
    public sealed override string ToString() => Explain();
}
