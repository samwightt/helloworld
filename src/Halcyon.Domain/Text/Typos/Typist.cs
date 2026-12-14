using System.Text;

namespace Halcyon.Domain.Text.Typos;

/// <summary>Adds believable typing mistakes to text: swapped, dropped, doubled and mis-hit letters.</summary>
internal static class Typist
{
    private static readonly string[] KeyboardRows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    /// <summary>Makes mistakes in <paramref name="text" />.</summary>
    /// <param name="text">The text to spoil; only ASCII letters are ever changed, everything else is kept as typed.</param>
    /// <param name="percent">The chance, from 0 to 100, that each letter goes wrong.</param>
    /// <param name="random">The source of chance; a seeded generator makes the mistakes repeatable.</param>
    /// <returns>The text with mistakes. A letter can be swapped with the letter after it, dropped, doubled, or replaced by a key next to it on a QWERTY keyboard (keeping its case).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="percent" /> is outside 0 to 100.</exception>
    public static string Spoil(string text, int percent, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(percent, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
        var result = new StringBuilder(text.Length + 8);
        var index = 0;
        while (index < text.Length)
        {
            var current = text[index];
            if (!IsLetter(current) || random.Next(100) >= percent)
            {
                result.Append(current);
                index++;
                continue;
            }

            switch (random.Next(4))
            {
                case 0 when index + 1 < text.Length && IsLetter(text[index + 1]):
                    result.Append(text[index + 1]).Append(current);
                    index += 2;
                    continue;
                case 1:
                    break;
                case 2:
                    result.Append(current).Append(current);
                    break;
                default:
                    result.Append(Neighbour(current, random));
                    break;
            }

            index++;
        }

        return result.ToString();
    }

    private static bool IsLetter(char character) => char.IsAsciiLetter(character);

    private static char Neighbour(char letter, Random random)
    {
        var lower = char.ToLowerInvariant(letter);
        var neighbours = new List<char>();
        for (var row = 0; row < KeyboardRows.Length; row++)
        {
            var column = KeyboardRows[row].IndexOf(lower);
            if (column < 0)
            {
                continue;
            }

            if (column > 0)
            {
                neighbours.Add(KeyboardRows[row][column - 1]);
            }

            if (column < KeyboardRows[row].Length - 1)
            {
                neighbours.Add(KeyboardRows[row][column + 1]);
            }

            foreach (var other in new[] { row - 1, row + 1 }.Where(other => other >= 0 && other < KeyboardRows.Length))
            {
                if (column < KeyboardRows[other].Length)
                {
                    neighbours.Add(KeyboardRows[other][column]);
                }
            }
        }

        var chosen = neighbours[random.Next(neighbours.Count)];
        return char.IsUpper(letter) ? char.ToUpperInvariant(chosen) : chosen;
    }
}
