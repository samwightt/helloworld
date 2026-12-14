using Halcyon.Domain.Text.Casing;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--template-cycle</c>: semicolon-separated templates handed out to the people greeted in turn.</summary>
internal static class TemplateCycle
{
    /// <summary>Reads the list and parses each template.</summary>
    /// <param name="text">What the user typed, such as <c>Hi {name};Dear {name}</c>.</param>
    /// <param name="cycle">The templates, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every template can be used.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<TemplateGreetingFormatter> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        cycle = [];
        var entries = text.Split(TemplateOverrides.Separator).Select(entry => entry.Trim()).ToList();
        if (entries.Any(entry => entry.Length == 0))
        {
            problem = $"{CommandLine.TemplateCycleOption} has an empty template in its list.";
            return false;
        }

        var read = new List<TemplateGreetingFormatter>();
        foreach (var entry in entries)
        {
            if (!TemplateGreetingFormatter.TryParse(entry, out var formatter, out var reason, modifier => LetterCases.TryFind(modifier, out var rule) ? rule : null))
            {
                problem = $"{CommandLine.TemplateCycleOption} cannot use '{entry}': {reason}";
                return false;
            }

            read.Add(formatter!);
        }

        problem = null;
        cycle = read;
        return true;
    }
}
