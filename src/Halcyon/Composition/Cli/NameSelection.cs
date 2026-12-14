using System.Globalization;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli.Options;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli;

/// <summary>
/// Reads the name-shaping options (<c>--unique</c>, <c>--only</c>, <c>--exclude</c>, <c>--rename</c>, <c>--min-length</c>,
/// <c>--max-length</c>, <c>--contains</c>, <c>--starts-with</c>, <c>--ends-with</c>, <c>--order</c>, <c>--shuffle</c>, <c>--skip</c>,
/// <c>--every</c>, <c>--limit</c>, <c>--tail</c>, <c>--last-names</c>, <c>--first-names</c>, <c>--initials</c>, <c>--truncate</c> and
/// <c>--title</c>, in that order) into the domain's steps and runs them.
/// </summary>
/// <remarks>
/// This class only parses and validates what the user typed: counts, comma lists, pairs and seeds. What each step does to the
/// names is the domain's business (<see cref="NameSteps"/>), and the chain that runs them is <see cref="NamePipeline"/>.
/// A new name-shaping option is one reader here and one step there.
/// </remarks>
internal static class NameSelection
{
    /// <summary>What the pipeline produced: the names to greet, or the first problem.</summary>
    /// <param name="Names">The names to greet; the input names when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    internal readonly record struct Selected(IReadOnlyList<string> Names, string? Problem);

    /// <summary>Reads one option's value into a step.</summary>
    /// <param name="Option">The option; the reader runs only when the user gave it.</param>
    /// <param name="Read">Turns the option's value (empty for a flag) into a step or a problem.</param>
    private sealed record Reader(string Option, Func<string, (INameStep? Step, string? Problem)> Read);

    /// <summary>Makes a reader of a flag, which takes no value.</summary>
    private static Reader Flag(string option, Func<string, INameStep> step) => new(option, _ => (step(option), null));

    /// <summary>Makes a reader of an option whose value is a whole number from 1 to <see cref="CommandLine.MostNames"/>.</summary>
    private static Reader Count(string option, Func<string, int, INameStep> step) =>
        new(option, text => TryCount(text, out var count) ? (step(option, count), null) : (null, CountProblem(option, text)));

    /// <summary>Makes a reader of an option whose value is a comma-separated list of names.</summary>
    private static Reader List(string option, Func<string, IReadOnlyList<string>, INameStep> step) =>
        new(option, text => NameList.TrySplit(text, out var listed) ? (step(option, listed), null) : (null, $"{option} has an empty name in its list."));

    /// <summary>Makes a reader of an option whose value is text.</summary>
    private static Reader Text(string option, Func<string, string, INameStep> step) => new(option, text => (step(option, text), null));

    /// <summary>The readers, in the order their steps run.</summary>
    private static readonly Reader[] Readers =
    [
        Flag(CommandLine.TidyOption, NameSteps.Tidied),
        Flag(CommandLine.UniqueOption, NameSteps.Unique),
        List(CommandLine.OnlyOption, NameSteps.Only),
        List(CommandLine.ExcludeOption, NameSteps.Exclude),
        new(CommandLine.RenameOption, ReadRename),
        Flag(CommandLine.UnaccentOption, NameSteps.Unaccented),
        Flag(CommandLine.AsciiOnlyOption, NameSteps.AsciiOnly),
        Count(CommandLine.MinLengthOption, NameSteps.MinLength),
        Count(CommandLine.MaxLengthOption, NameSteps.MaxLength),
        Count(CommandLine.MinWordsOption, NameSteps.MinWords),
        Count(CommandLine.MaxWordsOption, NameSteps.MaxWords),
        Text(CommandLine.ContainsOption, NameSteps.Containing),
        Text(CommandLine.NotContainsOption, NameSteps.NotContaining),
        Text(CommandLine.StartsWithOption, NameSteps.StartingWith),
        Text(CommandLine.NotStartsWithOption, NameSteps.NotStartingWith),
        Text(CommandLine.InitialInOption, NameSteps.InitialIn),
        Text(CommandLine.EndsWithOption, NameSteps.EndingWith),
        Text(CommandLine.NotEndsWithOption, NameSteps.NotEndingWith),
        new(CommandLine.OrderOption, ReadOrder),
        new(CommandLine.ShuffleOption, ReadShuffle),
        List(CommandLine.PrioritiseOption, NameSteps.Prioritised),
        Count(CommandLine.SkipOption, NameSteps.Skip),
        Count(CommandLine.SkipLastOption, NameSteps.SkipLast),
        Count(CommandLine.EveryOption, NameSteps.Every),
        Count(CommandLine.LimitOption, NameSteps.First),
        Count(CommandLine.TailOption, NameSteps.Last),
        Flag(CommandLine.SurnameFirstOption, NameSteps.SurnameFirst),
        Flag(CommandLine.ReverseWordsOption, NameSteps.ReversedWords),
        Flag(CommandLine.LastNamesOption, NameSteps.LastWords),
        Flag(CommandLine.FirstNamesOption, NameSteps.FirstWords),
        Flag(CommandLine.InitialsOption, NameSteps.Initials),
        Count(CommandLine.TruncateOption, NameSteps.Truncating),
        Text(CommandLine.TitleOption, NameSteps.Titled),
    ];

    /// <summary>What marks a name that <c>--truncate</c> cut short.</summary>
    public const string Ellipsis = NameSteps.Ellipsis;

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
            return new Selected(names, $"{CommandLine.FirstNamesOption} and {CommandLine.LastNamesOption} cannot be used together.");
        }

        if (values.ContainsKey(CommandLine.SurnameFirstOption) && values.ContainsKey(CommandLine.ReverseWordsOption))
        {
            return new Selected(names, $"{CommandLine.SurnameFirstOption} and {CommandLine.ReverseWordsOption} cannot be used together.");
        }

        var steps = new List<INameStep>();
        foreach (var reader in Readers)
        {
            if (!values.TryGetValue(reader.Option, out var value))
            {
                continue;
            }

            var (step, problem) = reader.Read(value);
            if (problem is not null)
            {
                return new Selected(names, problem);
            }

            steps.Add(step!);
        }

        var outcome = new NamePipeline(steps).Run(names);
        return outcome.EmptiedBy is { } label
            ? new Selected(names, $"{label} leaves no one to greet.")
            : new Selected(outcome.Names, null);
    }

    /// <summary>Reads <c>--rename</c>.</summary>
    private static (INameStep?, string?) ReadRename(string value) =>
        PairList.TryRead(value, CommandLine.RenameOption, "old=new", out var pairs, out var problem)
            ? (NameSteps.Rename(CommandLine.RenameOption, pairs.Select(pair => (pair.Left, pair.Right))), null)
            : (null, problem);

    /// <summary>Reads <c>--order</c>.</summary>
    private static (INameStep?, string?) ReadOrder(string value) =>
        GreetingOrders.TryFind(value, out var arrange)
            ? (NameSteps.Ordered(CommandLine.OrderOption, arrange), null)
            : (null, $"Unknown order '{value}'. Choose one of: {string.Join(", ", GreetingOrders.Names)}.");

    /// <summary>Reads <c>--shuffle</c>.</summary>
    private static (INameStep?, string?) ReadShuffle(string value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seed)
            ? (NameSteps.Shuffle(CommandLine.ShuffleOption, seed), null)
            : (null, $"{CommandLine.ShuffleOption} needs a whole number from 0 to {int.MaxValue}, not '{value}'.");

    /// <summary>Reads a whole number from 1 to <see cref="CommandLine.MostNames"/>.</summary>
    private static bool TryCount(string text, out int count) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out count) && count is >= 1 and <= CommandLine.MostNames;

    /// <summary>Words the problem with a count option's value.</summary>
    private static string CountProblem(string option, string text) =>
        $"{option} needs a whole number from 1 to {CommandLine.MostNames}, not '{text}'.";
}
