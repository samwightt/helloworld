namespace Halcyon.Domain.Patterns;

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
    public static Specification<T> Where(Func<T, bool> test) => new TestSpecification(Argument.NotNull(test));

    /// <summary>Answers whether a candidate qualifies.</summary>
    /// <param name="candidate">The candidate to judge.</param>
    /// <returns><see langword="true"/> if the candidate satisfies this specification.</returns>
    public abstract bool IsSatisfiedBy(T candidate);

    /// <summary>Combines this specification with another that must hold as well.</summary>
    /// <param name="other">The specification put to a candidate only if this one is satisfied.</param>
    /// <returns>A specification satisfied when both are, asking <paramref name="other"/> only when this one holds.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
    public Specification<T> And(Specification<T> other) => new BothSpecification(this, Argument.NotNull(other));

    /// <summary>A specification defined by a test.</summary>
    private sealed class TestSpecification(Func<T, bool> test) : Specification<T>
    {
        /// <inheritdoc />
        public override bool IsSatisfiedBy(T candidate) => test(candidate);
    }

    /// <summary>A specification that holds when two others do.</summary>
    private sealed class BothSpecification(Specification<T> first, Specification<T> second) : Specification<T>
    {
        /// <inheritdoc />
        public override bool IsSatisfiedBy(T candidate) => first.IsSatisfiedBy(candidate) && second.IsSatisfiedBy(candidate);
    }
}
