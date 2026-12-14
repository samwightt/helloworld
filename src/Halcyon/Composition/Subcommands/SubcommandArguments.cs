namespace Halcyon.Composition.Subcommands;

/// <summary>
/// The arguments of a subcommand, split into options with values (<c>--seed 7</c>), flags (<c>--verbose</c>) and plain
/// arguments, each checked against what the subcommand declares. Knows nothing about what any option means.
/// </summary>
internal sealed class SubcommandArguments
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);

    private SubcommandArguments()
    {
    }

    /// <summary>The plain arguments (those that are not options or their values), in order.</summary>
    public List<string> Positionals { get; } = [];

    /// <summary>Whether a flag was given.</summary>
    /// <param name="flag">The flag, with its dashes.</param>
    /// <returns><see langword="true"/> when it was given.</returns>
    public bool Has(string flag) => _flags.Contains(flag);

    /// <summary>Looks up an option's value.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <param name="value">The value when it was given.</param>
    /// <returns><see langword="true"/> when it was given.</returns>
    public bool TryGet(string option, out string value) => _values.TryGetValue(option, out value!);

    /// <summary>Reads a whole-number option.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <param name="value">The number when it was given and valid.</param>
    /// <param name="problem">What is wrong with it, when it is not a whole number.</param>
    /// <returns><see langword="false"/> when it was given but is not a whole number; <see langword="true"/> otherwise (check whether a value was given through <paramref name="value"/>).</returns>
    public bool TryGetNumber(string option, out int? value, out string? problem)
    {
        value = null;
        problem = null;
        if (!_values.TryGetValue(option, out var text))
        {
            return true;
        }

        if (int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number))
        {
            value = number;
            return true;
        }

        problem = $"{option} needs a whole number, not '{text}'.";
        return false;
    }

    /// <summary>Reads a whole-number option that must lie in a range, with a default for when it is not given.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <param name="least">The smallest accepted value.</param>
    /// <param name="most">The largest accepted value.</param>
    /// <param name="fallback">The value when the option is not given.</param>
    /// <param name="number">The value, or <paramref name="fallback"/>.</param>
    /// <param name="problem">What is wrong when it is not a whole number or is out of range.</param>
    /// <returns><see langword="true"/> when the option is absent or valid.</returns>
    public bool TryGetBoundedNumber(string option, int least, int most, int fallback, out int number, out string? problem)
    {
        number = fallback;
        if (!TryGetNumber(option, out var given, out problem))
        {
            return false;
        }

        if (given is { } value)
        {
            if (value < least || value > most)
            {
                problem = $"{option} must be between {least} and {most}.";
                return false;
            }

            number = value;
        }

        return true;
    }

    /// <summary>Splits arguments against a declaration of the options.</summary>
    /// <param name="args">The arguments after the subcommand's name.</param>
    /// <param name="valueOptions">The options that take a value.</param>
    /// <param name="flagOptions">The options that stand alone.</param>
    /// <param name="parsed">The split arguments when they are understood.</param>
    /// <param name="problem">What is wrong when they are not: an unknown option, a missing value, or an option given twice.</param>
    /// <returns><see langword="true"/> when the arguments are understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static bool TryParse(IReadOnlyList<string> args, IReadOnlyCollection<string> valueOptions, IReadOnlyCollection<string> flagOptions, out SubcommandArguments parsed, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(valueOptions);
        ArgumentNullException.ThrowIfNull(flagOptions);

        parsed = new SubcommandArguments();
        problem = null;
        for (var index = 0; index < args.Count; index++)
        {
            var arg = args[index];
            if (valueOptions.Contains(arg))
            {
                if (index + 1 >= args.Count)
                {
                    problem = $"{arg} needs a value.";
                    return false;
                }

                if (!parsed._values.TryAdd(arg, args[++index]))
                {
                    problem = $"{arg} was given twice.";
                    return false;
                }
            }
            else if (flagOptions.Contains(arg))
            {
                parsed._flags.Add(arg);
            }
            else if (arg.Length > 1 && arg.StartsWith('-'))
            {
                problem = $"Unknown argument '{arg}'.";
                return false;
            }
            else
            {
                parsed.Positionals.Add(arg);
            }
        }

        return true;
    }
}
