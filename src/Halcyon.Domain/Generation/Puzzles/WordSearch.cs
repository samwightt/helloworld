namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>
/// A word-search puzzle: words hidden in a square letter grid in any of eight directions, the rest filled with random letters.
/// </summary>
internal sealed class WordSearch
{
    /// <summary>The most words a puzzle may hide.</summary>
    public const int MostWords = 50;

    /// <summary>The smallest and largest grid sides.</summary>
    public const int LeastSize = 3, MostSize = 40;

    private const int AttemptsPerWord = 500;

    private static readonly (int Row, int Column)[] Directions = [(0, 1), (1, 0), (1, 1), (-1, 1), (0, -1), (-1, 0), (-1, -1), (1, -1)];

    private readonly char[,] _cells;
    private readonly bool[,] _hidden;

    private WordSearch(char[,] cells, bool[,] hidden, IReadOnlyList<string> words)
    {
        _cells = cells;
        _hidden = hidden;
        Words = words;
    }

    /// <summary>Gets the hidden words, upper-cased, in the order given.</summary>
    public IReadOnlyList<string> Words { get; }

    /// <summary>Gets the side of the square grid.</summary>
    public int Size => _cells.GetLength(0);

    /// <summary>
    /// Builds a puzzle.
    /// </summary>
    /// <param name="words">The words to hide: ASCII letters only, none longer than <paramref name="size" />, at most <see cref="MostWords" />.</param>
    /// <param name="size">The side of the grid, from <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The puzzle.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="words" /> or <paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is out of range.</exception>
    /// <exception cref="ArgumentException">There are no words, too many, or one is not letters only or does not fit.</exception>
    /// <exception cref="InvalidOperationException">A word could not be placed because the grid is too crowded.</exception>
    public static WordSearch Create(IReadOnlyList<string> words, int size, Random random)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        if (words.Count is 0 or > MostWords)
        {
            throw new ArgumentException($"Give between 1 and {MostWords} words.", nameof(words));
        }

        var upper = new List<string>();
        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word) || !word.All(char.IsAsciiLetter))
            {
                throw new ArgumentException($"'{word}' must be made of the letters A-Z only.", nameof(words));
            }

            if (word.Length > size)
            {
                throw new ArgumentException($"'{word}' is longer than the grid ({size}).", nameof(words));
            }

            upper.Add(word.ToUpperInvariant());
        }

        var cells = new char[size, size];
        var hidden = new bool[size, size];
        foreach (var word in upper.OrderByDescending(word => word.Length))
        {
            Place(word, cells, hidden, random);
        }

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                if (!hidden[row, column])
                {
                    cells[row, column] = (char)('A' + random.Next(26));
                }
            }
        }

        return new WordSearch(cells, hidden, upper);
    }

    /// <summary>
    /// Draws the grid, letters separated by spaces.
    /// </summary>
    /// <param name="answersOnly">Whether to show only the hidden words' letters, other cells as dots.</param>
    /// <returns>One line per grid row, joined by <c>\n</c>.</returns>
    public string Render(bool answersOnly)
    {
        var lines = new List<string>();
        for (var row = 0; row < Size; row++)
        {
            lines.Add(string.Join(' ', Enumerable.Range(0, Size).Select(column => answersOnly && !_hidden[row, column] ? '.' : _cells[row, column])));
        }

        return string.Join('\n', lines);
    }

    private static void Place(string word, char[,] cells, bool[,] hidden, Random random)
    {
        var size = cells.GetLength(0);
        for (var attempt = 0; attempt < AttemptsPerWord; attempt++)
        {
            var (dr, dc) = Directions[random.Next(Directions.Length)];
            var row = random.Next(size);
            var column = random.Next(size);
            var endRow = row + (dr * (word.Length - 1));
            var endColumn = column + (dc * (word.Length - 1));
            if (endRow < 0 || endRow >= size || endColumn < 0 || endColumn >= size)
            {
                continue;
            }

            var fits = true;
            for (var index = 0; index < word.Length && fits; index++)
            {
                var r = row + (dr * index);
                var c = column + (dc * index);
                fits = !hidden[r, c] || cells[r, c] == word[index];
            }

            if (!fits)
            {
                continue;
            }

            for (var index = 0; index < word.Length; index++)
            {
                cells[row + (dr * index), column + (dc * index)] = word[index];
                hidden[row + (dr * index), column + (dc * index)] = true;
            }

            return;
        }

        throw new InvalidOperationException($"Could not fit '{word}' in the grid; try a bigger size or fewer words.");
    }
}
