using Halcyon.Composition.Observation;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// An observer that fans each notification out to several observers (the Composite pattern),
/// so a host can have any number of listeners while still holding a single
/// <see cref="IApplicationObserver"/>. Membership, copying and ordered iteration come from
/// <see cref="Fanout{T}"/>, shared with the other composites, so this class only says what each
/// member is told.
/// </summary>
internal sealed class CompositeApplicationObserver : Composite<CompositeApplicationObserver, IApplicationObserver>, IApplicationObserver
{
    /// <summary>Creates a composite over a fanout of observers.</summary>
    /// <param name="observers">The observers to notify.</param>
    private CompositeApplicationObserver(Fanout<IApplicationObserver> observers) : base(observers)
    {
    }

    /// <summary>
    /// Makes a composite whose only observer is the one given, the shape the default starts from:
    /// later observers are added with <c>Then</c>. Spelled the same way as the delivery observer and
    /// greeting writer composites' <c>Over</c>, so "a composite of this one" reads alike everywhere.
    /// </summary>
    /// <param name="observer">The first, and so far only, observer.</param>
    /// <returns>A composite that notifies <paramref name="observer"/> about each milestone.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static CompositeApplicationObserver Over(IApplicationObserver observer) => Of().Then(observer);

    /// <summary>
    /// The default observer when nobody has asked to hear about the application: a composite that
    /// already holds the do-nothing observer, so it can later be extended with <c>Then</c> like any
    /// other composite. Names the default once instead of each caller spelling it out.
    /// </summary>
    /// <returns>A composite of just <see cref="NullApplicationObserver.Instance"/>.</returns>
    public static CompositeApplicationObserver Silent() => Over(NullApplicationObserver.Instance);

    /// <inheritdoc />
    protected override CompositeApplicationObserver Create(Fanout<IApplicationObserver> members) => new(members);

    /// <summary>
    /// Combines observers into one that notifies each of them in order. Passing none gives an
    /// empty composite, which is a valid observer that tells nobody anything.
    /// </summary>
    /// <param name="observers">The observers to notify; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeApplicationObserver Of(params IApplicationObserver[] observers) =>
        new(Fanout<IApplicationObserver>.Of(observers));

    /// <summary>Tells every observer, in order, that the application is about to run.</summary>
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Starting() => Broadcast(observer => observer.Starting());

    /// <summary>Tells every observer, in order, how the application finished.</summary>
    /// <param name="outcome">The exit code the application returned.</param>
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Finished(ExitCode outcome) => Broadcast(outcome, static (observer, code) => observer.Finished(code));
}
