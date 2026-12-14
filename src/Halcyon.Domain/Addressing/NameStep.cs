using Halcyon.Domain.Patterns.Rules;

namespace Halcyon.Domain.Addressing;

/// <summary>An <see cref="INameStep"/> made from a function, with named ways to make the kinds of step there are.</summary>
internal sealed class NameStep : INameStep
{
    /// <summary>What the step does to the names.</summary>
    private readonly Func<IReadOnlyList<string>, IReadOnlyList<string>> apply;

    /// <summary>Creates a step.</summary>
    private NameStep(string label, bool mustLeaveSomeone, Func<IReadOnlyList<string>, IReadOnlyList<string>> apply)
    {
        Label = Argument.NotNull(label, typeof(NameStep));
        MustLeaveSomeone = mustLeaveSomeone;
        this.apply = Argument.NotNull(apply, typeof(NameStep));
    }

    /// <inheritdoc />
    public string Label { get; }

    /// <inheritdoc />
    public bool MustLeaveSomeone { get; }

    /// <summary>Makes a step that reshapes the whole list and may leave it empty.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="reshape">Turns the names into the names after the step.</param>
    /// <returns>The step.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static NameStep Reshaping(string label, Func<IReadOnlyList<string>, IReadOnlyList<string>> reshape) => new(label, false, reshape);

    /// <summary>Makes a step that rewrites each name on its own.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="rewrite">Rewrites one name.</param>
    /// <returns>The step.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static NameStep Rewriting(string label, Func<string, string> rewrite)
    {
        Argument.NotNull(rewrite, typeof(NameStep));
        return new(label, false, names => names.Select(rewrite).ToArray());
    }

    /// <summary>Makes a step that keeps only the names a specification accepts; it fails when no one is left.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="keep">What a name must satisfy to stay.</param>
    /// <returns>The step.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static NameStep Filtering(string label, Specification<string> keep)
    {
        Argument.NotNull(keep, typeof(NameStep));
        return new(label, true, names => names.Where(keep.IsSatisfiedBy).ToArray());
    }

    /// <summary>Makes a step that drops names by their position; it fails when no one is left.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="select">Chooses the names to keep from all of them.</param>
    /// <returns>The step.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static NameStep Selecting(string label, Func<IReadOnlyList<string>, IReadOnlyList<string>> select) => new(label, true, select);

    /// <inheritdoc />
    public IReadOnlyList<string> Apply(IReadOnlyList<string> names) => apply(Argument.NotNull(names, typeof(NameStep)));
}
