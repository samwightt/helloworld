using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon classify</c>: learns from <c>label: text</c> lines with naive Bayes and labels the <c>? text</c> lines that follow.</summary>
internal sealed class ClassifySubcommand : TextInputSubcommand<(bool All, bool Validate)>
{
    private const string All = "--all";
    private const string Validate = "--validate";

    /// <inheritdoc />
    public override string Name => "classify";

    /// <inheritdoc />
    public override string Summary => "Train a naive Bayes text classifier on 'label: text' lines and label the '? text' lines.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon classify [<file> | -] [{All}] [{Validate}]   ('label: text' lines train, '? text' lines are classified)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [All, Validate];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool All, bool Validate) options, out string? problem)
    {
        options = (parsed.Has(All), parsed.Has(Validate));
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool All, bool Validate) options, string text, SubcommandIo io)
    {
        try
        {
            var (classifier, questions) = NaiveBayesClassifier.Parse(text);
            foreach (var question in questions)
            {
                var scores = classifier.Classify(question);
                io.Out.WriteLine(options.All
                    ? $"{question}: {string.Join(", ", scores.Select(score => string.Create(CultureInfo.InvariantCulture, $"{score.Label} {score.Probability * 100:0.#}%")))}"
                    : string.Create(CultureInfo.InvariantCulture, $"{question}: {scores[0].Label} ({scores[0].Probability * 100:0.#}%)"));
            }

            if (options.Validate)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"leave-one-out accuracy {classifier.LeaveOneOutAccuracy() * 100:0.#}% on {classifier.Count} examples, {classifier.Labels.Count} labels"));
            }
            else if (questions.Count == 0)
            {
                io.Out.WriteLine($"trained on {classifier.Count} examples ({string.Join(", ", classifier.Labels)}); add '? text' lines to classify");
            }

            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
