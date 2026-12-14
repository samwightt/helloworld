using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Layering;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Patterns.Layering;

/// <summary>
/// An immutable, ordered chain of links that can be folded into a single result: each link
/// transforms what the previous links produced. Where <see cref="Fanout{T}"/> applies an action to
/// every member independently, a chain threads one value through its links in order, which is how
/// decorators wrap a factory and profile steps configure a builder. Owns the checked copy of its
/// links and the fold, so the classes that are chains do not each keep and iterate their own array.
/// </summary>
/// <typeparam name="TLink">The type of link.</typeparam>
internal sealed class Chain<TLink>
    where TLink : class
{
    /// <summary>The links, in the order they are applied.</summary>
    private readonly CheckedSequence<TLink> _links;

    /// <summary>Creates a chain over links that have already been checked.</summary>
    /// <param name="checkedLinks">The checked links.</param>
    /// <exception cref="InvalidOperationException">There are more than <see cref="MostLayers"/> links.</exception>
    private Chain(CheckedSequence<TLink> checkedLinks)
    {
        _links = checkedLinks;
        if (checkedLinks.Items.Count > MostLayers)
        {
            throw Breach.Of(
                $"A stack may have at most {MostLayers} layers, but this one has {checkedLinks.Items.Count}, " +
                $"from {Explanations.Of(Innermost!)} to {Explanations.Of(Outermost!)}.").ToException();
        }
    }

    /// <summary>The most layers a stack may have; deeper than this and no one can reason about the order any more.</summary>
    public const int MostLayers = 16;

    /// <summary>The layer applied first, closest to the subject; <see langword="null"/> for an empty chain.</summary>
    public TLink? Innermost => Links.Count > 0 ? Links[0] : null;

    /// <summary>The layer applied last, which callers meet first; <see langword="null"/> for an empty chain.</summary>
    public TLink? Outermost => Links.Count > 0 ? Links[^1] : null;

    /// <summary>Makes a chain from a sequence of links.</summary>
    /// <param name="links">The links, in order; may be empty.</param>
    /// <returns>A chain over a copy of <paramref name="links"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="links"/> or one of its elements is <see langword="null"/>.</exception>
    public static Chain<TLink> Of(IEnumerable<TLink> links) => new(CheckedSequence<TLink>.Of(links));

    /// <summary>The links, in the order they are applied.</summary>
    public IReadOnlyList<TLink> Links => _links.Items;

    /// <summary>Lists the links, innermost first, in the words a failure message uses to show which stack went wrong.</summary>
    /// <returns>
    /// Each link's own explanation (see <see cref="IExplained"/>) or else its readable type name, joined with " > ";
    /// a name that comes up again is numbered ("Checked > Checked (2nd)") so the repeats can be told apart; "no layers" for an empty chain.
    /// A stack deeper than <see cref="LongestListing"/> shows its first and last <see cref="Margin"/> layers with "… (N more) …" between, so the message stays readable.
    /// </returns>
    public string Describe()
    {
        if (Links.Count == 0)
        {
            return "no layers";
        }

        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        var names = Links.Select(link =>
        {
            var name = Explanations.Of(link);
            seen[name] = seen.GetValueOrDefault(name) + 1;
            return seen[name] == 1 ? name : $"{name} ({Ordinal(seen[name])})";
        }).ToList();
        if (names.Count <= LongestListing)
        {
            return string.Join(" > ", names);
        }

        var hidden = names.Count - 2 * Margin;
        return string.Join(" > ", names.Take(Margin).Append($"… ({hidden} more) …").Concat(names.Skip(names.Count - Margin)));
    }

    /// <summary>The most layers <see cref="Describe"/> lists one by one.</summary>
    public const int LongestListing = 10;

    /// <summary>How many layers <see cref="Describe"/> keeps at each end when it has to leave some out.</summary>
    public const int Margin = 4;

    /// <summary>Spells a small count as an ordinal for a message.</summary>
    /// <param name="number">The count, two or more.</param>
    /// <returns>"2nd", "3rd", "4th" and so on; the teens take "th".</returns>
    private static string Ordinal(int number) => $"{number}{OrdinalSuffix(number)}";

    /// <summary>Chooses the English suffix of an ordinal.</summary>
    /// <param name="number">The count.</param>
    /// <returns>"st", "nd" or "rd" for counts ending 1, 2 or 3 (except the teens), otherwise "th".</returns>
    private static string OrdinalSuffix(int number) => number % 100 is >= 11 and <= 13 ? "th" : (number % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };

    /// <summary>Copies the chain with one more link at the end.</summary>
    /// <param name="link">The link to add.</param>
    /// <returns>A new chain; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="link"/> is <see langword="null"/>.</exception>
    public Chain<TLink> Then(TLink link) => new(_links.Then(link));

    /// <summary>Threads a value through every link in order.</summary>
    /// <typeparam name="TResult">The type of value being threaded.</typeparam>
    /// <param name="seed">The value the first link receives.</param>
    /// <param name="step">Applies one link to the value so far and returns the new value.</param>
    /// <returns>The value after the last link, or <paramref name="seed"/> for an empty chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    public TResult Fold<TResult>(TResult seed, Func<TResult, TLink, TResult> step) => _links.Fold(seed, step);

    /// <summary>Finds every link that occurs more than once, compared by identity, so a chain can refuse to hold the same instance twice and say which ones.</summary>
    /// <returns>Each link that appears again later in the chain, once, in the order it first repeats; empty when every link is a different instance.</returns>
    public IReadOnlyList<TLink> Repeated()
    {
        var seen = new HashSet<TLink>(ReferenceEqualityComparer.Instance);
        var reported = new HashSet<TLink>(ReferenceEqualityComparer.Instance);
        return [.. Links.Where(link => !seen.Add(link) && reported.Add(link))];
    }

    /// <summary>
    /// Checks that one link sits outside another, for the orderings that are easy to get backwards and
    /// only show up as an occasional runtime fault (a lock belongs outside the guard it protects).
    /// </summary>
    /// <param name="outer">The link that must be wrapped later, so it ends up outside.</param>
    /// <param name="inner">The link that must be wrapped earlier.</param>
    /// <param name="reason">Why the order matters, so a violation explains itself.</param>
    /// <returns>This chain, once checked.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="outer"/>, <paramref name="inner"/> or <paramref name="reason"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Both arguments are the same link.</exception>
    /// <exception cref="InvalidOperationException">Either link is missing, or <paramref name="outer"/> is not after <paramref name="inner"/>.</exception>
    public Chain<TLink> RequireOutside(TLink outer, TLink inner, string reason)
    {
        if (outer is null)
        {
            throw new ArgumentNullException(nameof(outer), "An ordering rule needs the layer that must be outside.");
        }

        if (inner is null)
        {
            throw new ArgumentNullException(nameof(inner), "An ordering rule needs the layer that must be inside.");
        }

        if (reason is null)
        {
            throw new ArgumentNullException(nameof(reason), "An ordering rule needs the reason it exists, so a violation can explain it.");
        }

        if (ReferenceEquals(outer, inner))
        {
            throw new ArgumentException("A link cannot be outside itself.", nameof(inner));
        }

        var outerAt = PositionOf(outer);
        var innerAt = PositionOf(inner);
        if (innerAt < 0 || outerAt <= innerAt)
        {
            throw Breach.Of($"{TypeNames.Of(outer)} must be outside {TypeNames.Of(inner)}: {reason} {Positions(outer, outerAt, inner, innerAt)} Stack: {Describe()}.").ToException();
        }

        return this;
    }

    /// <summary>Says where two links stand, for the message of an ordering rule that was broken.</summary>
    /// <param name="outer">The link that should be outside.</param>
    /// <param name="outerAt">Where <paramref name="outer"/> stands, or -1.</param>
    /// <param name="inner">The link that should be inside.</param>
    /// <param name="innerAt">Where <paramref name="inner"/> stands, or -1.</param>
    /// <returns>A sentence giving each link's place counted from the innermost, or saying that it is not in the chain.</returns>
    private string Positions(TLink outer, int outerAt, TLink inner, int innerAt)
    {
        string Say(TLink link, int at) => at < 0 ? $"{TypeNames.Of(link)} is not in the chain" : $"{TypeNames.Of(link)} is {new Sequencing.Ordinal(at, Links.Count).Of("layer")}";
        return $"{Say(outer, outerAt)} and {Say(inner, innerAt)}.";
    }

    /// <summary>Finds where a link stands in the chain.</summary>
    /// <param name="link">The link to look for, matched by reference.</param>
    /// <returns>The zero-based position, or -1 if the chain does not hold it.</returns>
    private int PositionOf(TLink link)
    {
        for (var position = 0; position < Links.Count; position++)
        {
            if (ReferenceEquals(Links[position], link))
            {
                return position;
            }
        }

        return -1;
    }

    /// <summary>
    /// Wraps a subject in every link, unless it already is what the last link makes. The last link is
    /// the outermost layer, so a subject of that type has been through this chain already; wrapping it
    /// again would stack a second copy of every layer, which a stack applied at more than one seam
    /// (a host handing its collaborator to the next host) must not do.
    /// </summary>
    /// <typeparam name="TSubject">The type being wrapped.</typeparam>
    /// <typeparam name="TOutermost">The type the last link produces.</typeparam>
    /// <param name="seed">The subject to wrap first.</param>
    /// <param name="wrap">Wraps the subject so far in one link.</param>
    /// <returns><paramref name="seed"/> itself when it is already a <typeparamref name="TOutermost"/>; otherwise the subject after every link.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="seed"/> or <paramref name="wrap"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A link returned nothing, or the last link did not make a <typeparamref name="TOutermost"/> (which would let the stack be applied twice).</exception>
    public TSubject WrappedOnce<TSubject, TOutermost>(TSubject seed, Func<TSubject, TLink, TSubject?> wrap)
        where TSubject : class
        where TOutermost : TSubject
    {
        if (seed is null)
        {
            throw new ArgumentNullException(nameof(seed), "A chain cannot be applied once without the subject to wrap.");
        }

        if (seed is TOutermost)
        {
            return seed;
        }

        var wrapped = Wrapped(seed, wrap);
        if (wrapped is not TOutermost)
        {
            throw Breach.Of($"The outermost layer of the chain made a {Decorations.Describe(wrapped)}, not the {TypeNames.Of(typeof(TOutermost))} that marks a subject as already wrapped. Stack: {Describe()}.").ToException();
        }

        return wrapped;
    }

    /// <summary>
    /// Wraps a subject in every link, first to last, where each link is a layer that returns the
    /// wrapped subject: the fold every layered stack performs, with the one rule they all need, that
    /// a layer which returns nothing is a failure naming the layer, not a null handed to the next one.
    /// </summary>
    /// <typeparam name="TSubject">The type being wrapped.</typeparam>
    /// <param name="seed">The subject to wrap first.</param>
    /// <param name="wrap">Wraps the subject so far in one link.</param>
    /// <returns>The subject after every link; <paramref name="seed"/> itself when the chain is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="seed"/> or <paramref name="wrap"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A link returned nothing; the message names its position and type.</exception>
    public TSubject Wrapped<TSubject>(TSubject seed, Func<TSubject, TLink, TSubject?> wrap)
        where TSubject : class
    {
        if (wrap is null)
        {
            throw new ArgumentNullException(nameof(wrap), "A chain cannot wrap a subject without a function to wrap it with.");
        }

        return Wrapped(seed, wrap, static (subject, link, wrapper) => wrapper(subject, link));
    }

    /// <summary>
    /// Wraps a subject in every link like <c>Wrapped</c>,
    /// for layers that also need a value from the caller (the observer, the writer) without a closure per call.
    /// </summary>
    /// <typeparam name="TSubject">The type being wrapped.</typeparam>
    /// <typeparam name="TContext">The type of the value every layer receives.</typeparam>
    /// <param name="seed">The subject to wrap first.</param>
    /// <param name="context">The value handed to every layer.</param>
    /// <param name="wrap">Wraps the subject so far in one link, given the context.</param>
    /// <returns>The subject after every link; <paramref name="seed"/> itself when the chain is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="seed"/> or <paramref name="wrap"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A link occurs twice, or returned nothing; the message names the link.</exception>
    public TSubject Wrapped<TSubject, TContext>(TSubject seed, TContext context, Func<TSubject, TLink, TContext, TSubject?> wrap)
        where TSubject : class
    {
        if (seed is null)
        {
            throw Absence.Cannot("A chain", "wrap", "subject", nameof(seed));
        }

        if (wrap is null)
        {
            throw new ArgumentNullException(nameof(wrap), "A chain cannot wrap a subject without a function to wrap it with.");
        }

        var repeated = Repeated();
        if (repeated.Count > 0)
        {
            throw Breach.Of(string.Join(" ", repeated.Select(DescribeRepeat))).ToException();
        }

        var subject = seed;
        var position = 0;
        foreach (var link in Links)
        {
            position++;
            var wrapped = WrapOne(subject, link, context, wrap, position)
                ?? throw Breach.Of($"{Sequencing.Ordinal.Numbered(position, Links.Count).Starting("layer")} ({TypeNames.Of(link)}) returned nothing. Stack: {Describe()}.").ToException();
            if (!Decorations.Keeps(wrapped, subject))
            {
                throw Decorations.Lost($"{Sequencing.Ordinal.Numbered(position, Links.Count).Starting("layer")} ({TypeNames.Of(link)})", wrapped, subject, $"Stack: {Describe()}.");
            }

            subject = wrapped;
        }

        return subject;
    }

    /// <summary>Applies one layer, naming the layer and its place in the stack if it throws, so a failure while assembling says which layer broke.</summary>
    /// <typeparam name="TSubject">The type being wrapped.</typeparam>
    /// <typeparam name="TContext">The type of the context handed to every layer.</typeparam>
    /// <param name="subject">What is wrapped so far.</param>
    /// <param name="link">The layer to apply.</param>
    /// <param name="context">The context handed to the layer.</param>
    /// <param name="wrap">How a layer wraps a subject.</param>
    /// <param name="position">The one-based position of the layer in the stack.</param>
    /// <returns>What the layer made, which may be <see langword="null"/>.</returns>
    /// <exception cref="LayerFailure">The layer threw something that is not fatal; the original is its inner exception.</exception>
    private TSubject? WrapOne<TSubject, TContext>(TSubject subject, TLink link, TContext context, Func<TSubject, TLink, TContext, TSubject?> wrap, int position)
        where TSubject : class
    {
        try
        {
            return wrap(subject, link, context);
        }
        catch (Exception failure) when (failure is not LayerFailure && !FatalFailures.Includes(failure))
        {
            throw new LayerFailure(position, Links.Count, TypeNames.Of(link), Describe(), Decorations.Describe(subject), failure);
        }
    }

    /// <summary>Says where in the chain a repeated link stands.</summary>
    /// <param name="repeated">A link that occurs more than once.</param>
    /// <returns>A sentence naming the link's type and every position it holds.</returns>
    private string DescribeRepeat(TLink repeated)
    {
        var positions = Enumerable.Range(1, Links.Count).Where(position => ReferenceEquals(Links[position - 1], repeated));
        return $"Layer {TypeNames.Of(repeated)} is in the stack at positions {string.Join(" and ", positions)}.";
    }
}
