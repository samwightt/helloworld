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

    /// <summary>The people with their own rule, keyed by name ignoring case.</summary>
    private readonly Dictionary<string, Func<string, string>> own;

    /// <summary>Creates the casing rules.</summary>
    /// <param name="fallback">The rule for everyone without one of their own.</param>
    /// <param name="own">The people with their own rule, by name; later entries for the same name (ignoring case) win.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public NameCasing(Func<string, string> fallback, IEnumerable<KeyValuePair<string, Func<string, string>>> own)
    {
        this.fallback = Argument.NotNull(fallback, typeof(NameCasing));
        ArgumentNullException.ThrowIfNull(own);
        this.own = new Dictionary<string, Func<string, string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, rule) in own)
        {
            this.own[name.Trim()] = Argument.NotNull(rule, typeof(NameCasing));
        }
    }

    /// <summary>Whether any person has a rule of their own.</summary>
    public bool HasOwnRules => own.Count > 0;

    /// <summary>Writes a name in the case its person is given.</summary>
    /// <param name="name">The name as typed.</param>
    /// <returns>The name rewritten by the person's own rule, or by the default one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public string Apply(string name) =>
        (own.TryGetValue(Argument.NotNull(name, typeof(NameCasing)).Trim(), out var rule) ? rule : fallback)(name);

    /// <summary>Finds the people with their own rule who are not among the names.</summary>
    /// <param name="names">The names being greeted, as typed.</param>
    /// <returns>The names (as given to the casing) that match none of <paramref name="names"/>, in no particular order; empty when every one is greeted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Unmatched(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        var greeted = names.Select(name => name.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return own.Keys.Where(name => !greeted.Contains(name)).ToArray();
    }
}
