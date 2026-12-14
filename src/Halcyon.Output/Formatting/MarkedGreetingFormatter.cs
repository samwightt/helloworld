using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that puts a mark and a space before lines: particular people get a mark of their own, and the people without one may be given marks from a list in turn (a Decorator chosen per person).</summary>
internal sealed class MarkedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines may be marked.</summary>
    private readonly IGreetingFormatter inner;

    /// <summary>The marks of particular people, found by name or pattern; the last matching entry wins.</summary>
    private readonly PersonalRules<string> marks;

    /// <summary>The marks handed out in turn to people without a mark of their own; empty for none.</summary>
    private readonly IReadOnlyList<string> cycle;

    /// <summary>How many people have been given a mark from the cycle so far.</summary>
    private int dealt;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines may be marked.</param>
    /// <param name="marks">Each person (or <see cref="NamePattern"/>) with the mark to put before their line.</param>
    /// <param name="cycle">Marks handed out in turn to people without a mark of their own, wrapping around after the last; <see langword="null"/> or empty for none.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> or <paramref name="marks"/> is <see langword="null"/>.</exception>
    public MarkedGreetingFormatter(IGreetingFormatter inner, IEnumerable<KeyValuePair<string, string>> marks, IReadOnlyList<string>? cycle = null)
    {
        this.cycle = cycle ?? [];
        this.inner = Argument.NotNull(inner, typeof(MarkedGreetingFormatter));
        this.marks = new PersonalRules<string>(Argument.NotNull(marks, typeof(MarkedGreetingFormatter)));
    }

    /// <summary>Formats the greeting and puts its recipient's mark, if they have one, before the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner line, preceded by a mark and a space for people with a mark of their own or a turn in the cycle.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        var line = inner.Format(Argument.NotNull(value, typeof(MarkedGreetingFormatter)));
        if (marks.TryFind(value.Recipient.ToString(), out var mark))
        {
            return mark + " " + line;
        }

        return cycle.Count == 0 ? line : cycle[(int)((uint)(Interlocked.Increment(ref dealt) - 1) % (uint)cycle.Count)] + " " + line;
    }
}
