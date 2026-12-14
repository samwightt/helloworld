namespace Halcyon.Domain.Addressing;

/// <summary>
/// The people being greeted, worked out from the names the user gave: the names are grouped into
/// lines, phrased (Ada, Grace and Linus), written in their letter case and made into recipients.
/// From there the roster says whether anyone given special treatment is not among them, and greets
/// everyone with the salutations a <see cref="SalutationPlan"/> picks. It is the domain's assembly
/// of a greeting; the command line only reads the choices and hands them over.
/// </summary>
internal sealed class GreetingRoster
{
    /// <summary>Creates a roster from recipients and the phrases they were made from.</summary>
    private GreetingRoster(IReadOnlyList<string> phrases, IReadOnlyList<string> cased, IReadOnlyList<Recipient> recipients, NameCasing casing, PersonalRules<string> titles, IReadOnlyList<string> titleCycle, Func<string, string> whole)
    {
        Phrases = phrases;
        this.cased = cased;
        Recipients = recipients;
        Casing = casing;
        this.titles = titles;
        titleFor = AssignTitles(phrases, titles, titleCycle);
        this.whole = whole;
    }

    /// <summary>The title each person gets (or <see langword="null"/>), by position.</summary>
    private readonly IReadOnlyList<string?> titleFor;

    /// <summary>The phrases written in their letter case before the whole-name rule and any title.</summary>
    private readonly IReadOnlyList<string> cased;

    /// <summary>The titles (Dr, Prof) that go before particular people's names.</summary>
    private readonly PersonalRules<string> titles;

    /// <summary>The letter-case rule applied to every name last.</summary>
    private readonly Func<string, string> whole;

    /// <summary>The lines of names before their letter case is applied, in the order greeted.</summary>
    public IReadOnlyList<string> Phrases { get; }

    /// <summary>Who is greeted, one recipient per phrase, with letter case applied.</summary>
    public IReadOnlyList<Recipient> Recipients { get; }

    /// <summary>The rules that decided how each name is written.</summary>
    public NameCasing Casing { get; }

    /// <summary>Works out who is greeted.</summary>
    /// <param name="names">The names, after any filtering and ordering.</param>
    /// <param name="grouping">How names are grouped into lines.</param>
    /// <param name="conjunction">The word before the last name of a line, such as <c>and</c>.</param>
    /// <param name="oxfordComma">Whether a comma goes before the conjunction of three or more names.</param>
    /// <param name="casing">How each name is written.</param>
    /// <param name="whole">The letter-case rule applied to every name last.</param>
    /// <param name="titles">Titles that go before particular people's names, by name or <see cref="NamePattern"/>; the later of several matching entries wins. <see langword="null"/> for none.</param>
    /// <param name="titleCycle">Titles handed out in turn, by position, to the people without a title of their own (the first to the first such person and so on, starting over after the last); <see langword="null"/> or empty for none.</param>
    /// <returns>The roster.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static GreetingRoster Of(IReadOnlyList<string> names, NameGrouping grouping, string conjunction, bool oxfordComma, NameCasing casing, Func<string, string> whole, IEnumerable<KeyValuePair<string, string>>? titles = null, IReadOnlyList<string>? titleCycle = null)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(grouping);
        ArgumentNullException.ThrowIfNull(conjunction);
        ArgumentNullException.ThrowIfNull(casing);
        ArgumentNullException.ThrowIfNull(whole);

        var phrases = NamePhrasing.Lines(names, grouping, conjunction, oxfordComma);
        var cased = casing.ApplyAll(phrases);
        var recipients = cased.Select(name => new Recipient(whole(name))).ToArray();
        return new GreetingRoster(phrases, cased, recipients, casing, new PersonalRules<string>(titles ?? []), titleCycle ?? [], whole);
    }

    /// <summary>Finds the first person with their own letter case who is not being greeted.</summary>
    /// <returns>The name, or <see langword="null"/> when every one is greeted.</returns>
    public string? AbsentFromCasing() => Casing.Unmatched(Phrases).FirstOrDefault();

    /// <summary>Finds the first person given their own salutation who is not being greeted.</summary>
    /// <param name="opener">The salutation everyone else gets.</param>
    /// <param name="own">The people with their own salutation.</param>
    /// <returns>The name, or <see langword="null"/> when every one is greeted.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public string? AbsentFromSalutations(Salutation opener, IEnumerable<KeyValuePair<string, Salutation>> own) =>
        new SalutationPlan(opener, own).Unmatched(Recipients).FirstOrDefault();

    /// <summary>Greets everyone.</summary>
    /// <param name="plan">Which salutation each person gets.</param>
    /// <param name="echo">How many times in a row each person's greeting is said unless they have a count of their own; 1 says it once.</param>
    /// <param name="echoFor">People (by name or <see cref="NamePattern"/>) with a count of their own; when several entries match a person the later one wins.</param>
    /// <param name="echoCycle">Counts handed out in turn, by position, to the people without one of their own (taking the place of <paramref name="echo"/> for them); <see langword="null"/> or empty for none.</param>
    /// <returns>One greeting per recipient, in order, each said as many times in a row as its person's count.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A count is less than 1.</exception>
    public IReadOnlyList<Greeting> Greet(SalutationPlan plan, int echo = 1, IEnumerable<KeyValuePair<string, int>>? echoFor = null, IReadOnlyList<int>? echoCycle = null)
    {
        Argument.NotNull(plan, typeof(GreetingRoster));
        var counts = new PersonalRules<int>(echoFor ?? []);
        var cycle = echoCycle ?? [];
        if (echo < 1 || (echoFor ?? []).Any(entry => entry.Value < 1) || cycle.Any(count => count < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(echo), echo, "A greeting is said at least once.");
        }

        var turn = 0;
        return plan.Greet(Recipients)
            .Select(Titled)
            .SelectMany(greeting => Enumerable.Repeat(
                greeting,
                counts.TryFind(greeting.Recipient.ToString(), out var theirs) ? theirs : cycle.Count > 0 ? cycle[turn++ % cycle.Count] : echo))
            .ToArray();
    }

    /// <summary>Puts a person's title, if they have one, before their name.</summary>
    private Greeting Titled(Greeting greeting, int index) =>
        titleFor[index] is { } title
            ? Greeting.Of(greeting.Salutation, new Recipient(whole(title + " " + cased[index])))
            : greeting;

    /// <summary>Works out each person's title: their own first, then the next one of the cycle, else none.</summary>
    private static string?[] AssignTitles(IReadOnlyList<string> phrases, PersonalRules<string> own, IReadOnlyList<string> cycle)
    {
        var turn = 0;
        return phrases.Select(phrase =>
            own.TryFind(phrase, out var title) ? title
            : cycle.Count > 0 ? cycle[turn++ % cycle.Count]
            : null).ToArray();
    }

    /// <summary>Finds the first title entry that picks out nobody being greeted.</summary>
    /// <returns>The name or pattern, or <see langword="null"/> when each matches someone.</returns>
    public string? AbsentFromTitles() => titles.Unmatched(Phrases).FirstOrDefault();

    /// <summary>Finds the first name or pattern that picks out nobody being greeted.</summary>
    /// <param name="patterns">The names or patterns given.</param>
    /// <returns>The first that matches no recipient, or <see langword="null"/> when each matches someone.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="patterns"/> is <see langword="null"/>.</exception>
    public string? Absent(IEnumerable<string> patterns)
    {
        ArgumentNullException.ThrowIfNull(patterns);
        return new PersonalRules<bool>(patterns.Select(pattern => KeyValuePair.Create(pattern, true))).Unmatched(Phrases).FirstOrDefault();
    }
}
