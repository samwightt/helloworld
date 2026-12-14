using Halcyon.Composition.Cli.Options;
using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>Reads the options that treat particular people differently (<c>--case-for</c>, <c>--language-for</c>, <c>--time-for</c>, <c>--salutation-for</c>, <c>--echo-for</c>) and the one that hands languages out in turn (<c>--language-cycle</c>), all of which need <c>--group each</c> and may match names with patterns.</summary>
internal static class PerPersonAssembly
{
    /// <summary>Reads <c>--case-for</c> and <c>--case-cycle</c> on top of the name case.</summary>
    public static bool TryReadCasing(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, out NameCasing casing, out string? problem)
    {
        problem = null;
        IReadOnlyList<KeyValuePair<string, Func<string, string>>> own = [];
        IReadOnlyList<Func<string, string>> cycle = [];
        casing = new NameCasing(cases.Name, own);
        var hasOwn = values.TryGetValue(CommandLine.CaseForOption, out var typed);
        var hasCycle = values.TryGetValue(CommandLine.CaseCycleOption, out var cycleText);
        if (!hasOwn && !hasCycle)
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            var option = hasOwn ? CommandLine.CaseForOption : CommandLine.CaseCycleOption;
            problem = $"{option} needs {CommandLine.GroupOption} each, to write each person's name in their own case.";
            return false;
        }

        if ((hasOwn && !CaseOverrides.TryRead(typed!, out own, out problem))
            || (hasCycle && !CaseCycle.TryRead(cycleText!, out cycle, out problem)))
        {
            return false;
        }

        casing = new NameCasing(cases.Name, own, cycle);
        return true;
    }

    /// <summary>The <c>--language</c> typed, which gives the day-part options their words.</summary>
    private static string? LanguageOf(IReadOnlyDictionary<string, string> values) =>
        values.TryGetValue(CommandLine.LanguageOption, out var language) ? language : null;

    /// <summary>Reads <c>--language-for</c>, <c>--time-for</c>, <c>--on-for</c> and <c>--salutation-for</c>; for the same person each beats the ones before it.</summary>
    public static bool TryReadOwnSalutations(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, GreetingRoster roster, Salutation opener, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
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
            if (!TryReadOverrides(CommandLine.TimeForOption, "to greet each person for their own time of day", timeFor, grouping, roster, opener, (string text, out IReadOnlyList<KeyValuePair<string, Salutation>> read, out string? failure) => DayPartOverrides.TryRead(text, cases.Opening, LanguageOf(values), out read, out failure), out var timed, out problem))
            {
                return false;
            }

            own = [.. own, .. timed];
        }

        if (values.TryGetValue(CommandLine.OnForOption, out var onFor))
        {
            if (!TryReadOverrides(CommandLine.OnForOption, "to greet each person for their own day", onFor, grouping, roster, opener, (string text, out IReadOnlyList<KeyValuePair<string, Salutation>> read, out string? failure) => WeekdayOverrides.TryRead(text, cases.Opening, out read, out failure), out var dated, out problem))
            {
                return false;
            }

            own = [.. own, .. dated];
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

    /// <summary>Reads <c>--title-for</c>, the titles that go before particular people's names.</summary>
    public static bool TryReadTitles(IReadOnlyDictionary<string, string> values, NameGrouping grouping, out IReadOnlyList<KeyValuePair<string, string>> titles, out string? problem)
    {
        problem = null;
        titles = [];
        if (!values.TryGetValue(CommandLine.TitleForOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.TitleForOption} needs {CommandLine.GroupOption} each, to put a title before each person's name.";
            return false;
        }

        return TitleOverrides.TryRead(typed, out titles, out problem);
    }

    /// <summary>Reads <c>--title-cycle</c>, the titles handed out in turn.</summary>
    public static bool TryReadTitleCycle(IReadOnlyDictionary<string, string> values, NameGrouping grouping, out IReadOnlyList<string> cycle, out string? problem)
    {
        problem = null;
        cycle = [];
        if (!values.TryGetValue(CommandLine.TitleCycleOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.TitleCycleOption} needs {CommandLine.GroupOption} each, to put a title before each person's name.";
            return false;
        }

        return TitleCycle.TryRead(typed, out cycle, out problem);
    }

    /// <summary>Reads <c>--echo-cycle</c>, the counts handed out in turn.</summary>
    public static bool TryReadEchoCycle(IReadOnlyDictionary<string, string> values, NameGrouping grouping, out IReadOnlyList<int> cycle, out string? problem)
    {
        problem = null;
        cycle = [];
        if (!values.TryGetValue(CommandLine.EchoCycleOption, out var typed))
        {
            return true;
        }

        if (!grouping.EachPerson)
        {
            problem = $"{CommandLine.EchoCycleOption} needs {CommandLine.GroupOption} each, to say each person's greeting a number of times in turn.";
            return false;
        }

        return EchoCycle.TryRead(typed, out cycle, out problem);
    }

    /// <summary>Reads <c>--echo-for</c>, the people who are greeted a number of times of their own.</summary>
    public static bool TryReadEchoes(IReadOnlyDictionary<string, string> values, NameGrouping grouping, GreetingRoster roster, out IReadOnlyList<KeyValuePair<string, int>> echoFor, out string? problem)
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

    /// <summary>A delegate that reads one kind of cycle list.</summary>
    private delegate bool CycleReader(string text, Func<string, string> recase, string? language, out IReadOnlyList<Salutation> cycle, out string? problem);

    /// <summary>The options that hand out opening words in turn, with what each hands out and how its list is read; at most one may be used.</summary>
    private static readonly (string Option, string Kind, CycleReader Read)[] Cycles =
    [
        (CommandLine.LanguageCycleOption, "language", (string text, Func<string, string> recase, string? _, out IReadOnlyList<Salutation> cycle, out string? problem) => LanguageCycle.TryRead(text, recase, out cycle, out problem)),
        (CommandLine.SalutationCycleOption, "opening", (string text, Func<string, string> recase, string? _, out IReadOnlyList<Salutation> cycle, out string? problem) => SalutationCycle.TryRead(text, recase, out cycle, out problem)),
        (CommandLine.TimeCycleOption, "time of day", DayPartCycle.TryRead),
        (CommandLine.OnCycleOption, "day", (string text, Func<string, string> recase, string? _, out IReadOnlyList<Salutation> cycle, out string? problem) => WeekdayCycle.TryRead(text, recase, out cycle, out problem)),
    ];

    /// <summary>Reads <c>--language-cycle</c>, <c>--salutation-cycle</c>, <c>--time-cycle</c> or <c>--on-cycle</c>, the opening words handed out in turn.</summary>
    public static bool TryReadCycle(IReadOnlyDictionary<string, string> values, CaseRules cases, NameGrouping grouping, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        problem = null;
        cycle = [];
        var given = Cycles.Where(entry => values.ContainsKey(entry.Option)).ToArray();
        if (given.Length == 0)
        {
            return true;
        }

        if (given.Length > 1)
        {
            problem = $"{JoinWithAnd(given.Select(entry => entry.Option).ToArray())} cannot be used together; choose one list to hand out.";
            return false;
        }

        var (option, kind, read) = given[0];
        if (!grouping.EachPerson)
        {
            problem = $"{option} needs {CommandLine.GroupOption} each, to greet each person in the next {kind}.";
            return false;
        }

        return read(values[option], cases.Opening, LanguageOf(values), out cycle, out problem);
    }

    private static string JoinWithAnd(string[] items) =>
        items.Length == 2 ? $"{items[0]} and {items[1]}" : string.Join(", ", items[..^1]) + ", and " + items[^1];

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
