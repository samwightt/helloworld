using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that puts a space and a tag after the lines of particular people and leaves everyone else's line as it is (a Decorator chosen per person).</summary>
internal sealed class TaggedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines may be tagged.</summary>
    private readonly IGreetingFormatter inner;

    /// <summary>The tags of particular people, found by name or pattern; the last matching entry wins.</summary>
    private readonly PersonalRules<string> tags;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines may be tagged.</param>
    /// <param name="tags">Each person (or <see cref="NamePattern"/>) with the tag to put after their line.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public TaggedGreetingFormatter(IGreetingFormatter inner, IEnumerable<KeyValuePair<string, string>> tags)
    {
        this.inner = Argument.NotNull(inner, typeof(TaggedGreetingFormatter));
        this.tags = new PersonalRules<string>(Argument.NotNull(tags, typeof(TaggedGreetingFormatter)));
    }

    /// <summary>Formats the greeting and puts its recipient's tag, if they have one, after the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner line, followed by a space and the tag for people with a tag.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        var line = inner.Format(Argument.NotNull(value, typeof(TaggedGreetingFormatter)));
        return tags.TryFind(value.Recipient.ToString(), out var tag) ? line + " " + tag : line;
    }
}
