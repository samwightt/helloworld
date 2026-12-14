namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Mastermind: a hidden code of coloured pegs (letters) is found by guesses scored with exact and misplaced counts; Knuth's minimax strategy plays it.</summary>
internal static class Mastermind
{
    /// <summary>The fewest colours.</summary>
    public const int LeastColors = 2;

    /// <summary>The most colours.</summary>
    public const int MostColors = 6;

    /// <summary>The fewest pegs in a code.</summary>
    public const int LeastLength = 2;

    /// <summary>The most pegs in a code.</summary>
    public const int MostLength = 4;

    /// <summary>One guess and how it scored.</summary>
    /// <param name="Guess">The guessed code.</param>
    /// <param name="Exact">Pegs of the right colour in the right place.</param>
    /// <param name="Misplaced">Pegs of a right colour in the wrong place.</param>
    public readonly record struct Turn(string Guess, int Exact, int Misplaced);

    /// <summary>Scores a guess.</summary>
    /// <param name="secret">The hidden code.</param>
    /// <param name="guess">The guess, as long as the secret.</param>
    /// <returns>The exact and misplaced counts.</returns>
    /// <exception cref="ArgumentException">The lengths differ.</exception>
    public static (int Exact, int Misplaced) Score(string secret, string guess)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(guess);
        if (secret.Length != guess.Length)
        {
            throw new ArgumentException("A guess must be as long as the secret.", nameof(guess));
        }

        var exact = 0;
        var secretCounts = new int[26];
        var guessCounts = new int[26];
        for (var i = 0; i < secret.Length; i++)
        {
            if (secret[i] == guess[i])
            {
                exact++;
            }
            else
            {
                secretCounts[secret[i] - 'A']++;
                guessCounts[guess[i] - 'A']++;
            }
        }

        return (exact, Enumerable.Range(0, 26).Sum(letter => Math.Min(secretCounts[letter], guessCounts[letter])));
    }

    /// <summary>Lists every possible code.</summary>
    /// <param name="colors">How many colours (letters from <c>A</c>).</param>
    /// <param name="length">The code length.</param>
    /// <returns>All <c>colors^length</c> codes in alphabetical order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static IReadOnlyList<string> AllCodes(int colors, int length)
    {
        Check(colors, length);
        IEnumerable<string> codes = [string.Empty];
        for (var peg = 0; peg < length; peg++)
        {
            codes = codes.SelectMany(prefix => Enumerable.Range(0, colors).Select(color => prefix + (char)('A' + color)));
        }

        return [.. codes];
    }

    /// <summary>Checks that text is a code of the given shape.</summary>
    /// <param name="code">The text, case-insensitive.</param>
    /// <param name="colors">How many colours.</param>
    /// <param name="length">The code length.</param>
    /// <returns>The upper-case code, or <see langword="null" /> when it does not fit.</returns>
    public static string? Normalize(string code, int colors, int length)
    {
        ArgumentNullException.ThrowIfNull(code);
        var upper = code.ToUpperInvariant();
        return upper.Length == length && upper.All(letter => letter >= 'A' && letter < 'A' + colors) ? upper : null;
    }

    /// <summary>Picks a random code.</summary>
    /// <param name="colors">How many colours.</param>
    /// <param name="length">The code length.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The code.</returns>
    public static string Random(int colors, int length, Random random)
    {
        Check(colors, length);
        return new string([.. Enumerable.Range(0, length).Select(_ => (char)('A' + random.Next(colors)))]);
    }

    /// <summary>Plays Knuth's strategy against a secret until it is found.</summary>
    /// <param name="secret">The hidden code.</param>
    /// <param name="colors">How many colours.</param>
    /// <param name="length">The code length.</param>
    /// <returns>Each guess with its score; the last one is the secret.</returns>
    /// <exception cref="ArgumentException"><paramref name="secret" /> does not fit the shape.</exception>
    public static IReadOnlyList<Turn> Solve(string secret, int colors, int length)
    {
        Check(colors, length);
        if (Normalize(secret, colors, length) is null)
        {
            throw new ArgumentException("The secret does not fit the number of colours and pegs.", nameof(secret));
        }

        var all = AllCodes(colors, length);
        var candidates = all.ToList();
        var turns = new List<Turn>();
        var guess = FirstGuess(colors, length);
        while (true)
        {
            var (exact, misplaced) = Score(secret, guess);
            turns.Add(new Turn(guess, exact, misplaced));
            if (exact == length)
            {
                return turns;
            }

            candidates = [.. candidates.Where(code => Score(code, guess) == (exact, misplaced))];
            guess = candidates.Count == 1 ? candidates[0] : BestGuess(all, candidates);
        }
    }

    private static string FirstGuess(int colors, int length)
    {
        var half = Math.Max(1, length / 2);
        return new string([.. Enumerable.Range(0, length).Select(peg => (char)('A' + Math.Min(colors - 1, peg < half ? 0 : 1)))]);
    }

    private static string BestGuess(IReadOnlyList<string> all, List<string> candidates)
    {
        var possible = candidates.ToHashSet();
        string? best = null;
        var bestWorst = int.MaxValue;
        var bestIsCandidate = false;
        foreach (var guess in all)
        {
            var worst = candidates.GroupBy(code => Score(code, guess)).Max(group => group.Count());
            var isCandidate = possible.Contains(guess);
            if (worst < bestWorst || worst == bestWorst && isCandidate && !bestIsCandidate)
            {
                (best, bestWorst, bestIsCandidate) = (guess, worst, isCandidate);
            }
        }

        return best!;
    }

    private static void Check(int colors, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(colors, LeastColors);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(colors, MostColors);
        ArgumentOutOfRangeException.ThrowIfLessThan(length, LeastLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MostLength);
    }
}
