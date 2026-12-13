namespace HelloWorld.Domain;

/// <summary>
/// An ordered, immutable group of collaborators that an action is applied to one after another.
/// The shared core of every composite in the program: it owns the checked copy of the members and
/// the "do this to each, in order, stopping at the first failure" loop, so a composite only says
/// what to do to each member.
/// </summary>
/// <typeparam name="T">The type of member.</typeparam>
internal sealed class Fanout<T>
    where T : class
{
    /// <summary>The members, in the order they are visited.</summary>
    private readonly T[] _members;

    /// <summary>Creates a fanout over a checked copy of the members.</summary>
    /// <param name="members">The members; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="members"/> or one of its elements is <see langword="null"/>.</exception>
    private Fanout(T[] members)
    {
        _members = NonNullElements.Copy(members);
    }

    /// <summary>Groups members into a fanout.</summary>
    /// <param name="members">The members; may be empty.</param>
    /// <returns>A fanout over a copy of <paramref name="members"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="members"/> or one of its elements is <see langword="null"/>.</exception>
    public static Fanout<T> Of(params T[] members) => new(members);

    /// <summary>Copies the fanout with one more member at the end.</summary>
    /// <param name="member">The member to add.</param>
    /// <returns>A new fanout; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="member"/> is <see langword="null"/>.</exception>
    public Fanout<T> Then(T member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return new Fanout<T>([.. _members, member]);
    }

    /// <summary>Applies an action to every member, in order.</summary>
    /// <param name="action">What to do to each member.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">A failing action's exception propagates and later members are not visited.</exception>
    public void Each(Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Each(action, static (member, run) => run(member));
    }

    /// <summary>
    /// Runs an action on every member in order, handing each call a value to work with. Callers pass
    /// what the action needs (a greeting, a receipt, an exit code) instead of capturing it, so a
    /// composite broadcasts with one static, allocation-free delegate rather than a new closure
    /// for every call.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to each call.</typeparam>
    /// <param name="state">The value handed to <paramref name="action"/> with each member.</param>
    /// <param name="action">The work to run on each member, given the member and <paramref name="state"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="action"/> throws propagates; later members are not reached.</exception>
    public void Each<TState>(TState state, Action<T, TState> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        foreach (var member in _members)
        {
            action(member, state);
        }
    }
}
