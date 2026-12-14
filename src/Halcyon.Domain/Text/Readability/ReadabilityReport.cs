using System.Globalization;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Readability;

/// <summary>Counts and readability scores for a piece of English text.</summary>
/// <param name="Words">How many words (runs of letters, with inner apostrophes and hyphens).</param>
/// <param name="Sentences">How many sentences (runs ending in <c>.</c>, <c>!</c> or <c>?</c>, or the text's remainder); at least 1 when there are words.</param>
/// <param name="Syllables">The estimated syllable total.</param>
/// <param name="Letters">How many letters.</param>
/// <param name="ReadingEase">The Flesch reading ease: higher is easier; plain English is about 60 to 70.</param>
/// <param name="GradeLevel">The Flesch-Kincaid grade level: roughly the years of US schooling needed.</param>
/// <param name="AutomatedReadability">The Automated Readability Index, also a US grade level.</param>
/// <param name="ColemanLiau">The Coleman-Liau index, also a US grade level.</param>
internal sealed record ReadabilityReport(int Words, int Sentences, int Syllables, int Letters, double ReadingEase, double GradeLevel, double AutomatedReadability, double ColemanLiau)
{
    /// <summary>Gets a plain description of the reading ease.</summary>
    public string Verdict => ReadingEase switch
    {
        >= 90 => "very easy",
        >= 80 => "easy",
        >= 70 => "fairly easy",
        >= 60 => "plain English",
        >= 50 => "fairly difficult",
        >= 30 => "difficult",
        _ => "very difficult",
    };

    /// <summary>Writes the report out.</summary>
    /// <returns>Five lines: the counts, then the reading ease with its verdict and the three grade-level indexes, each to one decimal place.</returns>
    public IReadOnlyList<string> Describe()
    {
        static string Number(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
        return
        [
            $"words {Words}, sentences {Sentences}, syllables {Syllables}",
            $"reading ease {Number(ReadingEase)} ({Verdict})",
            $"Flesch-Kincaid grade {Number(GradeLevel)}",
            $"automated readability index {Number(AutomatedReadability)}",
            $"Coleman-Liau index {Number(ColemanLiau)}",
        ];
    }

    /// <summary>Measures a text.</summary>
    /// <param name="text">The text to measure.</param>
    /// <returns>The report.</returns>
    /// <exception cref="ArgumentException">The text has no words.</exception>
    public static ReadabilityReport Measure(string text)
    {
        var words = Regex.Matches(text, @"\p{L}+(?:['’-]\p{L}+)*").Select(match => match.Value).ToList();
        if (words.Count == 0)
        {
            throw new ArgumentException("The text has no words.", nameof(text));
        }

        var trimmed = text.TrimEnd();
        var endings = Regex.Matches(trimmed, @"[.!?]+(?=\s|$)").Count;
        var sentences = Math.Max(1, endings + (Regex.IsMatch(trimmed, @"[.!?]$") ? 0 : 1));
        var syllables = words.Sum(SyllableCounter.Count);
        var letters = words.Sum(word => word.Count(char.IsLetter));
        var wordsPerSentence = (double)words.Count / sentences;
        return new ReadabilityReport(
            words.Count,
            sentences,
            syllables,
            letters,
            206.835 - (1.015 * wordsPerSentence) - (84.6 * syllables / words.Count),
            (0.39 * wordsPerSentence) + (11.8 * syllables / words.Count) - 15.59,
            (4.71 * letters / words.Count) + (0.5 * wordsPerSentence) - 21.43,
            (0.0588 * (100.0 * letters / words.Count)) - (0.296 * (100.0 * sentences / words.Count)) - 15.8);
    }
}
