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

    /// <summary>The people (or patterns of people) with their own salutation.</summary>
    private readonly PersonalRules<Salutation> own;

    /// <summary>The salutations handed out in turn to people without one of their own; empty to use the default for them.</summary>
    private readonly IReadOnlyList<Salutation> cycle;

    /// <summary>Creates a plan.</summary>
    /// <param name="fallback">The salutation of everyone without one of their own.</param>
    /// <param name="own">The people with their own salutation, by name or <see cref="NamePattern"/> such as <c>A*</c>; when several entries match a person the later one wins.</param>
    /// <param name="cycle">Salutations handed out in turn, by position, to the people without one of their own (the first to the first such person and so on, starting over after the last); <see langword="null"/> or empty for none.</param>
    /// <exception cref="ArgumentNullException">An argument other than <paramref name="cycle"/> is <see langword="null"/>, or <paramref name="cycle"/> holds <see langword="null"/>.</exception>
    public SalutationPlan(Salutation fallback, IEnumerable<KeyValuePair<string, Salutation>> own, IReadOnlyList<Salutation>? cycle = null)
    {
        this.cycle = (cycle ?? []).Select(salutation => Argument.NotNull(salutation, typeof(SalutationPlan))).ToArray();
        this.fallback = Argument.NotNull(fallback, typeof(SalutationPlan));
        ArgumentNullException.ThrowIfNull(own);
        this.own = new PersonalRules<Salutation>(own.Select(entry => KeyValuePair.Create(entry.Key, Argument.NotNull(entry.Value, typeof(SalutationPlan)))));
    }

    /// <summary>Whether salutations are handed out in turn to people without one of their own.</summary>
    public bool Cycles => cycle.Count > 0;

    /// <summary>Whether any person has a salutation of their own.</summary>
    public bool HasOwnSalutations => !own.IsEmpty;

    /// <summary>Picks the salutation a recipient is greeted with.</summary>
    /// <param name="recipient">Who is greeted.</param>
    /// <returns>The recipient's own salutation, or the default one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public Salutation For(Recipient recipient) =>
        Own(Argument.NotNull(recipient, typeof(SalutationPlan))) ?? fallback;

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
            var salutation = Own(recipient) ?? (cycle.Count > 0 ? cycle[turn++ % cycle.Count] : fallback);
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
        return own.Unmatched(recipients.Select(recipient => recipient.ToString()));
    }

    /// <summary>Finds the salutation of a recipient's own, the last one given that matches them.</summary>
    private Salutation? Own(Recipient recipient) =>
        own.TryFind(recipient.ToString(), out var salutation) ? salutation : null;
}
