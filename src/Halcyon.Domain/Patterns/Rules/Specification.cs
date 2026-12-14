namespace Halcyon.Domain.Patterns.Rules;

/// <summary>
/// A named, composable yes/no question about a candidate (the Specification pattern). A rule such
/// as "a receipt exists" or "the receipt is for this greeting" is a value that can be combined with
/// <see cref="And"/> instead of being re-spelled as a chain of conditions in every method that needs
/// it, and the combination keeps the order and the short-circuit that make later questions safe to
/// ask: the second specification of an <see cref="And"/> is never put to a candidate the first refused.
/// </summary>
/// <typeparam name="T">The type of candidate the specification judges.</typeparam>
internal abstract class Specification<T>
{
    /// <summary>Makes a specification from a test.</summary>
    /// <param name="test">Answers whether a candidate qualifies.</param>
    /// <returns>A specification satisfied exactly when <paramref name="test"/> is true.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="test"/> is <see langword="null"/>.</exception>
    public static Specification<T> Where(Func<T, bool> test) => Where("condition", test);

    /// <summary>Makes a named specification from a test, so a failure can say which requirement was not met.</summary>
    /// <param name="name">What the specification requires, in a word or two ("salutation").</param>
    /// <param name="test">Answers whether a candidate qualifies.</param>
    /// <returns>A specification satisfied exactly when <paramref name="test"/> is true.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> or <paramref name="test"/> is <see langword="null"/>.</exception>
    public static Specification<T> Where(string name, Func<T, bool> test) =>
        new TestSpecification(Argument.NotNull(name), Argument.NotNull(test));

    /// <summary>Requires every one of a set of specifications, in order.</summary>
    /// <param name="requirements">The specifications that must all hold; may be empty.</param>
    /// <returns>A specification satisfied when every requirement is, or by every candidate when there are none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="requirements"/> or one of its elements is <see langword="null"/>.</exception>
    public static Specification<T> AllOf(IEnumerable<Specification<T>> requirements)
    {
        if (requirements is null)
        {
            throw new ArgumentNullException(nameof(requirements), "A combined specification needs the requirements to combine, and 'requirements' was null.");
        }
        return requirements.Aggregate(Where("anything", static _ => true), (all, next) => all.And(Argument.NotNull(next)));
    }

    /// <summary>What the specification requires, in a phrase ("salutation and recipient").</summary>
    public abstract string Name { get; }

    /// <summary>Answers whether a candidate qualifies.</summary>
    /// <param name="candidate">The candidate to judge.</param>
    /// <returns><see langword="true"/> if the candidate satisfies this specification.</returns>
    public abstract bool IsSatisfiedBy(T candidate);

    /// <summary>Lists, in order, every named requirement a candidate fails; unlike <see cref="IsSatisfiedBy"/>, all of them are asked, not just up to the first refusal.</summary>
    /// <param name="candidate">The candidate to judge.</param>
    /// <returns>The names of the unmet requirements; empty when the candidate satisfies the specification.</returns>
    public abstract IReadOnlyList<string> Unmet(T candidate);

    /// <summary>Combines this specification with another that must hold as well.</summary>
    /// <param name="other">The specification put to a candidate only if this one is satisfied.</param>
    /// <returns>A specification satisfied when both are, asking <paramref name="other"/> only when this one holds.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
    public Specification<T> And(Specification<T> other) => new BothSpecification(this, Argument.NotNull(other));

    /// <summary>A specification defined by a test.</summary>
    private sealed class TestSpecification(string name, Func<T, bool> test) : Specification<T>
    {
        /// <inheritdoc />
        public override string Name => name;

        /// <inheritdoc />
        public override bool IsSatisfiedBy(T candidate) => test(candidate);

        /// <inheritdoc />
        public override IReadOnlyList<string> Unmet(T candidate) => test(candidate) ? [] : [name];
    }

    /// <summary>A specification that holds when two others do.</summary>
    private sealed class BothSpecification(Specification<T> first, Specification<T> second) : Specification<T>
    {
        /// <inheritdoc />
        public override string Name => $"{first.Name} and {second.Name}";

        /// <inheritdoc />
        public override bool IsSatisfiedBy(T candidate) => first.IsSatisfiedBy(candidate) && second.IsSatisfiedBy(candidate);

        /// <inheritdoc />
        public override IReadOnlyList<string> Unmet(T candidate) => [.. first.Unmet(candidate), .. second.Unmet(candidate)];
    }
}
