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
            || !TryReadCasing(values, cases, grouping, out var casing, out problem))
        {
            return false;
        }

        var roster = GreetingRoster.Of(names, grouping, values.GetValueOrDefault(CommandLine.ConjunctionOption) ?? NamePhrasing.DefaultConjunction, values.ContainsKey(CommandLine.OxfordCommaOption), casing, cases.Whole);
        if (roster.AbsentFromCasing() is { } absent)
        {
            problem = $"{CommandLine.CaseForOption} names '{absent}', who is not being greeted.";
            return false;
        }

        if (!TryReadOwnSalutations(values, cases, grouping, roster, opener, out var own, out problem))
        {
            return false;
        }

        if (!TryReadCycle(values, cases, grouping, out var cycle, out problem))
        {
            return false;
        }

        if (!WholeNumberOption.TryRead(values, CommandLine.EchoOption, 1, CommandLine.MostEcho, out var echo, out problem))
        {
            return false;
        }

        if (!TryReadEchoes(values, grouping, roster, out var echoFor, out problem))
        {
            return false;
        }

        greetings = roster.Greet(new SalutationPlan(opener, own, cycle), echo ?? 1, echoFor);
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

    /// <summary>Reads the opening words: <c>--salutation</c> over <c>--at</c>/<c>--time-of-day</c> over <c>--language</c>, written in the chosen case.</summary>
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

        opener = new Salutation(cases.Opening(values.TryGetValue(CommandLine.SalutationOption, out var chosen) ? chosen : dayWords ?? opening));
        return true;
    }

    /// <summary>Reads <c>--case-for</c> on top of the name case.</summary>
    private static bool TryReadCasing(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, out NameCasing casing, out string? problem)
    {
        problem = null;
        IReadOnlyList<KeyValuePair<string, Func<string, string>>> own = [];
        casing = new NameCasing(cases.Name, own);
        if (!values.TryGetValue(CommandLine.CaseForOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.CaseForOption} needs {CommandLine.GroupOption} each, to write each person's name in their own case.";
            return false;
        }

        if (!CaseOverrides.TryRead(typed, out own, out problem))
        {
            return false;
        }

        casing = new NameCasing(cases.Name, own);
        return true;
    }

    /// <summary>Reads <c>--language-for</c>, <c>--time-for</c> and <c>--salutation-for</c>; for the same person each beats the ones before it.</summary>
    private static bool TryReadOwnSalutations(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, GreetingRoster roster, Salutation opener, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        problem = null;
        own = [];
        if (values.TryGetValue(CommandLine.LanguageForOption, out var languageFor))
        {
            if (!TryReadOverrides(CommandLine.LanguageForOption, "to greet each person in their own language", languageFor, grouping, roster, opener, (string text, out IReadOnlyList<KeyValuePair<string, Salutation>> read, out string? failure) => LanguageOverrides.TryRead(text, cases.Opening, out read, out failure), out own, out problem))
            {
                return false;
            }
        }

        if (values.TryGetValue(CommandLine.TimeForOption, out var timeFor))
        {
            if (!TryReadOverrides(CommandLine.TimeForOption, "to greet each person for their own time of day", timeFor, grouping, roster, opener, (string text, out IReadOnlyList<KeyValuePair<string, Salutation>> read, out string? failure) => DayPartOverrides.TryRead(text, cases.Opening, out read, out failure), out var timed, out problem))
            {
                return false;
            }

            own = [.. own, .. timed];
        }

        if (values.TryGetValue(CommandLine.SalutationForOption, out var salutationFor))
        {
            if (!TryReadOverrides(CommandLine.SalutationForOption, "to greet each person with their own words", salutationFor, grouping, roster, opener, (string text, out IReadOnlyList<KeyValuePair<string, Salutation>> read, out string? failure) => SalutationOverrides.TryRead(text, cases.Opening, out read, out failure), out var worded, out problem))
            {
                return false;
            }

            own = [.. own, .. worded];
        }

        return true;
    }

    /// <summary>Reads <c>--echo-for</c>, the people who are greeted a number of times of their own.</summary>
    private static bool TryReadEchoes(IReadOnlyDictionary<string, string> values, NameGrouping grouping, GreetingRoster roster, out IReadOnlyList<KeyValuePair<string, int>> echoFor, out string? problem)
    {
        problem = null;
        echoFor = [];
        if (!values.TryGetValue(CommandLine.EchoForOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.EchoForOption} needs {CommandLine.GroupOption} each, to say each person's greeting a number of times of their own.";
            return false;
        }

        if (!EchoOverrides.TryRead(typed, out echoFor, out problem))
        {
            return false;
        }

        if (roster.Absent(echoFor.Select(entry => entry.Key)) is { } absent)
        {
            problem = $"{CommandLine.EchoForOption} names '{absent}', who is not being greeted.";
            return false;
        }

        return true;
    }

    /// <summary>Reads <c>--language-cycle</c>, the languages handed out in turn.</summary>
    private static bool TryReadCycle(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        problem = null;
        cycle = [];
        if (!values.TryGetValue(CommandLine.LanguageCycleOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.LanguageCycleOption} needs {CommandLine.GroupOption} each, to greet each person in the next language.";
            return false;
        }

        return LanguageCycle.TryRead(typed, cases.Opening, out cycle, out problem);
    }

    /// <summary>Reads the pairs of one per-person option and checks each person is being greeted.</summary>
    private static bool TryReadOverrides(string option, string purpose, string typed, NameGrouping grouping, GreetingRoster roster, Salutation opener, Reader read, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        own = [];
        if (!grouping.EachPerson)
        {
            problem = $"{option} needs {CommandLine.GroupOption} each, {purpose}.";
            return false;
        }

        if (!read(typed, out own, out problem))
        {
            return false;
        }

        if (roster.AbsentFromSalutations(opener, own) is { } absent)
        {
            problem = $"{option} names '{absent}', who is not being greeted.";
            return false;
        }

        return true;
    }

    /// <summary>Reads the pairs of a per-person salutation option.</summary>
    private delegate bool Reader(string text, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem);
}
