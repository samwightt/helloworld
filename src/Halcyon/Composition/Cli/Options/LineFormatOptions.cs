using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Text.Casing;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that decide what kind of line is written: <c>--format</c> and <c>--template</c>, and which style options they make pointless.</summary>
internal static class LineFormatOptions
{
    /// <summary>Reads the format and template options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="format">The kind of line to write; <see cref="LineFormat.Text"/> unless <c>--format</c> says otherwise.</param>
    /// <param name="template">The template that writes each line, or <see langword="null"/> when none was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the format is known, the template is usable, and neither clashes with an option that has no effect alongside it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out LineFormat format, out TemplateGreetingFormatter? template, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        format = LineFormat.Text;
        template = null;
        problem = null;
        if (values.TryGetValue(CommandLine.FormatOption, out var formatName))
        {
            if (!GreetingFormats.TryFind(formatName, out format))
            {
                problem = $"Unknown format '{formatName}'. Choose one of: {string.Join(", ", GreetingFormats.Names)}.";
                return false;
            }

            var clash = FirstPresent(values, CommandLine.StyleOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption);
            if (format != LineFormat.Text && clash is not null)
            {
                problem = $"{clash} has no effect on --format {formatName.ToLowerInvariant()}, which writes its own line; leave {clash} out.";
                return false;
            }
        }

        if (!values.TryGetValue(CommandLine.TemplateOption, out var templateText))
        {
            return true;
        }

        if (!TemplateGreetingFormatter.TryParse(templateText, out template, out var templateProblem, modifier => LetterCases.TryFind(modifier, out var rule) ? rule : null))
        {
            problem = $"{CommandLine.TemplateOption} cannot be used: {templateProblem}";
            return false;
        }

        var templateClash = FirstPresent(values, CommandLine.StyleOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption, CommandLine.FormatOption);
        if (templateClash is not null)
        {
            problem = $"{templateClash} has no effect with {CommandLine.TemplateOption}, which writes its own line; leave one out.";
            return false;
        }

        return true;
    }

    /// <summary>Finds the first of some options that was given.</summary>
    private static string? FirstPresent(IReadOnlyDictionary<string, string> values, params string[] options) =>
        options.FirstOrDefault(values.ContainsKey);
}
