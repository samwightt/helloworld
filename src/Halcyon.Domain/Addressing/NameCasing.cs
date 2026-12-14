namespace Halcyon.Domain.Addressing;

/// <summary>
/// Decides in which letter case each person's name is written: one rule for everybody, plus
/// individual people with a rule of their own (Ada in capitals, Grace in title case). Matching a
/// person is case-insensitive. This is the domain rule behind <c>--case-for</c>; the command line
/// only reads the pairs and hands them over.
/// </summary>
internal sealed class NameCasing
{
    /// <summary>The rule for everyone without one of their own.</summary>
    private readonly Func<string, string> fallback;

    /// <summary>The people (or patterns of people) with their own rule.</summary>
    private readonly PersonalRules<Func<string, string>> own;

    /// <summary>Rules handed out in turn to the people without one of their own; empty for none.</summary>
    private readonly IReadOnlyList<Func<string, string>> cycle;

    /// <summary>Creates the casing rules.</summary>
    /// <param name="fallback">The rule for everyone without one of their own.</param>
    /// <param name="own">The people with their own rule, by name or <see cref="NamePattern"/> such as <c>A*</c>; when several entries match a person the later one wins.</param>
    /// <param name="cycle">Rules handed out in turn, by position, to the people without one of their own and used by <see cref="ApplyAll"/> in place of <paramref name="fallback"/>; <see langword="null"/> or empty for none.</param>
    /// <exception cref="ArgumentNullException">An argument other than <paramref name="cycle"/> is <see langword="null"/>, or <paramref name="cycle"/> holds <see langword="null"/>.</exception>
    public NameCasing(Func<string, string> fallback, IEnumerable<KeyValuePair<string, Func<string, string>>> own, IReadOnlyList<Func<string, string>>? cycle = null)
    {
        this.cycle = (cycle ?? []).Select(rule => Argument.NotNull(rule, typeof(NameCasing))).ToArray();
        this.fallback = Argument.NotNull(fallback, typeof(NameCasing));
        ArgumentNullException.ThrowIfNull(own);
        this.own = new PersonalRules<Func<string, string>>(own.Select(entry => KeyValuePair.Create(entry.Key, Argument.NotNull(entry.Value, typeof(NameCasing)))));
    }

    /// <summary>Whether the rules are handed out in turn.</summary>
    public bool Cycles => cycle.Count > 0;

    /// <summary>Whether any person has a rule of their own.</summary>
    public bool HasOwnRules => !own.IsEmpty;

    /// <summary>Writes a name in the case its person is given.</summary>
    /// <param name="name">The name as typed.</param>
    /// <returns>The name rewritten by the person's own rule, or by the default one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public string Apply(string name) =>
        own.TryFind(Argument.NotNull(name, typeof(NameCasing)), out var rule) ? rule(name) : fallback(name);

    /// <summary>Writes every name in the order given, handing the cycle (when there is one) out in turn to the people without a rule of their own.</summary>
    /// <param name="names">The names as typed, in the order greeted.</param>
    /// <returns>The names rewritten, one for each of <paramref name="names"/>; a person with a rule of their own does not use up a turn.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> ApplyAll(IReadOnlyList<string> names)
    {
        Argument.NotNull(names, typeof(NameCasing));
        var turn = 0;
        return names.Select(name =>
            own.TryFind(name, out var rule) ? rule(name)
            : cycle.Count > 0 ? cycle[turn++ % cycle.Count](name)
            : fallback(name)).ToArray();
    }

    /// <summary>Finds the people with their own rule who are not among the names.</summary>
    /// <param name="names">The names being greeted, as typed.</param>
    /// <returns>The names (as given to the casing) that match none of <paramref name="names"/>, in no particular order; empty when every one is greeted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Unmatched(IEnumerable<string> names) => own.Unmatched(names);
}
