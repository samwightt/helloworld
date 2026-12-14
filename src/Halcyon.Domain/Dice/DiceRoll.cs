namespace Halcyon.Domain.Dice;

/// <summary>The result of rolling a <see cref="DiceExpression" />.</summary>
/// <param name="Total">The sum of the kept dice and numbers, added or subtracted as written.</param>
/// <param name="Detail">The terms with every die shown in brackets; dice that were not kept are marked with <c>~</c>.</param>
internal sealed record DiceRoll(int Total, string Detail);
