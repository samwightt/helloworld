namespace Halcyon.Domain.Text.Boggle;

/// <summary>A Boggle board: a square grid of letters in which words are spelled by walking between neighbouring cells (sideways, up, down or diagonally) without using a cell twice.</summary>
internal sealed class BoggleBoard
{
    /// <summary>The smallest board side.</summary>
    public const int MinimumSize = 2;

    /// <summary>The largest board side.</summary>
    public const int MaximumSize = 8;

    private readonly char[,] _cells;

    private BoggleBoard(char[,] cells) => _cells = cells;

    /// <summary>The number of cells along each side.</summary>
    public int Size => _cells.GetLength(0);

    /// <summary>Reads a board from its letters.</summary>
    /// <param name="letters">The letters row by row; whitespace is ignored, and there must be a square number of them.</param>
    /// <returns>The board, in lower case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="letters" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There is a character that is not a letter, or the count is not a square from 2x2 to 8x8.</exception>
    public static BoggleBoard Parse(string letters)
    {
        ArgumentNullException.ThrowIfNull(letters);
        var chars = letters.Where(c => !char.IsWhiteSpace(c)).Select(char.ToLowerInvariant).ToArray();
        if (chars.Any(c => !char.IsLetter(c)))
        {
            throw new FormatException("A board may only contain letters.");
        }

        var size = (int)Math.Round(Math.Sqrt(chars.Length));
        if (size * size != chars.Length || size is < MinimumSize or > MaximumSize)
        {
            throw new FormatException($"A board needs a square number of letters, from {MinimumSize * MinimumSize} ({MinimumSize}x{MinimumSize}) to {MaximumSize * MaximumSize} ({MaximumSize}x{MaximumSize}); there were {chars.Length}.");
        }

        var cells = new char[size, size];
        for (var index = 0; index < chars.Length; index++)
        {
            cells[index / size, index % size] = chars[index];
        }

        return new BoggleBoard(cells);
    }

    /// <summary>Makes a random board whose letters follow the letter frequencies of a word list, so the board favours the letters the words use most.</summary>
    /// <param name="size">The side, <see cref="MinimumSize" /> to <see cref="MaximumSize" />.</param>
    /// <param name="words">The words whose letters form the pool to draw from.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The board.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is out of range.</exception>
    /// <exception cref="InvalidOperationException">The word list has no letters.</exception>
    public static BoggleBoard Random(int size, IEnumerable<string> words, Random random)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(size, MinimumSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaximumSize);
        var pool = words.SelectMany(word => word).Where(char.IsLetter).Select(char.ToLowerInvariant).ToArray();
        if (pool.Length == 0)
        {
            throw new InvalidOperationException("The word list has no letters to build a board from.");
        }

        var cells = new char[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                cells[row, column] = pool[random.Next(pool.Length)];
            }
        }

        return new BoggleBoard(cells);
    }

    /// <summary>Draws the board.</summary>
    /// <returns>One line per row, the letters upper-cased and separated by spaces.</returns>
    public IReadOnlyList<string> Render() =>
        Enumerable.Range(0, Size).Select(row => string.Join(' ', Enumerable.Range(0, Size).Select(column => char.ToUpperInvariant(_cells[row, column])))).ToArray();

    /// <summary>Finds the words from a list that can be spelled on the board.</summary>
    /// <param name="words">The dictionary; case is ignored and entries with anything but letters are skipped.</param>
    /// <param name="minimumLength">The shortest word to report, at least 1.</param>
    /// <returns>Each findable word once, longest first and alphabetically within a length.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="words" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimumLength" /> is less than 1.</exception>
    public IReadOnlyList<string> Solve(IEnumerable<string> words, int minimumLength)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentOutOfRangeException.ThrowIfLessThan(minimumLength, 1);
        var dictionary = words.Select(word => word.ToLowerInvariant()).Where(word => word.Length >= minimumLength && word.All(char.IsLetter)).ToHashSet();
        var prefixes = dictionary.SelectMany(word => Enumerable.Range(1, word.Length).Select(length => word[..length])).ToHashSet();
        var found = new HashSet<string>();
        var used = new bool[Size, Size];
        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < Size; column++)
            {
                Walk(row, column, string.Empty, used, prefixes, dictionary, found);
            }
        }

        return found.OrderByDescending(word => word.Length).ThenBy(word => word, StringComparer.Ordinal).ToArray();
    }

    private void Walk(int row, int column, string prefix, bool[,] used, HashSet<string> prefixes, HashSet<string> dictionary, HashSet<string> found)
    {
        var word = prefix + _cells[row, column];
        if (!prefixes.Contains(word))
        {
            return;
        }

        if (dictionary.Contains(word))
        {
            found.Add(word);
        }

        used[row, column] = true;
        for (var dRow = -1; dRow <= 1; dRow++)
        {
            for (var dColumn = -1; dColumn <= 1; dColumn++)
            {
                var nextRow = row + dRow;
                var nextColumn = column + dColumn;
                if ((dRow != 0 || dColumn != 0) && nextRow >= 0 && nextColumn >= 0 && nextRow < Size && nextColumn < Size && !used[nextRow, nextColumn])
                {
                    Walk(nextRow, nextColumn, word, used, prefixes, dictionary, found);
                }
            }
        }

        used[row, column] = false;
    }
}
