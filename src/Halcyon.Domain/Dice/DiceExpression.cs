using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Dice;

/// <summary>
/// A dice expression such as <c>2d6+3</c>, <c>4d6k3</c> (roll four, keep the highest three), <c>2d20kl1</c> (keep the lowest one),
/// <c>d%</c> (a percentile die) or <c>1d8+1d4-2</c>: dice groups and whole numbers joined by <c>+</c> and <c>-</c>.
/// </summary>
internal sealed class DiceExpression
{
    /// <summary>The most dice in one group, the most sides on a die and the most terms in an expression.</summary>
    public const int MostDice = 100, MostSides = 1000, MostTerms = 20;

    private readonly IReadOnlyList<Term> _terms;

    private DiceExpression(string text, IReadOnlyList<Term> terms)
    {
        Text = text;
        _terms = terms;
    }

    /// <summary>Gets the expression as it was written, without spaces.</summary>
    public string Text { get; }

    /// <summary>
    /// Parses an expression.
    /// </summary>
    /// <param name="text">The expression; spaces are ignored and letters may be any case.</param>
    /// <returns>The expression.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The expression is empty, malformed, or beyond a limit; the message says where.</exception>
    public static DiceExpression Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var compact = new string(text.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLowerInvariant();
        if (compact.Length == 0)
        {
            throw new FormatException("The dice expression is empty.");
        }

        var terms = new List<Term>();
        var position = 0;
        var sign = 1;
        if (compact[0] is '+' or '-')
        {
            sign = compact[0] == '-' ? -1 : 1;
            position++;
        }

        while (true)
        {
            terms.Add(ReadTerm(compact, ref position, sign));
            if (terms.Count > MostTerms)
            {
                throw new FormatException($"An expression may have at most {MostTerms} terms.");
            }

            if (position == compact.Length)
            {
                return new DiceExpression(compact, terms);
            }

            if (compact[position] is not ('+' or '-'))
            {
                throw new FormatException($"Unexpected '{compact[position]}' at position {position + 1}.");
            }

            sign = compact[position++] == '-' ? -1 : 1;
        }
    }

    /// <summary>
    /// Rolls the dice.
    /// </summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The total and a line showing every die.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public DiceRoll Roll(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var total = 0;
        var detail = new StringBuilder();
        foreach (var term in _terms)
        {
            var (value, shown) = term.Roll(random);
            total += term.Sign * value;
            detail.Append(detail.Length == 0 ? (term.Sign < 0 ? "-" : "") : (term.Sign < 0 ? " - " : " + ")).Append(shown);
        }

        return new DiceRoll(total, detail.ToString());
    }

    private static Term ReadTerm(string text, ref int position, int sign)
    {
        var start = position;
        var count = ReadNumber(text, ref position);
        if (position >= text.Length || text[position] != 'd')
        {
            return count is null
                ? throw new FormatException($"Expected a number or dice such as 2d6 at position {start + 1}.")
                : new Term(sign, 0, 0, 0, false, count.Value);
        }

        position++;
        int sides;
        if (position < text.Length && text[position] == '%')
        {
            sides = 100;
            position++;
        }
        else
        {
            sides = ReadNumber(text, ref position) ?? throw new FormatException($"Expected the number of sides after 'd' at position {position + 1}.");
        }

        var dice = count ?? 1;
        if (dice is < 1 or > MostDice)
        {
            throw new FormatException($"Roll between 1 and {MostDice} dice at a time, not {dice}.");
        }

        if (sides is < 2 or > MostSides)
        {
            throw new FormatException($"A die has between 2 and {MostSides} sides, not {sides}.");
        }

        var keep = dice;
        var lowest = false;
        if (position < text.Length && text[position] == 'k')
        {
            position++;
            if (position < text.Length && text[position] == 'l')
            {
                lowest = true;
                position++;
            }

            keep = ReadNumber(text, ref position) ?? throw new FormatException($"Expected how many dice to keep at position {position + 1}.");
            if (keep < 1 || keep > dice)
            {
                throw new FormatException($"You can keep between 1 and {dice} dice, not {keep}.");
            }
        }

        return new Term(sign, dice, sides, keep, lowest, 0);
    }

    private static int? ReadNumber(string text, ref int position)
    {
        var start = position;
        while (position < text.Length && char.IsAsciiDigit(text[position]))
        {
            position++;
        }

        if (position == start)
        {
            return null;
        }

        return int.TryParse(text.AsSpan(start, position - start), NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number <= 1_000_000
            ? number
            : throw new FormatException($"The number at position {start + 1} is too large.");
    }

    private sealed record Term(int Sign, int Dice, int Sides, int Keep, bool KeepLowest, int Constant)
    {
        public (int Value, string Shown) Roll(Random random)
        {
            if (Dice == 0)
            {
                return (Constant, Constant.ToString(CultureInfo.InvariantCulture));
            }

            var rolls = Enumerable.Range(0, Dice).Select(_ => random.Next(1, Sides + 1)).ToList();
            var order = rolls.Select((value, index) => (value, index)).OrderBy(pair => KeepLowest ? pair.value : -pair.value).ThenBy(pair => pair.index).ToList();
            var kept = order.Take(Keep).Select(pair => pair.index).ToHashSet();
            var shown = string.Join(", ", rolls.Select((value, index) => (kept.Contains(index) ? "" : "~") + value.ToString(CultureInfo.InvariantCulture)));
            return (rolls.Where((_, index) => kept.Contains(index)).Sum(), $"[{shown}]");
        }
    }
}

/// <summary>The result of rolling a <see cref="DiceExpression" />.</summary>
/// <param name="Total">The sum of the kept dice and numbers, added or subtracted as written.</param>
/// <param name="Detail">The terms with every die shown in brackets; dice that were not kept are marked with <c>~</c>.</param>
internal sealed record DiceRoll(int Total, string Detail);
