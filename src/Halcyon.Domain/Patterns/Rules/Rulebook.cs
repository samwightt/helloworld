using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Domain.Patterns.Rules;

/// <summary>
/// An ordered set of requirements, each a <see cref="Specification{T}"/> paired with the verdict
/// that names how a candidate failed it (a Specification-driven Chain of Responsibility). A
/// candidate is judged by the first requirement it fails, in order, so later requirements may
/// assume the earlier ones held; a candidate that fails none gets the accepting verdict. The
/// "check, then say which check" ladder of <c>if</c> statements becomes data, so adding a
/// requirement is one more <see cref="Requiring"/> call and each verdict is stated beside the
/// rule it belongs to.
/// </summary>
/// <typeparam name="T">The type of candidate judged.</typeparam>
/// <typeparam name="TVerdict">The type of verdict handed back.</typeparam>
internal sealed class Rulebook<T, TVerdict>
    where TVerdict : class
{
    /// <summary>The verdict for a candidate that meets every requirement.</summary>
    private readonly TVerdict _accepted;

    /// <summary>The requirements in the order they are checked.</summary>
    private readonly Chain<Requirement> _requirements;

    /// <summary>Creates a rulebook.</summary>
    /// <param name="accepted">The verdict for a candidate that meets every requirement.</param>
    /// <param name="requirements">The requirements, in order.</param>
    private Rulebook(TVerdict accepted, Chain<Requirement> requirements)
    {
        _accepted = accepted;
        _requirements = requirements;
    }

    /// <summary>Starts a rulebook with no requirements, which accepts every candidate.</summary>
    /// <param name="accepted">The verdict for a candidate that meets every requirement.</param>
    /// <returns>An empty rulebook.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="accepted"/> is <see langword="null"/>.</exception>
    public static Rulebook<T, TVerdict> Accepting(TVerdict accepted) =>
        new(Argument.NotNull(accepted), Chain<Requirement>.Of([]));

    /// <summary>Adds a requirement after the existing ones.</summary>
    /// <param name="requirement">What a candidate must satisfy.</param>
    /// <param name="refusal">The verdict for a candidate that fails <paramref name="requirement"/>.</param>
    /// <returns>A new rulebook with the requirement last; this one is unchanged.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public Rulebook<T, TVerdict> Requiring(Specification<T> requirement, TVerdict refusal) =>
        new(_accepted, _requirements.Then(new Requirement(Argument.NotNull(requirement), Argument.NotNull(refusal))));

    /// <summary>Judges a candidate by the first requirement it fails.</summary>
    /// <param name="candidate">The candidate to judge.</param>
    /// <returns>The refusal of the first requirement <paramref name="candidate"/> fails, or the accepting verdict if it fails none.</returns>
    public TVerdict Judge(T candidate) =>
        _requirements.Fold<TVerdict?>(null, (refused, step) => refused ?? step.RefusalFor(candidate)) ?? _accepted;

    /// <summary>A requirement and the verdict for failing it.</summary>
    /// <param name="Specification">What a candidate must satisfy.</param>
    /// <param name="Refusal">The verdict for a candidate that does not.</param>
    private sealed record Requirement(Specification<T> Specification, TVerdict Refusal)
    {
        /// <summary>Answers how a candidate failed this requirement, if it did.</summary>
        /// <param name="candidate">The candidate being judged.</param>
        /// <returns>The refusal when <paramref name="candidate"/> does not satisfy the specification; otherwise <see langword="null"/>.</returns>
        public TVerdict? RefusalFor(T candidate) => Specification.IsSatisfiedBy(candidate) ? null : Refusal;
    }
}
