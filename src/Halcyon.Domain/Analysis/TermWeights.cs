using System.Globalization;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Analysis;

/// <summary>TF-IDF term weighting over a set of documents: which words characterise each document, and which document best matches a query.</summary>
internal sealed partial class TermWeights
{
    private readonly List<Dictionary<string, double>> vectors;

    private TermWeights(List<Dictionary<string, double>> vectors, Dictionary<string, double> idf)
    {
        this.vectors = vectors;
        Idf = idf;
    }

    /// <summary>Gets how many documents were weighed.</summary>
    public int Count => vectors.Count;

    private Dictionary<string, double> Idf { get; }

    /// <summary>Splits text into lower-case words.</summary>
    /// <param name="text">The text.</param>
    /// <returns>Each run of letters, digits and apostrophes, lower-cased.</returns>
    public static IReadOnlyList<string> Tokenize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return [.. WordPattern().Matches(text).Select(match => match.Value.ToLowerInvariant().Trim('\''))];
    }

    /// <summary>Weighs a text split into documents and writes the report the <c>tfidf</c> command shows.</summary>
    /// <param name="text">The text.</param>
    /// <param name="paragraphs">Split into blank-line-separated paragraphs instead of lines.</param>
    /// <param name="top">How many terms (or ranked documents) to show.</param>
    /// <param name="query">Rank the documents against these words instead of listing terms, or <see langword="null" />.</param>
    /// <returns>One line per document: its heaviest terms, or with a query its similarity and a preview, best first.</returns>
    /// <exception cref="ArgumentException">The text has no words.</exception>
    public static IReadOnlyList<string> Report(string text, bool paragraphs, int top, string? query)
    {
        ArgumentNullException.ThrowIfNull(text);
        var chunks = (paragraphs
            ? text.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            : text.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries))
            .Select(chunk => chunk.Trim()).Where(chunk => Tokenize(chunk).Count > 0).ToList();
        if (chunks.Count == 0)
        {
            throw new ArgumentException("Give some text with words in it.", nameof(text));
        }

        var weights = Create([.. chunks.Select(chunk => Tokenize(chunk))]);
        if (query is not null)
        {
            return [.. weights.Rank(Tokenize(query)).Take(top).Select(rank => $"{rank.Similarity.ToString("0.000", CultureInfo.InvariantCulture)}  {rank.Document + 1}: {Preview(chunks[rank.Document])}")];
        }

        return [.. chunks.Select((_, document) => $"{document + 1}: {string.Join(", ", weights.TopTerms(document, top).Select(term => $"{term.Term} ({term.Weight.ToString("0.000", CultureInfo.InvariantCulture)})"))}")];
    }

    /// <summary>Weighs the terms of some documents: term frequency times a smoothed inverse document frequency, <c>ln((1 + N) / (1 + df)) + 1</c>.</summary>
    /// <param name="documents">The documents' words, as from <see cref="Tokenize" />.</param>
    /// <returns>The weights.</returns>
    public static TermWeights Create(IReadOnlyList<IReadOnlyList<string>> documents)
    {
        ArgumentNullException.ThrowIfNull(documents);
        var frequency = documents.SelectMany(document => document.Distinct()).GroupBy(word => word).ToDictionary(group => group.Key, group => group.Count());
        var idf = frequency.ToDictionary(pair => pair.Key, pair => Math.Log((1.0 + documents.Count) / (1 + pair.Value)) + 1);
        var vectors = documents.Select(document => document.GroupBy(word => word).ToDictionary(group => group.Key, group => (double)group.Count() / document.Count * idf[group.Key])).ToList();
        return new TermWeights(vectors, idf);
    }

    /// <summary>Lists the most characteristic terms of a document.</summary>
    /// <param name="document">The document's index.</param>
    /// <param name="top">How many terms.</param>
    /// <returns>The terms with their weights, heaviest first (ties alphabetically).</returns>
    public IReadOnlyList<(string Term, double Weight)> TopTerms(int document, int top) =>
        [.. vectors[document].OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal).Take(top).Select(pair => (pair.Key, pair.Value))];

    /// <summary>Ranks the documents by cosine similarity to a query.</summary>
    /// <param name="query">The query's words; words in no document are ignored.</param>
    /// <returns>Every document's index and similarity (0 to 1), best first (ties by position).</returns>
    public IReadOnlyList<(int Document, double Similarity)> Rank(IReadOnlyList<string> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var known = query.Where(Idf.ContainsKey).ToList();
        var queryVector = known.GroupBy(word => word).ToDictionary(group => group.Key, group => (double)group.Count() / Math.Max(1, known.Count) * Idf[group.Key]);
        return [.. vectors.Select((vector, index) => (index, Cosine(queryVector, vector))).OrderByDescending(pair => pair.Item2).ThenBy(pair => pair.index)];
    }

    private static double Cosine(Dictionary<string, double> left, Dictionary<string, double> right)
    {
        var dot = left.Where(pair => right.ContainsKey(pair.Key)).Sum(pair => pair.Value * right[pair.Key]);
        var norm = Math.Sqrt(left.Values.Sum(v => v * v)) * Math.Sqrt(right.Values.Sum(v => v * v));
        return norm == 0 ? 0 : dot / norm;
    }

    private static string Preview(string chunk)
    {
        var single = string.Join(' ', chunk.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return single.Length <= 60 ? single : single[..57] + "...";
    }

    [GeneratedRegex(@"[\p{L}\p{N}']+")]
    private static partial Regex WordPattern();
}
