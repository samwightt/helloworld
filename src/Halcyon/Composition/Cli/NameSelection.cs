using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli;

/// <summary>
/// The pipeline that narrows the names a user typed down to the names to greet:
/// <c>--unique</c>, then <c>--only</c>, <c>--exclude</c>, <c>--min-length</c>, <c>--max-length</c>, <c>--order</c>, <c>--skip</c>, <c>--every</c>, <c>--limit</c>, <c>--first-names</c>, <c>--initials</c> and last <c>--truncate</c>, in that order.
/// </summary>
/// <remarks>Kept apart from <see cref="CommandLine"/> so each new name-shaping option adds a step here, not to the parser.</remarks>
internal static class NameSelection
{
    /// <summary>What the pipeline produced: the names to greet, or the first problem.</summary>
    /// <param name="Names">The names to greet; the input names when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    internal readonly record struct Selected(IReadOnlyList<string> Names, string? Problem);

    /// <summary>Runs every name-shaping option the user gave over the names.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="names">The names as typed (or the default recipient).</param>
    /// <returns>The names to greet, or what was wrong with an option.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static Selected Apply(IReadOnlyDictionary<string, string> values, IReadOnlyList<string> names)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(names);

        if (values.ContainsKey(CommandLine.UniqueOption))
        {
            names = names.DistinctBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        if (values.TryGetValue(CommandLine.OnlyOption, out var kept))
        {
            if (!NameList.TrySplit(kept, out var wanted))
            {
                return Failed(names, $"{CommandLine.OnlyOption} has an empty name in its list.");
            }

            names = names.Where(name => wanted.Contains(name, StringComparer.OrdinalIgnoreCase)).ToArray();
            if (names.Count == 0)
            {
                return Failed(names, $"{CommandLine.OnlyOption} leaves no one to greet.");
            }
        }

        if (values.TryGetValue(CommandLine.ExcludeOption, out var excluded))
        {
            if (!NameList.TrySplit(excluded, out var left))
            {
                return Failed(names, $"{CommandLine.ExcludeOption} has an empty name in its list.");
            }

            names = names.Where(name => !left.Contains(name, StringComparer.OrdinalIgnoreCase)).ToArray();
            if (names.Count == 0)
            {
                return Failed(names, $"{CommandLine.ExcludeOption} leaves no one to greet.");
            }
        }

        if (values.TryGetValue(CommandLine.MinLengthOption, out var minText))
        {
            if (!TryCount(minText, out var shortest))
            {
                return Failed(names, CountProblem(CommandLine.MinLengthOption, minText));
            }

            names = names.Where(name => name.Length >= shortest).ToArray();
            if (names.Count == 0)
            {
                return Failed(names, $"{CommandLine.MinLengthOption} leaves no one to greet.");
            }
        }

        if (values.TryGetValue(CommandLine.MaxLengthOption, out var maxText))
        {
            if (!TryCount(maxText, out var longestAllowed))
            {
                return Failed(names, CountProblem(CommandLine.MaxLengthOption, maxText));
            }

            names = names.Where(name => name.Length <= longestAllowed).ToArray();
            if (names.Count == 0)
            {
                return Failed(names, $"{CommandLine.MaxLengthOption} leaves no one to greet.");
            }
        }

        if (values.TryGetValue(CommandLine.OrderOption, out var orderName))
        {
            if (!GreetingOrders.TryFind(orderName, out var arrange))
            {
                return Failed(names, $"Unknown order '{orderName}'. Choose one of: {string.Join(", ", GreetingOrders.Names)}.");
            }

            names = arrange(names);
        }

        if (values.TryGetValue(CommandLine.SkipOption, out var skipText))
        {
            if (!TryCount(skipText, out var skip))
            {
                return Failed(names, CountProblem(CommandLine.SkipOption, skipText));
            }

            names = names.Skip(skip).ToArray();
            if (names.Count == 0)
            {
                return Failed(names, $"{CommandLine.SkipOption} leaves no one to greet.");
            }
        }

        if (values.TryGetValue(CommandLine.EveryOption, out var everyText))
        {
            if (!TryCount(everyText, out var step))
            {
                return Failed(names, CountProblem(CommandLine.EveryOption, everyText));
            }

            names = names.Where((_, index) => index % step == 0).ToArray();
        }

        if (values.TryGetValue(CommandLine.LimitOption, out var limitText))
        {
            if (!TryCount(limitText, out var keep))
            {
                return Failed(names, CountProblem(CommandLine.LimitOption, limitText));
            }

            names = names.Take(keep).ToArray();
        }

        if (values.ContainsKey(CommandLine.FirstNamesOption))
        {
            names = names.Select(FirstName).ToArray();
        }

        if (values.ContainsKey(CommandLine.InitialsOption))
        {
            names = names.Select(Initials).ToArray();
        }

        if (values.TryGetValue(CommandLine.TruncateOption, out var truncateText))
        {
            if (!TryCount(truncateText, out var longest))
            {
                return Failed(names, CountProblem(CommandLine.TruncateOption, truncateText));
            }

            names = names.Select(name => name.Length > longest ? name[..longest] + Ellipsis : name).ToArray();
        }

        return new Selected(names, null);
    }

    /// <summary>Reduces a name to its first word: <c>Ada Lovelace</c> becomes <c>Ada</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The text before the first space; the name as it is when it has no space or starts with one.</returns>
    private static string FirstName(string name)
    {
        var space = name.IndexOf(' ');
        return space <= 0 ? name : name[..space];
    }

    /// <summary>Reduces a name to its initials: <c>Ada Lovelace</c> becomes <c>A.L.</c>.</summary>
    /// <param name="name">The name; its parts are the pieces between spaces and hyphens.</param>
    /// <returns>The first letter of each part, upper-cased, each followed by a full stop; the name as it is when no part starts with a letter.</returns>
    private static string Initials(string name)
    {
        var initials = name
            .Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries)
            .Where(part => char.IsLetter(part[0]))
            .Select(part => char.ToUpperInvariant(part[0]) + ".");
        var text = string.Concat(initials);
        return text.Length == 0 ? name : text;
    }

    /// <summary>What marks a name that <c>--truncate</c> cut short.</summary>
    public const string Ellipsis = "...";

    /// <summary>Reads a whole number from 1 to <see cref="CommandLine.MostNames"/>.</summary>
    private static bool TryCount(string text, out int count) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out count) && count is >= 1 and <= CommandLine.MostNames;

    /// <summary>Words the problem with a count option's value.</summary>
    private static string CountProblem(string option, string text) =>
        $"{option} needs a whole number from 1 to {CommandLine.MostNames}, not '{text}'.";

    /// <summary>Builds a failed result.</summary>
    private static Selected Failed(IReadOnlyList<string> names, string problem) => new(names, problem);
}
