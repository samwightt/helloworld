namespace Halcyon.Composition.Cli;

/// <summary>
/// The sentence <c>--summary</c> writes after a successful run. Besides how many lines were printed it
/// says how many different people were greeted and, when the greetings were repeated, how many rounds,
/// so the figure can be checked against the names typed. Kept out of the entry point so the wording is a
/// pure function of the request and can be tested without running anything.
/// </summary>
internal static class RunSummary
{
    /// <summary>Describes what a request prints.</summary>
    /// <param name="request">What was printed.</param>
    /// <returns>For example <c>printed 4 lines (2 people, 2 rounds).</c>; the detail is left out when there is a single line, which needs none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public static string Describe(GreetingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var lines = request.LineCount;
        var text = $"printed {lines} {Plural(lines, "line")}";
        if (lines == 1)
        {
            return text + ".";
        }

        var people = request.Greetings.Select(greeting => greeting.Recipient.ToString()).Distinct(StringComparer.Ordinal).Count();
        var details = new List<string> { $"{people} {Plural(people, "person", "people")}" };
        if (request.Times > 1)
        {
            details.Add($"{request.Times} rounds");
        }

        return $"{text} ({string.Join(", ", details)}).";
    }

    /// <summary>Chooses the singular or the plural of a word.</summary>
    private static string Plural(int count, string singular, string? plural = null) =>
        count == 1 ? singular : plural ?? singular + "s";
}
