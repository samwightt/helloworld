namespace Halcyon.Composition.Cli.Choices;

/// <summary>
/// A way of dividing several names between lines, so one strategy answers "who is greeted together":
/// everyone on one line, each on a line of their own, or the names sharing an initial.
/// </summary>
/// <param name="Name">The name the user picks it by, such as <c>each</c>.</param>
/// <param name="Partition">Divides the names into lines, keeping each line's names in the order given.</param>
/// <param name="EachPerson">Whether every line holds exactly one person, so something can be said about each person separately.</param>
internal sealed record NameGrouping(string Name, Func<IReadOnlyList<string>, IReadOnlyList<IReadOnlyList<string>>> Partition, bool EachPerson = false)
{
    /// <summary>Everyone on one line; the default.</summary>
    public const string TogetherName = "together";

    /// <summary>Whether this is the default grouping, which other options may refine (<c>--per-line</c>).</summary>
    public bool IsTogether => Name == TogetherName;
}
