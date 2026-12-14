using Halcyon.Composition.Cli.Options;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>Reads the options that give particular people, or people in turn, a line of their own (<c>--template-for</c>, <c>--template-cycle</c>, <c>--style-for</c>, <c>--style-cycle</c>, <c>--mark-for</c>, <c>--mark-cycle</c> and <c>--tag-for</c>) into one <see cref="PersonalLines"/>.</summary>
internal static class PersonalLinesAssembly
{
    /// <summary>Reads the per-person line options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="personal">What the options ask for; <see cref="PersonalLines.None"/> when none was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every option is valid and none clashes with another.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out PersonalLines personal, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        personal = PersonalLines.None;
        var eachPerson = EachPersonOption.IsEachPerson(values);
        if (!TryReadPersonalTemplates(values, out var templates, out problem)
            || !TryReadTemplateCycle(values, out var templateCycle, out problem)
            || !TryReadStyleCycle(values, out var styleCycle, out problem)
            || !TryReadPersonalStyles(values, out var styles, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<KeyValuePair<string, string>>>(values, CommandLine.MarkForOption, "to put a mark before each person's line", eachPerson, MarkOverrides.TryRead, [], out var marks, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<string>>(values, CommandLine.MarkCycleOption, "to put the next mark before each person's line", eachPerson, MarkCycle.TryRead, [], out var markCycle, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<KeyValuePair<string, string>>>(values, CommandLine.TagForOption, "to put a tag after each person's line", eachPerson, (string text, out IReadOnlyList<KeyValuePair<string, string>> read, out string? failure) => MarkOverrides.TryRead(text, CommandLine.TagForOption, "tag", out read, out failure), [], out var tags, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<string>>(values, CommandLine.TagCycleOption, "to put the next tag after each person's line", eachPerson, TagCycle.TryRead, [], out var tagCycle, out problem))
        {
            return false;
        }

        personal = new PersonalLines
        {
            Templates = templates,
            TemplateCycle = templateCycle,
            Styles = styles,
            StyleCycle = styleCycle,
            Marks = marks,
            MarkCycle = markCycle,
            Tags = tags,
            TagCycle = tagCycle,
        };
        return true;
    }

    /// <summary>Reads <c>--style-for</c>, which needs <c>--group each</c> and cannot be mixed with <c>--format</c>, whose lines have no punctuation to change.</summary>
    private static bool TryReadPersonalStyles(IReadOnlyDictionary<string, string> values, out IReadOnlyList<KeyValuePair<string, GreetingLayout>> personal, out string? problem)
    {
        if (!EachPersonOption.TryRead(values, CommandLine.StyleForOption, "to punctuate each person's line in their own style", EachPersonOption.IsEachPerson(values), StyleOverrides.TryRead, [], out personal, out problem))
        {
            return false;
        }

        if (personal.Count > 0 && values.ContainsKey(CommandLine.FormatOption))
        {
            problem = $"{CommandLine.FormatOption} cannot be combined with {CommandLine.StyleForOption}, because formatted lines have no punctuation to change; leave one out.";
            return false;
        }

        return true;
    }

    /// <summary>Reads <c>--style-cycle</c>, which needs <c>--group each</c> and cannot be mixed with anything else that sets the line's punctuation or writes it whole.</summary>
    private static bool TryReadStyleCycle(IReadOnlyDictionary<string, string> values, out IReadOnlyList<GreetingLayout> cycle, out string? problem)
    {
        if (!EachPersonOption.TryRead(values, CommandLine.StyleCycleOption, "to punctuate each person's line in the next style", EachPersonOption.IsEachPerson(values), StyleCycle.TryRead, [], out cycle, out problem))
        {
            return false;
        }

        var clash = cycle.Count == 0 ? null : new[] { CommandLine.StyleOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption, CommandLine.FormatOption, CommandLine.TemplateOption, CommandLine.TemplateCycleOption }.FirstOrDefault(values.ContainsKey);
        if (clash is not null)
        {
            problem = $"{clash} cannot be combined with {CommandLine.StyleCycleOption}, which sets each line's punctuation; leave one out.";
            return false;
        }

        return true;
    }

    /// <summary>Reads <c>--template-cycle</c>, which needs <c>--group each</c> and has no use beside the options that set the line's own look.</summary>
    private static bool TryReadTemplateCycle(IReadOnlyDictionary<string, string> values, out IReadOnlyList<TemplateGreetingFormatter> cycle, out string? problem)
    {
        if (!EachPersonOption.TryRead(values, CommandLine.TemplateCycleOption, "to write each person's line from the next template", EachPersonOption.IsEachPerson(values), TemplateCycle.TryRead, [], out cycle, out problem))
        {
            return false;
        }

        var clash = cycle.Count == 0 ? null : new[] { CommandLine.StyleOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption, CommandLine.FormatOption }.FirstOrDefault(values.ContainsKey);
        if (clash is not null)
        {
            problem = $"{clash} has no effect with {CommandLine.TemplateCycleOption}, which writes its own lines; leave one out.";
            return false;
        }

        return true;
    }

    /// <summary>Reads <c>--template-for</c>, which needs <c>--group each</c> so every person has a line of their own.</summary>
    private static bool TryReadPersonalTemplates(IReadOnlyDictionary<string, string> values, out IReadOnlyList<KeyValuePair<string, TemplateGreetingFormatter>> personal, out string? problem) =>
        EachPersonOption.TryRead(values, CommandLine.TemplateForOption, "to write each person's line from their own template", EachPersonOption.IsEachPerson(values), TemplateOverrides.TryRead, [], out personal, out problem);
}
