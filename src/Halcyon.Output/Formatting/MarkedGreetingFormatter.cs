using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that puts a mark and a space before the lines of particular people and leaves everyone else's line as it is (a Decorator chosen per person).</summary>
internal sealed class MarkedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines may be marked.</summary>
    private readonly IGreetingFormatter inner;

    /// <summary>The marks of particular people, found by name or pattern; the last matching entry wins.</summary>
    private readonly PersonalRules<string> marks;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines may be marked.</param>
    /// <param name="marks">Each person (or <see cref="NamePattern"/>) with the mark to put before their line.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public MarkedGreetingFormatter(IGreetingFormatter inner, IEnumerable<KeyValuePair<string, string>> marks)
    {
        this.inner = Argument.NotNull(inner, typeof(MarkedGreetingFormatter));
        this.marks = new PersonalRules<string>(Argument.NotNull(marks, typeof(MarkedGreetingFormatter)));
    }

    /// <summary>Formats the greeting and puts its recipient's mark, if they have one, before the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner line, preceded by the mark and a space for people with a mark.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        var line = inner.Format(Argument.NotNull(value, typeof(MarkedGreetingFormatter)));
        return marks.TryFind(value.Recipient.ToString(), out var mark) ? mark + " " + line : line;
    }
}
