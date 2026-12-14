namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>American 75-ball bingo: cards of five columns (B, I, N, G, O) with a free centre square, and a random order of calls.</summary>
internal static class Bingo
{
    /// <summary>The column letters, left to right.</summary>
    public const string Letters = "BINGO";

    /// <summary>The most cards made at once.</summary>
    public const int MostCards = 50;

    /// <summary>Makes a card.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A 5 by 5 grid indexed by row then column: column <c>c</c> holds five different numbers from 15c+1 to 15c+15, and the centre is 0 (free).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public static int[,] Card(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var card = new int[5, 5];
        for (var column = 0; column < 5; column++)
        {
            var numbers = Enumerable.Range((15 * column) + 1, 15).OrderBy(_ => random.Next()).Take(5).ToArray();
            for (var row = 0; row < 5; row++)
            {
                card[row, column] = column == 2 && row == 2 ? 0 : numbers[row];
            }
        }

        return card;
    }

    /// <summary>Draws a card.</summary>
    /// <param name="card">A card from <see cref="Card" />.</param>
    /// <returns>A header of the letters, then one line per row with the numbers right-aligned in columns and <c>FREE</c> in the centre.</returns>
    public static string Render(int[,] card)
    {
        var lines = new List<string> { string.Join(' ', Letters.Select(letter => letter.ToString().PadLeft(4))).TrimEnd() };
        for (var row = 0; row < 5; row++)
        {
            lines.Add(string.Join(' ', Enumerable.Range(0, 5).Select(column => (card[row, column] == 0 ? "FREE" : card[row, column].ToString()).PadLeft(4))).TrimEnd());
        }

        return string.Join('\n', lines);
    }

    /// <summary>Shuffles the 75 balls.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>Every call once, such as <c>B7</c> or <c>O61</c>, in random order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<string> Calls(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return Enumerable.Range(1, 75).OrderBy(_ => random.Next()).Select(number => $"{Letters[(number - 1) / 15]}{number}").ToList();
    }
}
