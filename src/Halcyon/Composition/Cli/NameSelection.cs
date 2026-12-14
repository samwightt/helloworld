using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli;

/// <summary>
/// The pipeline that narrows the names a user typed down to the names to greet:
/// <c>--unique</c>, then <c>--only</c>, <c>--exclude</c>, <c>--rename</c>, <c>--min-length</c>, <c>--max-length</c>, <c>--contains</c>, <c>--starts-with</c>, <c>--ends-with</c>, <c>--order</c>, <c>--shuffle</c>, <c>--skip</c>, <c>--every</c>, <c>--limit</c>, <c>--tail</c>, <c>--first-names</c> or <c>--last-names</c>, <c>--initials</c> <c>--truncate</c> and last <c>--title</c>, in that order.
/// </summary>
/// <remarks>
/// Kept apart from <see cref="CommandLine"/> so each new name-shaping option adds a step here, not to the parser.
/// The steps are a table (<c>Steps</c>) walked in order, each a link of a chain that receives the names the previous
/// link produced, so a new option is one entry in the list instead of another <c>if</c> block in a long method.
/// </remarks>
internal static class NameSelection
{
    /// <summary>What the pipeline produced: the names to greet, or the first problem.</summary>
    /// <param name="Names">The names to greet; the input names when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    internal readonly record struct Selected(IReadOnlyList<string> Names, string? Problem);

    /// <summary>
    /// One link of the chain: the option that switches it on and what it does to the names.
    /// </summary>
    /// <param name="Option">The option, such as <c>--only</c>; the step runs only when the user gave it.</param>
    /// <param name="Run">Applies the step given the option's value (empty for a flag) and the names so far.</param>
    private sealed record Step(string Option, Func<string, IReadOnlyList<string>, Selected> Run);

    /// <summary>Makes a step that cannot fail and only reshapes the names.</summary>
    /// <param name="option">The option that switches the step on.</param>
    /// <param name="reshape">Turns the names so far into the names after the step, given the option's value.</param>
    /// <returns>The step.</returns>
    private static Step Reshaping(string option, Func<string, IReadOnlyList<string>, IReadOnlyList<string>> reshape) =>
        new(option, (value, names) => new Selected(reshape(value, names), null));

    /// <summary>Makes a step that reads a whole-number count from its value.</summary>
    /// <param name="option">The option that switches the step on.</param>
    /// <param name="run">Applies the step given the count and the names so far.</param>
    /// <returns>The step, which reports a bad count in the usual words.</returns>
    private static Step Counting(string option, Func<int, IReadOnlyList<string>, Selected> run) =>
        new(option, (value, names) => TryCount(value, out var count) ? run(count, names) : Failed(names, CountProblem(option, value)));

    /// <summary>Makes a step that reads a comma-separated list of names from its value and filters the names by it.</summary>
    /// <param name="option">The option that switches the step on.</param>
    /// <param name="stays">Whether a name stays, given the listed names.</param>
    /// <returns>The step, which refuses an empty entry and an empty result.</returns>
    private static Step Listing(string option, Func<IReadOnlyList<string>, string, bool> stays) =>
        new(option, (value, names) =>
            NameList.TrySplit(value, out var listed)
                ? KeepMatching(names, option, name => stays(listed, name))
                : Failed(names, $"{option} has an empty name in its list."));

    /// <summary>The steps, in the order they run: each is a link of a chain that passes its names to the next.</summary>
    private static readonly Step[] Steps =
    [
        Reshaping(CommandLine.UniqueOption, (_, names) => names.DistinctBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray()),
        Listing(CommandLine.OnlyOption, (listed, name) => listed.Contains(name, StringComparer.OrdinalIgnoreCase)),
        Listing(CommandLine.ExcludeOption, (listed, name) => !listed.Contains(name, StringComparer.OrdinalIgnoreCase)),
        new(CommandLine.RenameOption, Rename),
        Counting(CommandLine.MinLengthOption, (shortest, names) => KeepMatching(names, CommandLine.MinLengthOption, name => name.Length >= shortest)),
        Counting(CommandLine.MaxLengthOption, (longest, names) => KeepMatching(names, CommandLine.MaxLengthOption, name => name.Length <= longest)),
        new(CommandLine.ContainsOption, (part, names) => KeepMatching(names, CommandLine.ContainsOption, name => name.Contains(part, StringComparison.OrdinalIgnoreCase))),
        new(CommandLine.StartsWithOption, (prefix, names) => KeepMatching(names, CommandLine.StartsWithOption, name => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))),
        new(CommandLine.EndsWithOption, (suffix, names) => KeepMatching(names, CommandLine.EndsWithOption, name => name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))),
        new(CommandLine.OrderOption, (orderName, names) =>
            GreetingOrders.TryFind(orderName, out var arrange)
                ? new Selected(arrange(names), null)
                : Failed(names, $"Unknown order '{orderName}'. Choose one of: {string.Join(", ", GreetingOrders.Names)}.")),
        new(CommandLine.ShuffleOption, Shuffle),
        Counting(CommandLine.SkipOption, (skip, names) => KeepMatching(names.Skip(skip).ToArray(), CommandLine.SkipOption, _ => true)),
        Counting(CommandLine.EveryOption, (step, names) => new Selected(names.Where((_, index) => index % step == 0).ToArray(), null)),
        Counting(CommandLine.LimitOption, (keep, names) => new Selected(names.Take(keep).ToArray(), null)),
        Counting(CommandLine.TailOption, (keep, names) => new Selected(names.TakeLast(keep).ToArray(), null)),
        Reshaping(CommandLine.LastNamesOption, (_, names) => names.Select(LastName).ToArray()),
        Reshaping(CommandLine.FirstNamesOption, (_, names) => names.Select(FirstName).ToArray()),
        Reshaping(CommandLine.InitialsOption, (_, names) => names.Select(Initials).ToArray()),
        Counting(CommandLine.TruncateOption, (longest, names) => new Selected(names.Select(name => name.Length > longest ? name[..longest] + Ellipsis : name).ToArray(), null)),
        Reshaping(CommandLine.TitleOption, (title, names) => names.Select(name => title + " " + name).ToArray()),
    ];

    /// <summary>Runs every name-shaping option the user gave over the names.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="names">The names as typed (or the default recipient).</param>
    /// <returns>The names to greet, or what was wrong with an option.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static Selected Apply(IReadOnlyDictionary<string, string> values, IReadOnlyList<string> names)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(names);

        if (values.ContainsKey(CommandLine.FirstNamesOption) && values.ContainsKey(CommandLine.LastNamesOption))
        {
            return Failed(names, $"{CommandLine.FirstNamesOption} and {CommandLine.LastNamesOption} cannot be used together.");
        }

        foreach (var step in Steps)
        {
            if (!values.TryGetValue(step.Option, out var value))
            {
                continue;
            }

            var result = step.Run(value, names);
            if (result.Problem is not null)
            {
                return result;
            }

            names = result.Names;
        }

        return new Selected(names, null);
    }

    /// <summary>Swaps names for others according to <c>old=new</c> pairs.</summary>
    /// <param name="pairs">The option's value: comma-separated <c>old=new</c> pairs.</param>
    /// <param name="names">The names so far.</param>
    /// <returns>The names with every name equal (ignoring case) to an <c>old</c> replaced by its <c>new</c>; a problem when a pair is not <c>old=new</c> with text on both sides.</returns>
    private static Selected Rename(string pairs, IReadOnlyList<string> names)
    {
        var swaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in pairs.Split(NameList.Separator))
        {
            var parts = pair.Split('=');
            if (parts.Length != 2 || parts[0].Trim().Length == 0 || parts[1].Trim().Length == 0)
            {
                return Failed(names, $"{CommandLine.RenameOption} needs comma-separated old=new pairs, not '{pair.Trim()}'.");
            }

            swaps[parts[0].Trim()] = parts[1].Trim();
        }

        return new Selected(names.Select(name => swaps.TryGetValue(name, out var swapped) ? swapped : name).ToArray(), null);
    }

    /// <summary>Puts the names in a random-looking order that a seed fixes.</summary>
    /// <param name="seedText">The option's value: a whole number from 0 to <see cref="int.MaxValue"/>.</param>
    /// <param name="names">The names so far.</param>
    /// <returns>The names shuffled with a Fisher-Yates shuffle driven by the seed, so the same seed and names always give the same order; a problem when the seed is not a whole number.</returns>
    private static Selected Shuffle(string seedText, IReadOnlyList<string> names)
    {
        if (!int.TryParse(seedText, NumberStyles.None, CultureInfo.InvariantCulture, out var seed))
        {
            return Failed(names, $"{CommandLine.ShuffleOption} needs a whole number from 0 to {int.MaxValue}, not '{seedText}'.");
        }

        var random = new Random(seed);
        var shuffled = names.ToArray();
        for (var i = shuffled.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        return new Selected(shuffled, null);
    }

    /// <summary>Keeps the names a text test accepts.</summary>
    /// <param name="names">The names so far.</param>
    /// <param name="option">The option, named in the problem.</param>
    /// <param name="test">Whether a name stays.</param>
    /// <returns>The names that pass, or a problem when nobody does.</returns>
    private static Selected KeepMatching(IReadOnlyList<string> names, string option, Func<string, bool> test)
    {
        var passed = names.Where(test).ToArray();
        return passed.Length == 0 ? Failed(names, $"{option} leaves no one to greet.") : new Selected(passed, null);
    }

    /// <summary>Reduces a name to its last word: <c>Ada Lovelace</c> becomes <c>Lovelace</c>.</summary>
    /// <param name="name">The name; words are separated by spaces.</param>
    /// <returns>The text after the last space; the name as it is when it has no space or ends with one.</returns>
    private static string LastName(string name)
    {
        var space = name.LastIndexOf(' ');
        return space < 0 || space == name.Length - 1 ? name : name[(space + 1)..];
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
