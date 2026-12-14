namespace Halcyon.Domain.Addressing;

/// <summary>
/// An ordered table of things that apply to particular people, found by name or <see cref="NamePattern"/>:
/// the language Ada is greeted in, the case Grace's name is written in, how often Linus is greeted.
/// When several entries match a person the one given last wins, and an entry that picks out nobody
/// being greeted can be reported. Every per-person rule of the domain (<see cref="SalutationPlan"/>,
/// <see cref="NameCasing"/> and the greeting counts of <see cref="GreetingRoster"/>) is one of these, so
/// they match, prioritise and report absent people the same way.
/// </summary>
/// <typeparam name="TValue">What an entry gives a person.</typeparam>
internal sealed class PersonalRules<TValue>
{
    /// <summary>The entries in the order given.</summary>
    private readonly List<(NamePattern Who, TValue Value)> entries = [];

    /// <summary>Creates the table.</summary>
    /// <param name="entries">The names or patterns and what each gives; later entries beat earlier ones for the same person.</param>
    /// <exception cref="ArgumentNullException"><paramref name="entries"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A name is blank.</exception>
    public PersonalRules(IEnumerable<KeyValuePair<string, TValue>> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        foreach (var (name, value) in entries)
        {
            this.entries.Add((new NamePattern(name), value));
        }
    }

    /// <summary>Whether there are no entries.</summary>
    public bool IsEmpty => entries.Count == 0;

    /// <summary>Finds what a person is given.</summary>
    /// <param name="name">The person's name.</param>
    /// <param name="value">What the last matching entry gives, when there is one.</param>
    /// <returns><see langword="true"/> when some entry matches <paramref name="name"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public bool TryFind(string name, out TValue value)
    {
        Argument.NotNull(name, typeof(PersonalRules<TValue>));
        for (var index = entries.Count - 1; index >= 0; index--)
        {
            if (entries[index].Who.IsMatch(name))
            {
                value = entries[index].Value;
                return true;
            }
        }

        value = default!;
        return false;
    }

    /// <summary>Finds the entries that pick out nobody being greeted.</summary>
    /// <param name="names">The names being greeted.</param>
    /// <returns>Each such entry's name or pattern as given, once, in the order given; empty when every entry matches someone.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Unmatched(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        var greeted = names.ToArray();
        return entries
            .Select(entry => entry.Who)
            .Where(who => !greeted.Any(who.IsMatch))
            .Select(who => who.ToString())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
