using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--language auto</c> mean "the language of my locale": it is replaced by the language named in the first of
/// <c>LC_ALL</c>, <c>LC_MESSAGES</c> and <c>LANG</c> that holds a known one (<c>fr_FR.UTF-8</c> gives <c>french</c>),
/// and by <c>english</c> when none does. <c>HALCYON_LANGUAGE=auto</c> means the same when no <c>--language</c> is given.
/// </summary>
internal sealed class LocaleLanguageExpander : IArgumentExpander
{
    /// <summary>The value of <c>--language</c> that asks for the locale's language.</summary>
    public const string Marker = "auto";

    /// <summary>The language used when the locale names none that is known.</summary>
    public const string Fallback = "english";

    /// <summary>The variables that hold the locale, in the order they override each other.</summary>
    private static readonly string[] Variables = ["LC_ALL", "LC_MESSAGES", "LANG"];

    /// <summary>Replaces <c>--language auto</c> (or <c>HALCYON_LANGUAGE=auto</c> with no <c>--language</c>) with the locale's language.</summary>
    /// <param name="args">The arguments as the previous step left them.</param>
    /// <param name="context">Gives the environment variables; not read unless <c>--language auto</c> is present.</param>
    /// <returns>The arguments with the language named in place of the marker, or the same arguments when there is no marker.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ExpansionResult Expand(IReadOnlyList<string> args, ProcessContext context)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(context);

        var at = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => args[i!.Value] == CommandLine.LanguageOption
                && string.Equals(args[i.Value + 1], Marker, StringComparison.OrdinalIgnoreCase));
        if (at is null)
        {
            return args.Contains(CommandLine.LanguageOption) || !IsAuto(context.Environment(EnvironmentDefaults.VariableFor(CommandLine.LanguageOption)))
                ? ExpansionResult.Of(args)
                : ExpansionResult.Of([.. args, CommandLine.LanguageOption, LanguageOf(context)]);
        }

        var expanded = args.ToList();
        expanded[at.Value + 1] = LanguageOf(context);
        return ExpansionResult.Of(expanded);
    }

    /// <summary>Tells whether a value asks for the locale's language.</summary>
    /// <param name="value">What an option or variable holds, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when it is the marker, in any case.</returns>
    private static bool IsAuto(string? value) => string.Equals(value?.Trim(), Marker, StringComparison.OrdinalIgnoreCase);

    /// <summary>Finds the language the locale in the environment speaks.</summary>
    /// <param name="context">Gives the environment variables.</param>
    /// <returns>The language's name, or <see cref="Fallback"/> when no variable names a known one.</returns>
    private static string LanguageOf(ProcessContext context) =>
        Variables
            .Select(context.Environment)
            .Where(locale => !string.IsNullOrWhiteSpace(locale))
            .Select(locale => Languages.TryFindByLocale(locale!, out var name) ? name : null)
            .FirstOrDefault(name => name is not null) ?? Fallback;
}
