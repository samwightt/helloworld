using System.Globalization;

namespace Halcyon.Domain.Addressing;

/// <summary>
/// A way of dividing several names between lines, so one strategy answers "who is greeted together":
/// everyone on one line, each on a line of their own, the names sharing an initial or a surname, or a few at a time.
/// </summary>
internal sealed class NameGrouping
{
    /// <summary>The name of the grouping that puts everyone on one line.</summary>
    public const string TogetherName = "together";

    /// <summary>Creates a grouping.</summary>
    private NameGrouping(string name, Func<IReadOnlyList<string>, IReadOnlyList<IReadOnlyList<string>>> partition, bool eachPerson)
    {
        Name = Argument.NotNull(name, typeof(NameGrouping));
        PartitionNames = Argument.NotNull(partition, typeof(NameGrouping));
        EachPerson = eachPerson;
    }

    /// <summary>Everyone on one line; the default.</summary>
    public static NameGrouping Together { get; } = new(TogetherName, names => [names], false);

    /// <summary>Everyone on a line of their own.</summary>
    public static NameGrouping Each { get; } = new("each", names => names.Select(name => (IReadOnlyList<string>)[name]).ToArray(), true);

    /// <summary>Names that start with the same letter share a line, ignoring case, in the order the letters first appear.</summary>
    public static NameGrouping ByInitial { get; } = new("initial", names => GroupBy(names, name => StringInfo.GetNextTextElement(name)), false);

    /// <summary>Names with the same last word share a line, ignoring case, in the order the surnames first appear.</summary>
    public static NameGrouping BySurname { get; } = new("surname", names => GroupBy(names, NameParts.Surname), false);

    /// <summary>Makes a grouping that puts a fixed number of names on each line.</summary>
    /// <param name="count">How many names share a line; at least 1. The last line has the leftovers.</param>
    /// <returns>The grouping.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than 1.</exception>
    public static NameGrouping PerLine(int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        return new($"{count} per line", names => names.Chunk(count).Select(chunk => (IReadOnlyList<string>)chunk).ToArray(), count == 1);
    }

    /// <summary>What the grouping is called.</summary>
    public string Name { get; }

    /// <summary>Whether every line holds exactly one person, so something can be said about each person separately.</summary>
    public bool EachPerson { get; }

    /// <summary>Whether this is the default grouping, which other options may refine.</summary>
    public bool IsTogether => ReferenceEquals(this, Together);

    /// <summary>The rule that divides the names.</summary>
    private Func<IReadOnlyList<string>, IReadOnlyList<IReadOnlyList<string>>> PartitionNames { get; }

    /// <summary>Divides the names into lines.</summary>
    /// <param name="names">The names, in order.</param>
    /// <returns>The lines, each keeping its names in the order given.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <see langword="null"/>.</exception>
    public IReadOnlyList<IReadOnlyList<string>> Partition(IReadOnlyList<string> names) =>
        PartitionNames(Argument.NotNull(names, typeof(NameGrouping)));

    /// <summary>Groups names by a key, ignoring case, in the order the keys first appear.</summary>
    private static IReadOnlyList<IReadOnlyList<string>> GroupBy(IReadOnlyList<string> names, Func<string, string> key) =>
        names.GroupBy(key, StringComparer.OrdinalIgnoreCase).Select(group => (IReadOnlyList<string>)group.ToArray()).ToArray();
}
