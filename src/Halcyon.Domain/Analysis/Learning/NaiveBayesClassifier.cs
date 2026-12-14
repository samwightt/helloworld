namespace Halcyon.Domain.Analysis.Learning;

/// <summary>A multinomial naive Bayes text classifier: it learns how often each word turns up under each label (with add-one smoothing) and scores a new text by the label's prior and the words in it.</summary>
internal sealed class NaiveBayesClassifier
{
    /// <summary>The most training examples accepted.</summary>
    public const int MostExamples = 20_000;

    private readonly List<(string Label, IReadOnlyList<string> Words)> examples;
    private readonly Dictionary<string, int> documents = [];
    private readonly Dictionary<string, Dictionary<string, int>> counts = [];
    private readonly Dictionary<string, int> totals = [];
    private readonly HashSet<string> vocabulary = [];

    private NaiveBayesClassifier(List<(string Label, IReadOnlyList<string> Words)> examples)
    {
        this.examples = examples;
        foreach (var (label, words) in examples)
        {
            documents[label] = documents.GetValueOrDefault(label) + 1;
            if (!counts.TryGetValue(label, out var table))
            {
                counts[label] = table = [];
            }

            foreach (var word in words)
            {
                table[word] = table.GetValueOrDefault(word) + 1;
                totals[label] = totals.GetValueOrDefault(label) + 1;
                vocabulary.Add(word);
            }
        }
    }

    /// <summary>Gets the labels in the order they first appeared.</summary>
    public IReadOnlyList<string> Labels => [.. documents.Keys];

    /// <summary>Gets the number of training examples.</summary>
    public int Count => examples.Count;

    /// <summary>Reads training examples and questions.</summary>
    /// <param name="text">Lines of <c>label: some text</c> are training examples; lines starting with <c>?</c> are texts to classify; blank lines and <c>#</c> comments are skipped.</param>
    /// <returns>The trained classifier and the questions, in order.</returns>
    /// <exception cref="FormatException">A line is neither, there are fewer than two labels or too many examples.</exception>
    public static (NaiveBayesClassifier Classifier, IReadOnlyList<string> Questions) Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var examples = new List<(string, IReadOnlyList<string>)>();
        var questions = new List<string>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith('?'))
            {
                questions.Add(line[1..].Trim());
                continue;
            }

            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon <= 0 || TermWeights.Tokenize(line[(colon + 1)..]).Count == 0)
            {
                throw new FormatException($"Line {number}: expected 'label: some text' or '? text to classify'.");
            }

            examples.Add((line[..colon].Trim(), TermWeights.Tokenize(line[(colon + 1)..])));
        }

        if (examples.Count > MostExamples)
        {
            throw new FormatException($"At most {MostExamples} training examples are accepted.");
        }

        if (examples.Select(example => example.Item1).Distinct().Count() < 2)
        {
            throw new FormatException("Give training examples for at least two labels.");
        }

        return (new NaiveBayesClassifier(examples), questions);
    }

    /// <summary>Scores a text against every label.</summary>
    /// <param name="text">The text to classify.</param>
    /// <returns>Each label with its probability (they add up to 1), most likely first; ties keep the order the labels first appeared.</returns>
    public IReadOnlyList<(string Label, double Probability)> Classify(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var words = TermWeights.Tokenize(text);
        var scores = Labels.Select(label =>
        {
            var score = Math.Log((double)documents[label] / examples.Count);
            var denominator = totals.GetValueOrDefault(label) + vocabulary.Count;
            foreach (var word in words.Where(vocabulary.Contains))
            {
                score += Math.Log((counts[label].GetValueOrDefault(word) + 1.0) / denominator);
            }

            return (label, score);
        }).ToList();
        var best = scores.Max(score => score.score);
        var weights = scores.Select(score => (score.label, weight: Math.Exp(score.score - best))).ToList();
        var sum = weights.Sum(weight => weight.weight);
        return [.. weights.Select(weight => (weight.label, weight.weight / sum)).OrderByDescending(pair => pair.Item2)];
    }

    /// <summary>Measures accuracy by leaving each training example out in turn and classifying it with a classifier trained on the rest.</summary>
    /// <returns>The share of examples labelled correctly, from 0 to 1; examples whose label would have no other example count as wrong.</returns>
    public double LeaveOneOutAccuracy()
    {
        var correct = 0;
        for (var i = 0; i < examples.Count; i++)
        {
            var rest = examples.Where((_, index) => index != i).ToList();
            if (rest.Select(example => example.Label).Distinct().Count() < 2 || !rest.Any(example => example.Label == examples[i].Label))
            {
                continue;
            }

            var model = new NaiveBayesClassifier(rest);
            if (model.Classify(string.Join(' ', examples[i].Words))[0].Label == examples[i].Label)
            {
                correct++;
            }
        }

        return (double)correct / examples.Count;
    }
}
