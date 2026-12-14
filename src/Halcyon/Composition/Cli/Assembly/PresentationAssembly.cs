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
            || !TryReadTemplateCycle(values, out var templateCycle, out problem))
        {
            return false;
        }

        layout = new GreetingLayout(
            values.GetValueOrDefault(CommandLine.SeparatorOption) ?? layout.Separator,
            values.GetValueOrDefault(CommandLine.TerminatorOption) ?? layout.Terminator);
        var frame = new LineFrame(values.GetValueOrDefault(CommandLine.PrefixOption) ?? "", values.GetValueOrDefault(CommandLine.SuffixOption) ?? "");
        presentation = new LinePresentation(layout, frame, alignment, format, indent ?? 0) { Template = template, Clip = clip, PersonalTemplates = personal, TemplateCycle = templateCycle };
        return true;
    }

    /// <summary>Reads <c>--template-cycle</c>, which needs <c>--group each</c> and has no use beside the options that set the line's own look.</summary>
    private static bool TryReadTemplateCycle(IReadOnlyDictionary<string, string> values, out IReadOnlyList<TemplateGreetingFormatter> cycle, out string? problem)
    {
        problem = null;
        cycle = [];
        if (!values.TryGetValue(CommandLine.TemplateCycleOption, out var typed))
        {
            return true;
        }

        var eachPerson = values.TryGetValue(CommandLine.GroupOption, out var group) && GreetingGroupings.TryFind(group, out var grouping) && grouping.EachPerson;
        if (!eachPerson)
        {
            problem = $"{CommandLine.TemplateCycleOption} needs {CommandLine.GroupOption} each, to write each person's line from the next template.";
            return false;
        }

        var clash = new[] { CommandLine.StyleOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption, CommandLine.FormatOption }.FirstOrDefault(values.ContainsKey);
        if (clash is not null)
        {
            problem = $"{clash} has no effect with {CommandLine.TemplateCycleOption}, which writes its own lines; leave one out.";
            return false;
        }

        return TemplateCycle.TryRead(typed, out cycle, out problem);
    }

    /// <summary>Reads <c>--template-for</c>, which needs <c>--group each</c> so every person has a line of their own.</summary>
    private static bool TryReadPersonalTemplates(IReadOnlyDictionary<string, string> values, out IReadOnlyList<KeyValuePair<string, TemplateGreetingFormatter>> personal, out string? problem)
    {
        problem = null;
        personal = [];
        if (!values.TryGetValue(CommandLine.TemplateForOption, out var typed))
        {
            return true;
        }

        var eachPerson = values.TryGetValue(CommandLine.GroupOption, out var group) && GreetingGroupings.TryFind(group, out var grouping) && grouping.EachPerson;
        if (!eachPerson)
        {
            problem = $"{CommandLine.TemplateForOption} needs {CommandLine.GroupOption} each, to write each person's line from their own template.";
            return false;
        }

        return TemplateOverrides.TryRead(typed, out personal, out problem);
    }
}
