namespace Halcyon.Domain.Addressing;

/// <summary>
/// Decides which salutation each recipient is greeted with: one default for everybody, plus
/// individual people who are greeted with their own opening word (Ada in French, Grace in German).
/// Matching a person is case-insensitive. This is the domain rule behind <c>--language-for</c>; the
/// command line only reads the pairs and hands them over.
/// </summary>
internal sealed class SalutationPlan
{
    /// <summary>The salutation of everyone without one of their own.</summary>
    private readonly Salutation fallback;

    /// <summary>The people with their own salutation, keyed by name ignoring case.</summary>
    private readonly Dictionary<string, Salutation> own;

    /// <summary>The salutations handed out in turn to people without one of their own; empty to use the default for them.</summary>
    private readonly IReadOnlyList<Salutation> cycle;

    /// <summary>Creates a plan.</summary>
    /// <param name="fallback">The salutation of everyone without one of their own.</param>
    /// <param name="own">The people with their own salutation, by name; later entries for the same name (ignoring case) win.</param>
    /// <param name="cycle">Salutations handed out in turn, by position, to the people without one of their own (the first to the first such person and so on, starting over after the last); <see langword="null"/> or empty for none.</param>
    /// <exception cref="ArgumentNullException">An argument other than <paramref name="cycle"/> is <see langword="null"/>, or <paramref name="cycle"/> holds <see langword="null"/>.</exception>
    public SalutationPlan(Salutation fallback, IEnumerable<KeyValuePair<string, Salutation>> own, IReadOnlyList<Salutation>? cycle = null)
    {
        this.cycle = (cycle ?? []).Select(salutation => Argument.NotNull(salutation, typeof(SalutationPlan))).ToArray();
        this.fallback = Argument.NotNull(fallback, typeof(SalutationPlan));
        ArgumentNullException.ThrowIfNull(own);
        this.own = new Dictionary<string, Salutation>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, salutation) in own)
        {
            this.own[name.Trim()] = Argument.NotNull(salutation, typeof(SalutationPlan));
        }
    }

    /// <summary>Whether salutations are handed out in turn to people without one of their own.</summary>
    public bool Cycles => cycle.Count > 0;

    /// <summary>Whether any person has a salutation of their own.</summary>
    public bool HasOwnSalutations => own.Count > 0;

    /// <summary>Picks the salutation a recipient is greeted with.</summary>
    /// <param name="recipient">Who is greeted.</param>
    /// <returns>The recipient's own salutation, or the default one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public Salutation For(Recipient recipient) =>
        own.TryGetValue(Argument.NotNull(recipient, typeof(SalutationPlan)).ToString(), out var salutation) ? salutation : fallback;

    /// <summary>Greets each recipient with the salutation the plan picks for them.</summary>
    /// <param name="recipients">Who is greeted, in order.</param>
    /// <returns>One greeting per recipient, in the same order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipients"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<Greeting> Greet(IEnumerable<Recipient> recipients)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        var greetings = new List<Greeting>();
        var turn = 0;
        foreach (var recipient in recipients)
        {
            var salutation = own.TryGetValue(recipient.ToString(), out var theirs) ? theirs
                : cycle.Count > 0 ? cycle[turn++ % cycle.Count]
                : fallback;
            greetings.Add(Greeting.Of(salutation, recipient));
        }

        return greetings;
    }

    /// <summary>Finds the people with their own salutation who are not among the recipients.</summary>
    /// <param name="recipients">Who is greeted.</param>
    /// <returns>The names (as given to the plan) that match no recipient, in no particular order; empty when every one is greeted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipients"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Unmatched(IEnumerable<Recipient> recipients)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        var greeted = recipients.Select(recipient => recipient.ToString()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return own.Keys.Where(name => !greeted.Contains(name)).ToArray();
    }
}
