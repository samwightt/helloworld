using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon bayes</c>: applies Bayes' rule to the results of a test of known accuracy, showing how the chance of the condition changes with each result.</summary>
internal sealed class BayesSubcommand : OptionsSubcommand<(double Prior, double Sensitivity, double Specificity, IReadOnlyList<bool> Results)>
{
    private const string Prior = "--prior";
    private const string Sensitivity = "--sensitivity";
    private const string Specificity = "--specificity";
    private const string Result = "--result";
    private const long Population = 10_000;

    /// <inheritdoc />
    public override string Name => "bayes";

    /// <inheritdoc />
    public override string Summary => "Apply Bayes' rule to test results: how likely is the condition after a positive or negative?";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bayes {Prior} <p> {Sensitivity} <p> {Specificity} <p> [{Result} positive|negative]...   (probabilities as 0-1 or percentages)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Prior, Sensitivity, Specificity];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Result];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Prior, double Sensitivity, double Specificity, IReadOnlyList<bool> Results) options, out string? problem)
    {
        options = default;
        if (!TryProbability(parsed, Prior, out var prior, out problem)
            || !TryProbability(parsed, Sensitivity, out var sensitivity, out problem)
            || !TryProbability(parsed, Specificity, out var specificity, out problem))
        {
            return false;
        }

        var results = new List<bool>();
        foreach (var text in parsed.GetAll(Result))
        {
            if (text is not ("positive" or "negative"))
            {
                problem = $"{Result} must be positive or negative, not '{text}'.";
                return false;
            }

            results.Add(text == "positive");
        }

        options = (prior, sensitivity, specificity, results.Count > 0 ? results : [true]);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Prior, double Sensitivity, double Specificity, IReadOnlyList<bool> Results) options, SubcommandIo io)
    {
        try
        {
            var test = new DiagnosticTest(options.Prior, options.Sensitivity, options.Specificity);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"prior {options.Prior * 100:0.##}%, sensitivity {options.Sensitivity * 100:0.##}%, specificity {options.Specificity * 100:0.##}%"));
            io.Out.WriteLine($"likelihood ratio: positive {Ratio(test.PositiveLikelihoodRatio)}, negative {Ratio(test.NegativeLikelihoodRatio)}");
            var (affected, truePositives, unaffected, falsePositives) = test.Frequencies(Population);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"of {Population:N0} people: {affected:N0} have it ({truePositives:N0} test positive), {unaffected:N0} do not ({falsePositives:N0} test positive)"));
            var chances = test.Sequence(options.Results);
            var heard = new List<string>();
            for (var i = 0; i < chances.Count; i++)
            {
                heard.Add(options.Results[i] ? "positive" : "negative");
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"after {string.Join(", ", heard)}: {chances[i] * 100:0.##}%"));
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static string Ratio(double ratio) => double.IsInfinity(ratio) ? "infinite" : ratio.ToString("0.###", CultureInfo.InvariantCulture);

    private static bool TryProbability(SubcommandArguments parsed, string option, out double probability, out string? problem)
    {
        probability = 0;
        problem = null;
        if (!parsed.TryGet(option, out var text))
        {
            problem = $"{option} is required.";
            return false;
        }

        var percent = text.EndsWith('%');
        if (!double.TryParse(percent ? text[..^1] : text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
        {
            problem = $"{option} needs a number, not '{text}'.";
            return false;
        }

        probability = percent ? value / 100 : value;
        if (probability is < 0 or > 1)
        {
            problem = $"{option} must be between 0 and 1 (or 0% and 100%).";
            return false;
        }

        return true;
    }
}
