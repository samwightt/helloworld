namespace Halcyon.Composition.Subcommands;

/// <summary>
/// The arguments of a subcommand, split into options with values (<c>--seed 7</c>), flags (<c>--verbose</c>) and plain
/// arguments, each checked against what the subcommand declares. Knows nothing about what any option means.
/// </summary>
internal sealed class SubcommandArguments
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<string>> _repeated = new(StringComparer.Ordinal);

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

    /// <summary>Reads every value of an option that may be given several times.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <returns>The values in the order given; empty when the option was not given.</returns>
    public IReadOnlyList<string> GetAll(string option) => _repeated.TryGetValue(option, out var values) ? values : [];

    /// <summary>Reads an option given several times as <c>name=value</c> pairs; a later pair with the same name wins.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <param name="shape">How the pair is written, for the message (such as <c>label=word</c>).</param>
    /// <param name="pairs">The pairs when all are well formed.</param>
    /// <param name="problem">What is wrong when one is not: it has no name, no value or no equals sign.</param>
    /// <returns><see langword="true"/> when every pair is well formed.</returns>
    public bool TryGetAssignments(string option, string shape, out Dictionary<string, string> pairs, out string? problem)
    {
        pairs = new Dictionary<string, string>(StringComparer.Ordinal);
        problem = null;
        foreach (var pair in GetAll(option))
        {
            var equals = pair.IndexOf('=');
            if (equals <= 0 || equals == pair.Length - 1)
            {
                problem = $"{option} needs {shape}, not '{pair}'.";
                return false;
            }

            pairs[pair[..equals]] = pair[(equals + 1)..];
        }

        return true;
    }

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

    /// <summary>Reads a decimal-number option that must lie in a range, with a default for when it is not given.</summary>
    /// <param name="option">The option, with its dashes.</param>
    /// <param name="least">The smallest accepted value.</param>
    /// <param name="most">The largest accepted value.</param>
    /// <param name="fallback">The value when the option is not given.</param>
    /// <param name="number">The value, or <paramref name="fallback"/>.</param>
    /// <param name="problem">What is wrong when it is not a finite number (written with a dot, such as <c>-0.75</c>) or is out of range.</param>
    /// <returns><see langword="true"/> when the option is absent or valid.</returns>
    public bool TryGetBoundedDouble(string option, double least, double most, double fallback, out double number, out string? problem)
    {
        number = fallback;
        problem = null;
        if (!_values.TryGetValue(option, out var text))
        {
            return true;
        }

        if (!double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsed) || !double.IsFinite(parsed))
        {
            problem = $"{option} needs a number, not '{text}'.";
            return false;
        }

        if (parsed < least || parsed > most)
        {
            problem = $"{option} must be between {least.ToString(System.Globalization.CultureInfo.InvariantCulture)} and {most.ToString(System.Globalization.CultureInfo.InvariantCulture)}.";
            return false;
        }

        number = parsed;
        return true;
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

    /// <summary>Reads a random seed, choosing a fresh one when the option is absent so that runs differ unless the user pins them.</summary>
    /// <param name="option">The option name.</param>
    /// <param name="seed">The seed given, or a random one.</param>
    /// <param name="problem">What is wrong when the value is not a whole number.</param>
    /// <returns><see langword="true"/> when the option is absent or valid.</returns>
    public bool TryGetSeed(string option, out int seed, out string? problem) =>
        TryGetBoundedNumber(option, int.MinValue, int.MaxValue, Random.Shared.Next(), out seed, out problem);

    /// <summary>Splits arguments against a declaration of the options.</summary>
    /// <param name="args">The arguments after the subcommand's name.</param>
    /// <param name="valueOptions">The options that take a value.</param>
    /// <param name="flagOptions">The options that stand alone.</param>
    /// <param name="parsed">The split arguments when they are understood.</param>
    /// <param name="problem">What is wrong when they are not: an unknown option, a missing value, or an option given twice.</param>
    /// <returns><see langword="true"/> when the arguments are understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static bool TryParse(IReadOnlyList<string> args, IReadOnlyCollection<string> valueOptions, IReadOnlyCollection<string> flagOptions, out SubcommandArguments parsed, out string? problem) =>
        TryParse(args, valueOptions, flagOptions, [], out parsed, out problem);

    /// <summary>Splits a subcommand's arguments like the shorter overload, and also accepts options that may be given several times.</summary>
    /// <param name="args">The arguments after the subcommand's name.</param>
    /// <param name="valueOptions">The options that take a value, once.</param>
    /// <param name="flagOptions">The options that stand alone.</param>
    /// <param name="repeatableOptions">The options that take a value and may be given any number of times (read them with <see cref="GetAll"/>).</param>
    /// <param name="parsed">The split arguments when they are understood.</param>
    /// <param name="problem">What is wrong when they are not: an unknown option, a missing value, or a once-only option given twice.</param>
    /// <returns><see langword="true"/> when the arguments are understood.</returns>
    /// <remarks>A bare <c>--</c> ends option parsing: every argument after it is a positional, even when it starts with a dash (such as <c>-5</c>).</remarks>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static bool TryParse(IReadOnlyList<string> args, IReadOnlyCollection<string> valueOptions, IReadOnlyCollection<string> flagOptions, IReadOnlyCollection<string> repeatableOptions, out SubcommandArguments parsed, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(repeatableOptions);
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(valueOptions);
        ArgumentNullException.ThrowIfNull(flagOptions);

        parsed = new SubcommandArguments();
        problem = null;
        var optionsEnded = false;
        for (var index = 0; index < args.Count; index++)
        {
            var arg = args[index];
            if (optionsEnded)
            {
                parsed.Positionals.Add(arg);
            }
            else if (arg == "--")
            {
                optionsEnded = true;
            }
            else if (repeatableOptions.Contains(arg))
            {
                if (index + 1 >= args.Count)
                {
                    problem = $"{arg} needs a value.";
                    return false;
                }

                if (!parsed._repeated.TryGetValue(arg, out var values))
                {
                    parsed._repeated[arg] = values = [];
                }

                values.Add(args[++index]);
            }
            else if (valueOptions.Contains(arg))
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
