namespace Halcyon.Composition.Cli;

/// <summary>
/// The environment-variable layer of the command line: which options may take a default from a
/// <c>HALCYON_*</c> variable, what each variable is called, and which arguments a given environment adds.
/// Kept apart from <see cref="CommandLine"/> so parsing and defaulting can each be read (and tested) alone.
/// </summary>
internal static class EnvironmentDefaults
{
    /// <summary>What an environment contributes to a command line.</summary>
    /// <param name="Arguments">The option and value pairs to append to the arguments, in option order.</param>
    /// <param name="Variables">The names of the variables those pairs came from.</param>
    public readonly record struct Filling(IReadOnlyList<string> Arguments, IReadOnlyList<string> Variables);

    /// <summary>The options whose default may come from an environment variable (every one that takes a value except <c>--list</c>).</summary>
    private static readonly string[] Options = [CommandLine.NameOption, CommandLine.SalutationOption, CommandLine.StyleOption, CommandLine.RepeatOption, CommandLine.CaseOption, CommandLine.LanguageOption, CommandLine.GroupOption, CommandLine.OrderOption, CommandLine.NumberOption, CommandLine.FormatOption, CommandLine.TimeOfDayOption, CommandLine.OnOption, CommandLine.AlignOption, CommandLine.WidthOption, CommandLine.PrefixOption, CommandLine.SuffixOption, CommandLine.SeparatorOption, CommandLine.TerminatorOption];

    /// <summary>The environment variables that supply defaults, in the order the options are listed.</summary>
    public static IReadOnlyList<string> Variables { get; } = Options.Select(VariableFor).ToArray();

    /// <summary>Names the environment variable that supplies an option's default.</summary>
    /// <param name="option">The option, such as <c>--name</c>.</param>
    /// <returns>The variable, such as <c>HALCYON_NAME</c>; dashes become underscores (<c>HALCYON_TIME_OF_DAY</c>).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="option"/> is <see langword="null"/>.</exception>
    public static string VariableFor(string option)
    {
        if (option is null)
        {
            throw new ArgumentNullException(nameof(option), "There is no option to name an environment variable for.");
        }

        return "HALCYON_" + option.TrimStart('-').Replace('-', '_').ToUpperInvariant();
    }

    /// <summary>Works out which arguments an environment adds to the ones given; an argument always beats the environment and a blank variable counts as unset.</summary>
    /// <param name="args">The arguments the user typed.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <returns>The option and value pairs to add, with the variables they came from.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Filling Fill(IReadOnlyList<string> args, Func<string, string?> environment)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(environment);

        var added = new List<string>();
        var used = new List<string>();
        foreach (var option in Options.Where(option => !args.Contains(option)))
        {
            var variable = VariableFor(option);
            var value = environment(variable);
            if (!string.IsNullOrWhiteSpace(value))
            {
                added.Add(option);
                added.Add(value);
                used.Add(variable);
            }
        }

        return new Filling(added, used);
    }
}
