namespace HelloWorld.Domain;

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
    private readonly TLink[] _links;

    /// <summary>Creates a chain over links that have already been checked and are owned by no one else.</summary>
    /// <param name="checkedLinks">The checked links, owned by the chain from now on.</param>
    private Chain(TLink[] checkedLinks) => _links = checkedLinks;

    /// <summary>Makes a chain from a sequence of links.</summary>
    /// <param name="links">The links, in order; may be empty.</param>
    /// <returns>A chain over a copy of <paramref name="links"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="links"/> or one of its elements is <see langword="null"/>.</exception>
    public static Chain<TLink> Of(IEnumerable<TLink> links) => new(NonNullElements.CopyOf(links));

    /// <summary>The links, in the order they are applied.</summary>
    public IReadOnlyList<TLink> Links => _links;

    /// <summary>Copies the chain with one more link at the end.</summary>
    /// <param name="link">The link to add.</param>
    /// <returns>A new chain; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="link"/> is <see langword="null"/>.</exception>
    public Chain<TLink> Then(TLink link) => new(NonNullElements.Append(_links, link));

    /// <summary>Threads a value through every link in order.</summary>
    /// <typeparam name="TResult">The type of value being threaded.</typeparam>
    /// <param name="seed">The value the first link receives.</param>
    /// <param name="step">Applies one link to the value so far and returns the new value.</param>
    /// <returns>The value after the last link, or <paramref name="seed"/> for an empty chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    public TResult Fold<TResult>(TResult seed, Func<TResult, TLink, TResult> step)
    {
        ArgumentNullException.ThrowIfNull(step);
        var value = seed;
        foreach (var link in _links)
        {
            value = step(value, link);
        }

        return value;
    }
}
