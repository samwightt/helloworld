namespace Halcyon.Domain.Dice;

/// <summary>How likely each total of a <see cref="DiceExpression" /> is.</summary>
/// <param name="Chances">Each possible total with its probability, in increasing order of total.</param>
/// <param name="Exact">Whether the probabilities are exact rather than estimated from a sample.</param>
internal sealed record DiceDistribution(IReadOnlyDictionary<int, double> Chances, bool Exact)
{
    /// <summary>Gets the average total.</summary>
    public double Mean => Chances.Sum(pair => pair.Key * pair.Value);
}
