using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Composition.Support;

/// <summary>
/// Layer supertype for the composition root's ordered, immutable chains (a stack of decorators,
/// a sequence of profile steps): it owns the defensive copy of the links, the "no null links" rule,
/// how a chain is extended with one more link, and how it is folded, so concrete chains declare only
/// what each link means.
/// </summary>
/// <typeparam name="TLink">The type of one link of the chain.</typeparam>
internal abstract class OrderedChain<TLink>
    where TLink : class
{
    /// <summary>The links, in the order they are applied.</summary>
    private readonly Chain<TLink> _links;

    /// <summary>Stores a private copy of the links.</summary>
    /// <param name="links">The links in application order; copied, so later changes to the source do not affect the chain.</param>
    /// <exception cref="ArgumentNullException"><paramref name="links"/> or any link is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A link instance occurs more than once.</exception>
    protected OrderedChain(IEnumerable<TLink> links)
    {
        _links = Distinct(Chain<TLink>.Of(links));
    }

    /// <summary>Takes over a chain that has already been checked, so growing a chain does not copy and re-check every link again.</summary>
    /// <param name="links">The already checked links, owned by this chain from now on.</param>
    /// <exception cref="ArgumentNullException"><paramref name="links"/> is <see langword="null"/>.</exception>
    protected OrderedChain(Chain<TLink> links)
    {
        _links = Distinct(Require.NotNull(links));
    }

    /// <summary>The breach of a chain that holds the same link twice, which would apply it twice.</summary>
    private static readonly Breach RepeatedLink = Breach.Of("An ordered chain may hold each link once.");

    /// <summary>Checks that no link instance occurs twice.</summary>
    /// <param name="links">The chain to check.</param>
    /// <returns><paramref name="links"/>, known to hold each link once.</returns>
    /// <exception cref="InvalidOperationException">A link occurs more than once; the message names the types.</exception>
    private static Chain<TLink> Distinct(Chain<TLink> links)
    {
        var offenders = new Offenders();
        offenders.AddEach(links.Repeated(), static repeated => TypeNames.Of(repeated));
        offenders.Report(() => RepeatedLink, "Repeated");

        return links;
    }

    /// <summary>The chain of this one's links plus one more at the end, for building the next chain.</summary>
    /// <param name="next">The link to add last.</param>
    /// <returns>The existing links followed by <paramref name="next"/>, already checked; this chain is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
    protected Chain<TLink> Extended(TLink next) => _links.Then(next);

    /// <summary>Folds the links, first to last, over a starting value.</summary>
    /// <typeparam name="TResult">The type being accumulated.</typeparam>
    /// <param name="seed">The starting value.</param>
    /// <param name="step">Combines the value so far with the next link.</param>
    /// <returns>The final value; <paramref name="seed"/> itself when the chain has no links.</returns>
    /// <summary>Wraps a subject in every link, first to last, naming the position and type of a link that returns nothing.</summary>
    /// <typeparam name="TSubject">The type being wrapped.</typeparam>
    /// <param name="seed">The subject to wrap first.</param>
    /// <param name="wrap">Wraps the subject so far in one link.</param>
    /// <returns>The subject after every link; <paramref name="seed"/> itself when there are no links.</returns>
    /// <exception cref="InvalidOperationException">A link returned nothing; the message names its position and type.</exception>
    protected TSubject Wrapped<TSubject>(TSubject seed, Func<TSubject, TLink, TSubject?> wrap)
        where TSubject : class =>
        _links.Wrapped(seed, wrap);

    protected TResult Fold<TResult>(TResult seed, Func<TResult, TLink, TResult> step) => _links.Fold(seed, step);
}
