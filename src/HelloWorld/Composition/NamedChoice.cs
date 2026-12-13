namespace HelloWorld.Composition;

/// <summary>
/// Base for the small, fixed "choice" objects of the composition root (a failure-handling
/// strategy, an application profile, ...): each is a singleton-style value with a name used in
/// diagnostics. Owns the validated name and the text form so each choice declares only its behaviour.
/// </summary>
internal abstract class NamedChoice
{
    /// <summary>The choice's name.</summary>
    private readonly string _name;

    /// <summary>Stores the name.</summary>
    /// <param name="name">The choice's name; must not be blank.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/>, empty or white space.</exception>
    protected NamedChoice(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _name = name;
    }

    /// <summary>Returns the choice's name.</summary>
    public sealed override string ToString() => _name;
}
