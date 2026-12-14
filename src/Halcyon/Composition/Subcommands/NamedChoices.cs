namespace Halcyon.Composition.Subcommands;

/// <summary>
/// The fixed set of names an option accepts (<c>--mode inner|letters|words</c>) and the value each stands for.
/// Subcommands declare one of these per choice option, so matching (case-insensitive), the fallback and the
/// "Unknown ... Choose one of" message are written once instead of in every subcommand.
/// </summary>
/// <typeparam name="T">What a name stands for: usually an enum member, or the name itself for <see cref="NamedChoices.Of(string, string[])" />.</typeparam>
internal sealed class NamedChoices<T>
{
    private readonly string _label;
    private readonly (string Name, T Value)[] _choices;

    /// <summary>Creates a set of choices.</summary>
    /// <param name="label">What the option picks, for messages ("mode" gives "Unknown mode 'x'").</param>
    /// <param name="choices">Each accepted name, in the order shown to the user, with its value; names are lower-case.</param>
    public NamedChoices(string label, params (string Name, T Value)[] choices)
    {
        _label = label;
        _choices = choices;
    }

    /// <summary>The accepted names, in display order, joined with <c>|</c> for usage lines.</summary>
    public string Usage => string.Join("|", _choices.Select(choice => choice.Name));

    /// <summary>Reads <paramref name="option" /> from the parsed arguments and resolves it to a value.</summary>
    /// <param name="parsed">The parsed command line.</param>
    /// <param name="option">The option name, such as <c>--mode</c>.</param>
    /// <param name="fallback">The value to use when the option was not given.</param>
    /// <param name="value">The resolved value, or <paramref name="fallback" /> on failure.</param>
    /// <param name="problem">Why the name was not accepted; <see langword="null" /> on success.</param>
    /// <returns><see langword="true" /> when the option was absent or named a choice.</returns>
    public bool TryResolve(SubcommandArguments parsed, string option, T fallback, out T value, out string? problem)
    {
        value = fallback;
        problem = null;
        if (!parsed.TryGet(option, out var name))
        {
            return true;
        }

        if (TryResolveName(name, out var resolved, out problem))
        {
            value = resolved;
            return true;
        }

        return false;
    }

    /// <summary>Resolves a name given directly (for example as a positional argument) to a value.</summary>
    /// <param name="name">The name; case is ignored.</param>
    /// <param name="value">The resolved value, or the default value on failure.</param>
    /// <param name="problem">Why the name was not accepted; <see langword="null" /> on success.</param>
    /// <returns><see langword="true" /> when <paramref name="name" /> names a choice.</returns>
    public bool TryResolveName(string name, out T value, out string? problem)
    {
        foreach (var choice in _choices)
        {
            if (choice.Name == name.ToLowerInvariant())
            {
                value = choice.Value;
                problem = null;
                return true;
            }
        }

        value = default!;
        problem = $"Unknown {_label} '{name}'. Choose one of: {string.Join(", ", _choices.Select(choice => choice.Name))}.";
        return false;
    }
}

/// <summary>Factory helpers for <see cref="NamedChoices{T}" />.</summary>
internal static class NamedChoices
{
    /// <summary>Creates choices whose values are the names themselves.</summary>
    /// <param name="label">What the option picks, for messages.</param>
    /// <param name="names">The accepted names, lower-case, in display order.</param>
    /// <returns>The choices.</returns>
    public static NamedChoices<string> Of(string label, params string[] names) =>
        new(label, names.Select(name => (name, name)).ToArray());
}
