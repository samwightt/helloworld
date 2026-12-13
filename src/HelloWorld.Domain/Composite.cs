namespace HelloWorld.Domain;

/// <summary>
/// Base for the program's composites (the Composite pattern): an immutable, ordered group of
/// collaborators of one role that itself plays that role. Holds the group and the one way of
/// growing it, <see cref="Then"/>, so each concrete composite supplies only how to rebuild itself
/// around a new group and what a call to the role does to every member.
/// </summary>
/// <typeparam name="TSelf">The concrete composite, so <see cref="Then"/> returns it and not the base.</typeparam>
/// <typeparam name="TMember">The role the composite and its members play.</typeparam>
internal abstract class Composite<TSelf, TMember>
    where TSelf : Composite<TSelf, TMember>
    where TMember : class
{
    /// <summary>Creates a composite over a group of members.</summary>
    /// <param name="members">The members, in the order they are visited.</param>
    /// <exception cref="ArgumentNullException"><paramref name="members"/> is <see langword="null"/>.</exception>
    protected Composite(Fanout<TMember> members)
    {
        ArgumentNullException.ThrowIfNull(members);
        Members = members;
    }

    /// <summary>The members, in the order they are visited.</summary>
    private Fanout<TMember> Members { get; }

    /// <summary>Builds a composite of the concrete type around a different group.</summary>
    /// <param name="members">The group the new composite visits.</param>
    /// <returns>A new composite over <paramref name="members"/>.</returns>
    protected abstract TSelf Create(Fanout<TMember> members);

    /// <summary>Adds a member to the end of the composite, building it up one member at a time.</summary>
    /// <param name="member">The member to visit after the existing ones.</param>
    /// <returns>A new composite with <paramref name="member"/> appended; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="member"/> is <see langword="null"/>.</exception>
    public TSelf Then(TMember member) => Create(Members.Then(member));

    /// <summary>
    /// Makes a call on every member, in order, passing each call the value it needs. The way a
    /// composite does its role-specific work, written so subclasses never touch the group itself
    /// and cannot visit it differently from one another.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to each call.</typeparam>
    /// <param name="state">The value handed to <paramref name="call"/> with each member.</param>
    /// <param name="call">What to do to each member, given the member and <paramref name="state"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="call"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">A failing call's exception propagates and later members are not visited.</exception>
    protected void Broadcast<TState>(TState state, Action<TMember, TState> call) => Members.Each(state, call);

    /// <summary>Makes a call on every member, in order, for roles whose calls carry no value.</summary>
    /// <param name="call">What to do to each member.</param>
    /// <exception cref="ArgumentNullException"><paramref name="call"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">A failing call's exception propagates and later members are not visited.</exception>
    protected void Broadcast(Action<TMember> call) => Members.Each(call);
}
