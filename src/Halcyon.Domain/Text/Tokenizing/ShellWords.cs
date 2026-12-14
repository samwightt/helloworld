using System.Text;

namespace Halcyon.Domain.Text.Tokenizing;

/// <summary>
/// Splits a command line into words the way a shell does, for the cases that matter here: whitespace separates words, single quotes
/// keep everything literally, double quotes keep spaces and honour <c>\"</c> and <c>\\</c>, and a backslash outside quotes escapes the next character.
/// </summary>
internal static class ShellWords
{
    /// <summary>
    /// Splits a line into words.
    /// </summary>
    /// <param name="line">The command line.</param>
    /// <returns>The words; empty for a blank line. A pair of quotes with nothing between them is an empty word.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="line" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A quote is never closed or a backslash ends the line.</exception>
    public static IReadOnlyList<string> Split(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var words = new List<string>();
        var word = new StringBuilder();
        var inWord = false;
        for (var index = 0; index < line.Length; index++)
        {
            var c = line[index];
            if (char.IsWhiteSpace(c))
            {
                if (inWord)
                {
                    words.Add(word.ToString());
                    word.Clear();
                    inWord = false;
                }

                continue;
            }

            inWord = true;
            if (c == '\\')
            {
                word.Append(index + 1 < line.Length ? line[++index] : throw new FormatException("The line ends with a backslash."));
            }
            else if (c == '\'')
            {
                var close = line.IndexOf('\'', index + 1);
                word.Append(close < 0 ? throw new FormatException("A single quote is never closed.") : line[(index + 1)..close]);
                index = close;
            }
            else if (c == '"')
            {
                index++;
                while (index < line.Length && line[index] != '"')
                {
                    if (line[index] == '\\' && index + 1 < line.Length && line[index + 1] is '"' or '\\')
                    {
                        index++;
                    }

                    word.Append(line[index++]);
                }

                if (index >= line.Length)
                {
                    throw new FormatException("A double quote is never closed.");
                }
            }
            else
            {
                word.Append(c);
            }
        }

        if (inWord)
        {
            words.Add(word.ToString());
        }

        return words;
    }
}
