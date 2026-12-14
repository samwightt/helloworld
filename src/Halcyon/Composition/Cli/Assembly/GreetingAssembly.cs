using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli.Options;
using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>Reads every option that decides what is said and to whom (names and how they are shaped, grouping, opening words and per-person overrides) and hands the choices to the domain's <see cref="GreetingRoster"/>.</summary>
internal static class GreetingAssembly
{
    /// <summary>Reads the greeting options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="greetings">What is said, in order; at least one greeting.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every option is valid and consistent with the others.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out IReadOnlyList<Greeting> greetings, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        greetings = [];
        if (!CaseOptions.TryRead(values, out var cases, out problem)
            || !TryReadNames(values, out var names, out problem)
            || !TryReadGrouping(values, names.Count, out var grouping, out problem)
            || !TryReadOpening(values, cases, out var opener, out problem)
            || !PrintableTextOptions.TryRead(values, [CommandLine.ConjunctionOption], out problem)
            || !PerPersonAssembly.TryReadCasing(values, cases, grouping, out var casing, out problem)
            || !PerPersonAssembly.TryReadTitles(values, grouping, out var titles, out problem)
            || !PerPersonAssembly.TryReadTitleCycle(values, grouping, out var titleCycle, out problem))
        {
            return false;
        }

        var roster = GreetingRoster.Of(names, grouping, ConjunctionFor(values), values.ContainsKey(CommandLine.OxfordCommaOption), casing, cases.Whole, titles, titleCycle);
        if (roster.AbsentFromCasing() is { } absent)
        {
            problem = $"{CommandLine.CaseForOption} names '{absent}', who is not being greeted.";
            return false;
        }

        if (roster.AbsentFromTitles() is { } untitled)
        {
            problem = $"{CommandLine.TitleForOption} names '{untitled}', who is not being greeted.";
            return false;
        }

        if (!PerPersonAssembly.TryReadOwnSalutations(values, cases, grouping, roster, opener, out var own, out problem))
        {
            return false;
        }

        if (!PerPersonAssembly.TryReadCycle(values, cases, grouping, out var cycle, out problem))
        {
            return false;
        }

        if (!WholeNumberOption.TryRead(values, CommandLine.EchoOption, 1, CommandLine.MostEcho, out var echo, out problem))
        {
            return false;
        }

        if (!PerPersonAssembly.TryReadEchoes(values, grouping, roster, out var echoFor, out problem))
        {
            return false;
        }

        if (!PerPersonAssembly.TryReadEchoCycle(values, grouping, out var echoCycle, out problem))
        {
            return false;
        }

        greetings = roster.Greet(new SalutationPlan(opener, own, cycle), echo ?? 1, echoFor, echoCycle);
        return true;
    }

    /// <summary>Reads the names and runs the filters, orderings and reshapers over them.</summary>
    private static bool TryReadNames(IReadOnlyDictionary<string, string> values, out IReadOnlyList<string> names, out string? problem)
    {
        problem = null;
        names = [Recipient.World.ToString()];
        if (values.TryGetValue(CommandLine.NameOption, out var typed) && !NameList.TrySplit(typed, out names))
        {
            problem = $"{CommandLine.NameOption} has an empty name in its list.";
            return false;
        }

        var selected = NameSelection.Apply(values, names);
        if (selected.Problem is not null)
        {
            problem = selected.Problem;
            return false;
        }

        names = selected.Names;
        return true;
    }

    /// <summary>Reads <c>--group</c> and <c>--per-line</c> into one grouping.</summary>
    private static bool TryReadGrouping(IReadOnlyDictionary<string, string> values, int nameCount, out NameGrouping grouping, out string? problem)
    {
        problem = null;
        GreetingGroupings.TryFind(NameGrouping.TogetherName, out grouping);
        if (values.TryGetValue(CommandLine.GroupOption, out var typed) && !GreetingGroupings.TryFind(typed, out grouping!))
        {
            problem = $"Unknown group '{typed}'. Choose one of: {string.Join(", ", GreetingGroupings.Names)}.";
            return false;
        }

        if (!values.ContainsKey(CommandLine.PerLineOption))
        {
            return true;
        }

        if (!grouping.IsTogether)
        {
            problem = $"{CommandLine.PerLineOption} already says how many names share a line; leave out {CommandLine.GroupOption} {grouping.Name}.";
            return false;
        }

        if (!WholeNumberOption.TryRead(values, CommandLine.PerLineOption, 1, CommandLine.MostNames, out var perLine, out problem))
        {
            return false;
        }

        grouping = NameGrouping.PerLine(perLine ?? nameCount);
        return true;
    }

    /// <summary>Reads the opening words: <c>--salutation</c> over <c>--on</c> over <c>--at</c>/<c>--time-of-day</c> over <c>--language</c>, written in the chosen case.</summary>
    private static bool TryReadOpening(IReadOnlyDictionary<string, string> values, CaseRules cases, out Salutation opener, out string? problem)
    {
        opener = Salutation.Hello;
        var opening = Salutation.Hello.ToString();
        if (values.TryGetValue(CommandLine.LanguageOption, out var language) && !Languages.TryFind(language, out opening!))
        {
            problem = $"Unknown language '{language}'. Choose one of: {string.Join(", ", Languages.Names)}.";
            return false;
        }

        if (!DayPartOptions.TryRead(values, out var dayWords, out problem))
        {
            return false;
        }

        string? dayOfWeek = null;
        if (values.TryGetValue(CommandLine.OnOption, out var day) && !Weekdays.TryFind(day, language, out dayOfWeek))
        {
            problem = $"Unknown day '{day}'. Choose one of: {string.Join(", ", Weekdays.Names)}, a date (yyyy-MM-dd), auto.";
            return false;
        }

        opener = new Salutation(cases.Opening(values.TryGetValue(CommandLine.SalutationOption, out var chosen) ? chosen : dayOfWeek ?? dayWords ?? opening));
        return true;
    }


    /// <summary>Picks the word that joins the last two names: <c>--conjunction</c>, else the word for "and" in the <c>--language</c>, else "and".</summary>
    private static string ConjunctionFor(IReadOnlyDictionary<string, string> values)
    {
        if (values.TryGetValue(CommandLine.ConjunctionOption, out var chosen))
        {
            return chosen;
        }

        return values.TryGetValue(CommandLine.LanguageOption, out var language) && Languages.TryFindConjunction(language, out var word)
            ? word
            : NamePhrasing.DefaultConjunction;
    }
}
