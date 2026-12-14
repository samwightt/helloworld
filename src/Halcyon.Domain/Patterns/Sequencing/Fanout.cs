using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
namespace Halcyon.Domain.Patterns.Sequencing;

/// <summary>
/// An ordered, immutable group of collaborators that an action is applied to one after another.
/// The shared core of every composite in the program: it owns the checked copy of the members and
/// the "do this to each, in order, even if one fails" loop, so a composite only says
/// what to do to each member.
/// </summary>
/// <typeparam name="T">The type of member.</typeparam>
internal sealed class Fanout<T>
    where T : class
{
    /// <summary>The members, in the order they are visited.</summary>
    private readonly CheckedSequence<T> _members;

    /// <summary>Creates a fanout over members that have already been checked.</summary>
    /// <param name="checkedMembers">The checked members.</param>
    private Fanout(CheckedSequence<T> checkedMembers)
    {
        _members = checkedMembers;
    }

    /// <summary>Groups members into a fanout.</summary>
    /// <param name="members">The members; may be empty.</param>
    /// <returns>A fanout over a copy of <paramref name="members"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="members"/> or one of its elements is <see langword="null"/>.</exception>
    public static Fanout<T> Of(params T[] members) => Distinct(new(CheckedSequence<T>.Of(members)));

    /// <summary>Copies the fanout with one more member at the end.</summary>
    /// <param name="member">The member to add.</param>
    /// <returns>A new fanout; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="member"/> is <see langword="null"/>.</exception>
    public Fanout<T> Then(T member)
    {
        return Distinct(new Fanout<T>(_members.Then(member)));
    }

    /// <summary>Applies an action to every member, in order.</summary>
    /// <param name="action">What to do to each member.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Every member is visited; failures are rethrown afterwards.</exception>
    public void Each(Action<T> action)
    {
        if (action is null)
        {
            throw Absence.Asked($"A fanout of {TypeNames.Of(typeof(T))}", "to run", "action", nameof(action), "on each member");
        }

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
    /// <exception cref="Exception">Every member is visited; a lone failure is rethrown as is, several as an <see cref="AggregateException"/>.</exception>
    public void Each<TState>(TState state, Action<T, TState> action)
    {
        _members.Each(state, action);
    }

    /// <summary>Checks that no member appears twice, since each is told once for every place it holds.</summary>
    /// <param name="fanout">The fanout to check.</param>
    /// <returns><paramref name="fanout"/>, now known to hold each member once.</returns>
    /// <exception cref="ArgumentException">The same member (the same instance) is held at two positions; the message names both.</exception>
    private static Fanout<T> Distinct(Fanout<T> fanout)
    {
        var members = fanout._members.Items;
        for (var later = 1; later < members.Count; later++)
        {
            var earlier = FirstPositionOf(members, members[later]);
            if (earlier < later)
            {
                throw new ArgumentException(
                    $"A {TypeNames.Of(typeof(T))} may be a member only once, or it would be told twice. {TypeNames.Of(members[later])} is at positions {earlier + 1} and {later + 1}.",
                    "members");
            }
        }

        return fanout;
    }

    /// <summary>Finds where an instance first appears in a list.</summary>
    /// <param name="members">The members, in order.</param>
    /// <param name="member">The instance to look for (by reference, not by equality).</param>
    /// <returns>The zero-based position of the first occurrence, or the list's length when it does not appear.</returns>
    private static int FirstPositionOf(IReadOnlyList<T> members, T member)
    {
        for (var position = 0; position < members.Count; position++)
        {
            if (ReferenceEquals(members[position], member))
            {
                return position;
            }
        }

        return members.Count;
    }
}
