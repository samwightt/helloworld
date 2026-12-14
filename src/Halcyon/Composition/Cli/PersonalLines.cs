using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// Everything that gives particular people, or people in turn, a line of their own: templates, styles, marks and tags,
/// each by name or pattern (<c>--template-for</c>, <c>--style-for</c>, <c>--mark-for</c>, <c>--tag-for</c>) or handed out in
/// turn (<c>--template-cycle</c>, <c>--style-cycle</c>, <c>--mark-cycle</c>). Keeping them in one value (a parameter object)
/// means <see cref="LinePresentation"/> carries one property instead of seven, and the rules for how they layer
/// (a person's own template beats their style, a rotation replaces the usual line, marks go before and tags after)
/// live in one place.
/// </summary>
internal sealed record PersonalLines
{
    /// <summary>No person has a line of their own.</summary>
    public static PersonalLines None { get; } = new();

    /// <summary>Templates of particular people that write their lines in place of the usual one.</summary>
    public IReadOnlyList<KeyValuePair<string, TemplateGreetingFormatter>> Templates { get; init; } = [];

    /// <summary>Templates handed out to the people greeted in turn, in place of the usual line.</summary>
    public IReadOnlyList<TemplateGreetingFormatter> TemplateCycle { get; init; } = [];

    /// <summary>Layouts of particular people that punctuate their lines in place of the usual one.</summary>
    public IReadOnlyList<KeyValuePair<string, GreetingLayout>> Styles { get; init; } = [];

    /// <summary>Layouts handed out to the people greeted in turn, in place of the usual layout.</summary>
    public IReadOnlyList<GreetingLayout> StyleCycle { get; init; } = [];

    /// <summary>Marks put before particular people's lines.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Marks { get; init; } = [];

    /// <summary>Marks handed out in turn to people without a mark of their own.</summary>
    public IReadOnlyList<string> MarkCycle { get; init; } = [];

    /// <summary>Tags put after particular people's lines.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Tags { get; init; } = [];

    /// <summary>Tags handed out in turn to people without a tag of their own.</summary>
    public IReadOnlyList<string> TagCycle { get; init; } = [];

    /// <summary>The per-person options with the names or patterns each one uses, so a name that nobody greeted can be reported against the option that mentioned it.</summary>
    /// <returns>Each option name with the names or patterns it was given, in the order the options are checked.</returns>
    public IEnumerable<(string Option, IEnumerable<string> Names)> Named() =>
    [
        (CommandLine.StyleForOption, Styles.Select(entry => entry.Key)),
        (CommandLine.TemplateForOption, Templates.Select(entry => entry.Key)),
        (CommandLine.MarkForOption, Marks.Select(entry => entry.Key)),
        (CommandLine.TagForOption, Tags.Select(entry => entry.Key)),
    ];

    /// <summary>Finds the formatter that replaces the usual line for everyone, when a template or style cycle was given.</summary>
    /// <returns>A formatter that rotates through the cycle, or <see langword="null"/> when no cycle replaces the usual line.</returns>
    public IGreetingFormatter? Rotation() =>
        TemplateCycle.Count > 0 ? new CyclingGreetingFormatter(TemplateCycle.Cast<IGreetingFormatter>().ToList())
        : StyleCycle.Count > 0 ? new CyclingGreetingFormatter(StyleCycle.Cast<IGreetingFormatter>().ToList())
        : null;

    /// <summary>Layers the personal lines over the usual formatter: own styles and templates replace it for their people (templates win), marks go before and tags after.</summary>
    /// <param name="usual">The formatter that writes everyone's line when they have nothing of their own.</param>
    /// <returns>The usual formatter itself when nobody has anything of their own, otherwise the layered formatter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="usual"/> is <see langword="null"/>.</exception>
    public IGreetingFormatter Apply(IGreetingFormatter usual)
    {
        ArgumentNullException.ThrowIfNull(usual);

        var line = Templates.Count + Styles.Count == 0
            ? usual
            : new PersonalGreetingFormatter(
                usual,
                Styles.Select(entry => KeyValuePair.Create(entry.Key, (IGreetingFormatter)entry.Value))
                    .Concat(Templates.Select(entry => KeyValuePair.Create(entry.Key, (IGreetingFormatter)entry.Value))));
        var marked = Marks.Count + MarkCycle.Count == 0 ? line : new MarkedGreetingFormatter(line, Marks, MarkCycle);
        return Tags.Count + TagCycle.Count == 0 ? marked : new TaggedGreetingFormatter(marked, Tags, TagCycle);
    }
}
