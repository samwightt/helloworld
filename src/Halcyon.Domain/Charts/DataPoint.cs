namespace Halcyon.Domain.Charts;

/// <summary>One labelled number to be charted.</summary>
/// <param name="Label">What the number is for.</param>
/// <param name="Value">The number; never negative.</param>
internal sealed record DataPoint(string Label, double Value);
