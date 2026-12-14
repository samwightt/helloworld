using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Decoration;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// A named way a collaborator can break its contract (a value object): "the greeting source
/// returned no greeting", "the formatter returned no text". Replaces the bare message strings the
/// guards used to pass around, so each breach is declared once as a constant of the class that
/// guards against it, carries its own wording, and knows how to turn into the failure that
/// reports it. An interface promises results the type system cannot always enforce across
/// implementations; a breach is where a broken promise becomes a clear
/// <see cref="InvalidOperationException"/> at the point it happens.
/// </summary>
internal sealed record Breach
{
    /// <summary>Creates a breach with the given wording.</summary>
    /// <param name="message">What went wrong, naming what was promised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="message"/> is empty or only whitespace.</exception>
    private Breach(string message) => Message = NonBlankText.Normalize(message);

    /// <summary>Names a way a contract can be broken.</summary>
    /// <param name="message">What went wrong, naming what was promised.</param>
    /// <returns>The breach described by <paramref name="message"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="message"/> is empty or only whitespace.</exception>
    public static Breach Of(string message) => new(message);

    /// <summary>
    /// Names the breach of a component that must not be asked to work while it is already working, so
    /// every such guard words it the same way: "The line sink was asked to write while it was already
    /// writing a line."
    /// </summary>
    /// <param name="subject">What was re-entered, as it reads after "The" ("line sink").</param>
    /// <param name="asked">What it was asked to do, with its "to" ("to write").</param>
    /// <param name="activity">What it was already doing ("writing a line").</param>
    /// <returns>The breach, worded from the three parts with surrounding white space and a trailing full stop removed.</returns>
    /// <exception cref="ArgumentNullException">Any part is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Any part is empty or only whitespace, <paramref name="subject"/> starts with an article, or <paramref name="asked"/> does not start with "to" or "for".</exception>
    public static Breach WhileBusy(string subject, string asked, string activity)
    {
        var who = Subject(subject);
        var request = Request(asked);
        var busy = Presence.NotBlank(activity, "What a re-entered component was already doing").Trim().TrimEnd('.');
        return Of($"The {who} was asked {request} while it was already {busy}.");
    }

    /// <summary>Builds the breach for a maker that was asked for something and gave nothing back: "Maker produced no X for \"Y\"."</summary>
    /// <param name="maker">The component that gave nothing; it is named by its type.</param>
    /// <param name="product">What it should have given, without an article or "no", as in "greeting" or "factory".</param>
    /// <param name="forWhom">What it was asked about, quoted in the sentence; blank or null when there is none.</param>
    /// <returns>The breach, ready to throw.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="maker"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="product"/> is blank or starts with an article or "no".</exception>
    public static Breach Produced(object maker, string product, string? forWhom = null)
    {
        if (maker is null)
        {
            throw Absence.Without("A breach about a maker giving nothing cannot be raised", "the maker", nameof(maker));
        }

        var what = Presence.NotBlank(product, "What a maker was supposed to give").Trim().TrimEnd('.');
        foreach (var lead in ProductLeads)
        {
            if (what.StartsWith(lead, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"What a maker was supposed to give is written without \"{lead.Trim()}\", since the sentence says \"no\", but was \"{what}\".", nameof(product));
            }
        }

        var about = string.IsNullOrWhiteSpace(forWhom) ? string.Empty : $" for \"{Shortened(forWhom.Trim())}\"";
        return Of($"{TypeNames.Of(maker)} produced no {what}{about}.");
    }

    /// <summary>The longest subject a breach quotes in full; a longer one is cut so the sentence stays readable.</summary>
    private const int LongestQuoted = 40;

    /// <summary>Cuts a quoted subject down to <see cref="LongestQuoted"/> characters, marking the cut.</summary>
    /// <param name="subject">The text to quote.</param>
    /// <returns>The subject as it was, or its start followed by an ellipsis.</returns>
    private static string Shortened(string subject) =>
        subject.Length <= LongestQuoted ? subject : string.Concat(subject.AsSpan(0, LongestQuoted - 1), "…");

    /// <summary>The words a product must not start with, since the sentence already says "no".</summary>
    private static readonly string[] ProductLeads = ["no ", "a ", "an ", "the "];

    /// <summary>Checks the subject of a re-entry breach.</summary>
    /// <param name="subject">What was re-entered.</param>
    /// <returns><paramref name="subject"/> trimmed.</returns>
    /// <exception cref="ArgumentException"><paramref name="subject"/> is blank or starts with an article.</exception>
    private static string Subject(string subject)
    {
        var who = Presence.NotBlank(subject, "A re-entry breach's subject").Trim();
        if (who.StartsWith("the ", StringComparison.OrdinalIgnoreCase) || who.StartsWith("a ", StringComparison.OrdinalIgnoreCase) || who.StartsWith("an ", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"A re-entry breach's subject is written without an article, since the sentence adds \"The\", but was \"{who}\".", nameof(subject));
        }

        return who;
    }

    /// <summary>Checks what a re-entered component was asked to do.</summary>
    /// <param name="asked">The request, with its "to" or "for".</param>
    /// <returns><paramref name="asked"/> trimmed.</returns>
    /// <exception cref="ArgumentException"><paramref name="asked"/> is blank or does not start with "to" or "for".</exception>
    private static string Request(string asked)
    {
        var request = Presence.NotBlank(asked, "What a re-entered component was asked to do").Trim();
        if (!request.StartsWith("to ", StringComparison.Ordinal) && !request.StartsWith("for ", StringComparison.Ordinal))
        {
            throw new ArgumentException($"What a re-entered component was asked must begin with \"to\" or \"for\", as in \"to write\", but was \"{request}\".", nameof(asked));
        }

        return request;
    }

    /// <summary>
    /// The same breach, said about one particular object: a layer's breach is declared once for the
    /// whole class, but when a stack holds several objects of different types the failure must say
    /// which of them broke its promise.
    /// </summary>
    /// <param name="subject">The object that broke (or was about to break) the promise.</param>
    /// <returns>A breach whose message is this one's followed by the readable type of <paramref name="subject"/> in brackets; this breach is unchanged, and is returned as it is when it already names that type.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is <see langword="null"/>.</exception>
    public Breach About(object subject)
    {
        var tag = $"[{Decorations.Describe(subject)}]";
        return Message.EndsWith(tag, StringComparison.Ordinal) ? this : new Breach($"{Message} {tag}");
    }

    /// <summary>What went wrong, naming what was promised.</summary>
    public string Message { get; }

    /// <summary>
    /// The failure that reports this breach, for code that decides it must refuse and wants to
    /// <c>throw</c> it itself (so the compiler sees the path end) rather than call a check that
    /// throws on its behalf. The same exception <see cref="UnlessHolds"/> and <see cref="Unless{T}"/> throw.
    /// </summary>
    /// <returns>An <see cref="InvalidOperationException"/> whose message is this breach's.</returns>
    public InvalidOperationException ToException() => new(Message);

    /// <summary>
    /// Checks a promise that is broken by naming particular offenders (aspects not chosen, a link
    /// used twice): returns quietly when there are none, and otherwise fails with this breach followed
    /// by the offenders, as "<c>message Label: a, b.</c>" and then an optional note. One place
    /// states how a breach names what broke it, so every such failure reads the same way.
    /// </summary>
    /// <param name="offenders">What broke the promise; empty when it was kept.</param>
    /// <param name="label">What the offenders are, such as "Missing" or "Repeated".</param>
    /// <param name="note">Context appended after the offenders, such as the profile concerned; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="offenders"/> or <paramref name="label"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="offenders"/> is not empty; the message names them.</exception>
    public void UnlessNone(IReadOnlyCollection<string> offenders, string label, string note = "")
    {
        if (offenders is null)
        {
            throw Absence.Without("A breach cannot be raised", "the offenders to list", nameof(offenders));
        }
        if (label is null)
        {
            throw Absence.Without("A breach cannot list offenders", "saying what they are", nameof(label));
        }
        if (offenders.Count == 0)
        {
            return;
        }

        var suffix = note.Length == 0 ? string.Empty : $" {note}";
        throw new InvalidOperationException($"{Message} {label}: {Summarize(offenders)}.{suffix}");
    }

    /// <summary>The most offenders a message names one by one; a longer list is cut short so a failure stays readable.</summary>
    private const int NamedOffenders = 8;

    /// <summary>Lists offenders for a message, naming the first few and counting the rest.</summary>
    /// <param name="offenders">The offenders, in the order they were found; not empty.</param>
    /// <returns>Every name joined by commas, or the first few followed by "and N more" when there are many.</returns>
    private static string Summarize(IReadOnlyCollection<string> offenders)
    {
        if (offenders.Count <= NamedOffenders)
        {
            return string.Join(", ", offenders);
        }

        var shown = string.Join(", ", offenders.Take(NamedOffenders));
        return $"{shown} and {offenders.Count - NamedOffenders} more";
    }

    /// <summary>
    /// Checks a promise that is a condition rather than a value (a receipt is for the greeting
    /// delivered, a writer is not already delivering): returns quietly when it holds, and fails
    /// with this breach when it does not. The condition counterpart of <see cref="Unless{T}"/>, so
    /// guards state their promise as a breach and a condition instead of an inline throw.
    /// </summary>
    /// <param name="holds">Whether the promise was kept.</param>
    /// <exception cref="InvalidOperationException"><paramref name="holds"/> is <see langword="false"/>; the message is this breach's.</exception>
    public void UnlessHolds(bool holds)
    {
        if (!holds)
        {
            throw new InvalidOperationException(Message);
        }
    }

    /// <summary>Returns a value a collaborator promised to supply, or fails with this breach if it supplied none.</summary>
    /// <typeparam name="T">The type of value promised.</typeparam>
    /// <param name="value">What the collaborator returned.</param>
    /// <returns><paramref name="value"/>, known not to be <see langword="null"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="value"/> is <see langword="null"/>; the message is this breach's.</exception>
    public T Unless<T>(T? value)
        where T : class =>
        value ?? throw new InvalidOperationException(Message);

    /// <summary>
    /// Returns a result of any type a collaborator promised to supply, or fails with this breach if
    /// it supplied none. The unconstrained counterpart of <see cref="Unless{T}"/>, for generic
    /// code that cannot say its results are reference types: a value type is always present, and
    /// only a null reference or an empty nullable is a breach.
    /// </summary>
    /// <typeparam name="T">The type of result promised.</typeparam>
    /// <param name="result">What the collaborator returned.</param>
    /// <returns><paramref name="result"/>, known to be present.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="result"/> is <see langword="null"/>; the message is this breach's.</exception>
    public T Unmet<T>(T result) =>
        result is null ? throw new InvalidOperationException(Message) : result;

    /// <inheritdoc />
    public override string ToString() => Message;
}
