namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>A yes/no test with known accuracy, and Bayes' rule applied to its results: how likely is the condition after a positive or a negative result?</summary>
internal sealed class DiagnosticTest
{
    /// <summary>Initialises a test.</summary>
    /// <param name="prevalence">The prior chance of the condition, from 0 to 1.</param>
    /// <param name="sensitivity">The chance a positive result is given when the condition is present, from 0 to 1.</param>
    /// <param name="specificity">The chance a negative result is given when the condition is absent, from 0 to 1.</param>
    /// <exception cref="ArgumentException">A probability is outside 0 to 1.</exception>
    public DiagnosticTest(double prevalence, double sensitivity, double specificity)
    {
        foreach (var (name, value) in new[] { ("prevalence", prevalence), ("sensitivity", sensitivity), ("specificity", specificity) })
        {
            if (!(value >= 0 && value <= 1))
            {
                throw new ArgumentException($"The {name} must be a probability from 0 to 1.");
            }
        }

        Prevalence = prevalence;
        Sensitivity = sensitivity;
        Specificity = specificity;
    }

    /// <summary>Gets the prior chance of the condition.</summary>
    public double Prevalence { get; }

    /// <summary>Gets the true-positive rate.</summary>
    public double Sensitivity { get; }

    /// <summary>Gets the true-negative rate.</summary>
    public double Specificity { get; }

    /// <summary>Gets how much a positive result multiplies the odds of the condition (infinite for a test with no false positives).</summary>
    public double PositiveLikelihoodRatio => Sensitivity / (1 - Specificity);

    /// <summary>Gets how much a negative result multiplies the odds of the condition (0 for a test with no false negatives).</summary>
    public double NegativeLikelihoodRatio => (1 - Sensitivity) / Specificity;

    /// <summary>Updates the chance of the condition after a result.</summary>
    /// <param name="prior">The chance before the result, from 0 to 1.</param>
    /// <param name="positive">Whether the result was positive.</param>
    /// <returns>The chance after the result.</returns>
    /// <exception cref="ArgumentException">The result is impossible under the assumptions (for example a positive from a perfectly specific test when the condition is certainly absent).</exception>
    public double Update(double prior, bool positive)
    {
        var present = positive ? Sensitivity : 1 - Sensitivity;
        var absent = positive ? 1 - Specificity : Specificity;
        var evidence = (prior * present) + ((1 - prior) * absent);
        if (evidence <= 0)
        {
            throw new ArgumentException($"A {(positive ? "positive" : "negative")} result is impossible given these numbers.");
        }

        return prior * present / evidence;
    }

    /// <summary>Applies a sequence of independent results, starting from the prevalence.</summary>
    /// <param name="results">The results in order; true is positive.</param>
    /// <returns>The chance of the condition after each result.</returns>
    /// <exception cref="ArgumentException">A result is impossible.</exception>
    public IReadOnlyList<double> Sequence(IEnumerable<bool> results)
    {
        var chances = new List<double>();
        var chance = Prevalence;
        foreach (var result in results)
        {
            chance = Update(chance, result);
            chances.Add(chance);
        }

        return chances;
    }

    /// <summary>Describes the outcome in natural frequencies, which are easier to reason about than probabilities.</summary>
    /// <param name="population">How many people to imagine, positive.</param>
    /// <returns>How many have the condition, of those how many test positive, how many do not have it, and of those how many test positive.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="population" /> is not positive.</exception>
    public (long Affected, long TruePositives, long Unaffected, long FalsePositives) Frequencies(long population)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(population);
        var affected = (long)Math.Round(population * Prevalence);
        var truePositives = (long)Math.Round(affected * Sensitivity);
        var unaffected = population - affected;
        var falsePositives = (long)Math.Round(unaffected * (1 - Specificity));
        return (affected, truePositives, unaffected, falsePositives);
    }
}
