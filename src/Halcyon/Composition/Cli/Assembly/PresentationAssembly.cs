using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli.Options;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>Reads every option that decides how a line looks (style, punctuation, frame, alignment, indent, clip, format and template) into one <see cref="LinePresentation"/>.</summary>
internal static class PresentationAssembly
{
    /// <summary>Reads the presentation options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="presentation">How each line looks; the default layout when no option was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every presentation option is valid.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out LinePresentation presentation, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        presentation = new LinePresentation(GreetingRequest.Default.Layout);
        var layout = GreetingRequest.Default.Layout;
        if (values.TryGetValue(CommandLine.StyleOption, out var style) && !GreetingStyles.TryFind(style, out layout))
        {
            problem = $"Unknown style '{style}'. Choose one of: {string.Join(", ", GreetingStyles.Names)}.";
            return false;
        }

        if (!PrintableTextOptions.TryRead(values, [CommandLine.SeparatorOption, CommandLine.TerminatorOption], out problem)
            || !PrintableTextOptions.TryRead(values, [CommandLine.PrefixOption, CommandLine.SuffixOption], out problem)
            || !AlignmentOptions.TryRead(values, out var alignment, out problem)
            || !WholeNumberOption.TryRead(values, CommandLine.IndentOption, 0, CommandLine.MostIndent, out var indent, out problem)
            || !WholeNumberOption.TryRead(values, CommandLine.ClipOption, CommandLine.MostClip.Least, CommandLine.MostClip.Most, out var clip, out problem)
            || !LineFormatOptions.TryRead(values, out var format, out var template, out problem)
            || !TryReadPersonalTemplates(values, out var personal, out problem)
            || !TryReadTemplateCycle(values, out var templateCycle, out problem)
            || !TryReadStyleCycle(values, out var styleCycle, out problem)
            || !TryReadPersonalStyles(values, out var personalStyles, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<KeyValuePair<string, string>>>(values, CommandLine.MarkForOption, "to put a mark before each person's line", EachPersonOption.IsEachPerson(values), MarkOverrides.TryRead, [], out var personalMarks, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<string>>(values, CommandLine.MarkCycleOption, "to put the next mark before each person's line", EachPersonOption.IsEachPerson(values), MarkCycle.TryRead, [], out var markCycle, out problem)
            || !EachPersonOption.TryRead<IReadOnlyList<KeyValuePair<string, string>>>(values, CommandLine.TagForOption, "to put a tag after each person's line", EachPersonOption.IsEachPerson(values), (string text, out IReadOnlyList<KeyValuePair<string, string>> read, out string? failure) => MarkOverrides.TryRead(text, CommandLine.TagForOption, "tag", out read, out failure), [], out var personalTags, out problem))
        {
            return false;
        }

        layout = new GreetingLayout(
            values.GetValueOrDefault(CommandLine.SeparatorOption) ?? layout.Separator,
            values.GetValueOrDefault(CommandLine.TerminatorOption) ?? layout.Terminator);
        var frame = new LineFrame(values.GetValueOrDefault(CommandLine.PrefixOption) ?? "", values.GetValueOrDefault(CommandLine.SuffixOption) ?? "");
        presentation = new LinePresentation(layout, frame, alignment, format, indent ?? 0) { Template = template, Clip = clip, PersonalTemplates = personal, TemplateCycle = templateCycle, StyleCycle = styleCycle, PersonalStyles = personalStyles, PersonalMarks = personalMarks, MarkCycle = markCycle, PersonalTags = personalTags };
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
