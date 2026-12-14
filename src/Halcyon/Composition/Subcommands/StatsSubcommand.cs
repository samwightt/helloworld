using System.Globalization;
using System.Text.Json;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon stats</c>: measures text (a file, or standard input): lines, words, sentences, characters, the most used words and the
/// reading time, as aligned text or JSON. The counterpart of the generators: it reads text where they write it.
/// </summary>
internal sealed class StatsSubcommand : ISubcommand
{
    private const string Top = "--top";
    private const string MinLength = "--min-length";
    private const string Format = "--format";

    /// <inheritdoc />
    public string Name => "stats";

    /// <inheritdoc />
    public string Summary => "Measure text (a file or standard input): words, sentences, top words and reading time, as text or JSON.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon stats [<file> | -] [{Top} <n>] [{MinLength} <n>] [{Format} <text|json>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Top, MinLength, Format], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Top, 0, 1000, 5, out var top, out problem)
            || !parsed.TryGetBoundedNumber(MinLength, 1, 100, 1, out var minLength, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var format = parsed.TryGet(Format, out var chosen) ? chosen : "text";
        if (format is not ("text" or "json"))
        {
            return SubcommandCatalog.Refuse(this, io, $"Unknown format '{format}'. Choose one of: text, json.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        string text;
        try
        {
            text = SubcommandInput.Read(io, source);
        }
        catch (Exception failure) when (SubcommandInput.IsUnreadable(failure))
        {
            io.Error.WriteLine($"halcyon stats: cannot read '{source}': {failure.Message}");
            return ExitCode.Failure;
        }

        var statistics = TextStatistics.Of(text);
        var topWords = statistics.TopWords(top, minLength);
        io.Out.WriteLine(format == "json" ? Json(statistics, topWords) : Plain(statistics, topWords));
        return ExitCode.Success;
    }

    private static string Plain(TextStatistics statistics, IReadOnlyList<(string Word, int Count)> topWords)
    {
        var lines = new List<string>
        {
            $"lines:          {statistics.Lines}",
            $"words:          {statistics.Words}",
            $"unique words:   {statistics.UniqueWords}",
            $"sentences:      {statistics.Sentences}",
            $"characters:     {statistics.Characters}",
            $"average word:   {statistics.AverageWordLength.ToString("0.0", CultureInfo.InvariantCulture)} characters",
            $"longest word:   {statistics.LongestWord}",
            $"reading time:   {statistics.ReadingMinutes.ToString("0.0", CultureInfo.InvariantCulture)} min",
        };
        if (topWords.Count > 0)
        {
            lines.Add("top words:");
            lines.AddRange(topWords.Select(entry => $"  {entry.Word,-14}{entry.Count}"));
        }

        return string.Join('\n', lines);
    }

    private static string Json(TextStatistics statistics, IReadOnlyList<(string Word, int Count)> topWords) =>
        JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["lines"] = statistics.Lines,
            ["words"] = statistics.Words,
            ["uniqueWords"] = statistics.UniqueWords,
            ["sentences"] = statistics.Sentences,
            ["characters"] = statistics.Characters,
            ["averageWordLength"] = Math.Round(statistics.AverageWordLength, 2),
            ["longestWord"] = statistics.LongestWord,
            ["readingMinutes"] = Math.Round(statistics.ReadingMinutes, 2),
            ["topWords"] = topWords.Select(entry => new Dictionary<string, object> { ["word"] = entry.Word, ["count"] = entry.Count }).ToArray(),
        });
}
