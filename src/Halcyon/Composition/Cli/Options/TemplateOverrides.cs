using Halcyon.Domain.Text.Casing;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--template-for</c>: semicolon-separated <c>name=template</c> pairs giving particular people lines of their own.</summary>
internal static class TemplateOverrides
{
    /// <summary>What separates the pairs: a semicolon, because templates usually contain commas.</summary>
    public const char Separator = ';';

    /// <summary>Reads the pairs and parses each template.</summary>
    /// <param name="text">What the user typed, such as <c>Ada={name}, welcome back!;G*=Dear {name}</c>.</param>
    /// <param name="own">Each person (or pattern) with their template, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=template</c> and every template can be used.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, TemplateGreetingFormatter>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.TemplateForOption, "name=template", out var pairs, out problem, Separator))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, TemplateGreetingFormatter>>();
        foreach (var (name, template) in pairs)
        {
            if (!TemplateGreetingFormatter.TryParse(template, out var formatter, out var reason, modifier => LetterCases.TryFind(modifier, out var rule) ? rule : null))
            {
                problem = $"{CommandLine.TemplateForOption} cannot use '{template}' for {name}: {reason}";
                return false;
            }

            read.Add(KeyValuePair.Create(name, formatter!));
        }

        own = read;
        return true;
    }
}
