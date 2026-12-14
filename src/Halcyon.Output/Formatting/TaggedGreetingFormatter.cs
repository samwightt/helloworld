using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that puts a space and a tag after lines: particular people get a tag of their own, and the people without one may be given tags from a list in turn (a Decorator chosen per person).</summary>
internal sealed class TaggedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines may be tagged.</summary>
    private readonly IGreetingFormatter inner;

    /// <summary>The tags of particular people, found by name or pattern; the last matching entry wins.</summary>
    private readonly PersonalRules<string> tags;

    /// <summary>The tags handed out in turn to people without a tag of their own; empty for none.</summary>
    private readonly IReadOnlyList<string> cycle;

    /// <summary>How many people have been given a tag from the cycle so far.</summary>
    private int dealt;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines may be tagged.</param>
    /// <param name="tags">Each person (or <see cref="NamePattern"/>) with the tag to put after their line.</param>
    /// <param name="cycle">Tags handed out in turn to people without a tag of their own, wrapping around after the last; <see langword="null"/> or empty for none.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> or <paramref name="tags"/> is <see langword="null"/>.</exception>
    public TaggedGreetingFormatter(IGreetingFormatter inner, IEnumerable<KeyValuePair<string, string>> tags, IReadOnlyList<string>? cycle = null)
    {
        this.cycle = cycle ?? [];
        this.inner = Argument.NotNull(inner, typeof(TaggedGreetingFormatter));
        this.tags = new PersonalRules<string>(Argument.NotNull(tags, typeof(TaggedGreetingFormatter)));
    }

    /// <summary>Formats the greeting and puts its recipient's tag, if they have one, after the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner line, followed by a space and a tag for people with a tag of their own or a turn in the cycle.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        var line = inner.Format(Argument.NotNull(value, typeof(TaggedGreetingFormatter)));
        if (tags.TryFind(value.Recipient.ToString(), out var tag))
        {
            return line + " " + tag;
        }

        return cycle.Count == 0 ? line : line + " " + cycle[(int)((uint)(Interlocked.Increment(ref dealt) - 1) % (uint)cycle.Count)];
    }
}
