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

    /// <summary>The people (or patterns of people) with their own rule, in the order given; the last one that matches a person wins.</summary>
    private readonly List<(NamePattern Who, Func<string, string> Rule)> own;

    /// <summary>Creates the casing rules.</summary>
    /// <param name="fallback">The rule for everyone without one of their own.</param>
    /// <param name="own">The people with their own rule, by name or <see cref="NamePattern"/> such as <c>A*</c>; when several entries match a person the later one wins.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public NameCasing(Func<string, string> fallback, IEnumerable<KeyValuePair<string, Func<string, string>>> own)
    {
        this.fallback = Argument.NotNull(fallback, typeof(NameCasing));
        ArgumentNullException.ThrowIfNull(own);
        this.own = [];
        foreach (var (name, rule) in own)
        {
            this.own.Add((new NamePattern(name), Argument.NotNull(rule, typeof(NameCasing))));
        }
    }

    /// <summary>Whether any person has a rule of their own.</summary>
    public bool HasOwnRules => own.Count > 0;

    /// <summary>Writes a name in the case its person is given.</summary>
    /// <param name="name">The name as typed.</param>
    /// <returns>The name rewritten by the person's own rule, or by the default one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public string Apply(string name)
    {
        Argument.NotNull(name, typeof(NameCasing));
        for (var index = own.Count - 1; index >= 0; index--)
        {
            if (own[index].Who.IsMatch(name))
            {
                return own[index].Rule(name);
            }
        }

        return fallback(name);
    }

    /// <summary>Finds the people with their own rule who are not among the names.</summary>
    /// <param name="names">The names being greeted, as typed.</param>
    /// <returns>The names (as given to the casing) that match none of <paramref name="names"/>, in no particular order; empty when every one is greeted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Unmatched(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        var greeted = names.ToArray();
        return own.Select(entry => entry.Who).Where(who => !greeted.Any(who.IsMatch)).Select(who => who.ToString()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
