using HelloWorld.Domain;

namespace HelloWorld.Composition;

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
    protected OrderedChain(IEnumerable<TLink> links)
    {
        _links = Chain<TLink>.Of(links);
    }

    /// <summary>The links of this chain plus one more at the end, for building the next chain.</summary>
    /// <param name="next">The link to add last.</param>
    /// <returns>The existing links followed by <paramref name="next"/>; this chain is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="next"/> is <see langword="null"/>.</exception>
    protected IEnumerable<TLink> Extended(TLink next) => _links.Then(Require.NotNull(next)).Links;

    /// <summary>Folds the links, first to last, over a starting value.</summary>
    /// <typeparam name="TResult">The type being accumulated.</typeparam>
    /// <param name="seed">The starting value.</param>
    /// <param name="step">Combines the value so far with the next link.</param>
    /// <returns>The final value; <paramref name="seed"/> itself when the chain has no links.</returns>
    protected TResult Fold<TResult>(TResult seed, Func<TResult, TLink, TResult> step) => _links.Fold(seed, step);
}
