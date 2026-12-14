namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>The pseudo-random number generators that can be run and compared.</summary>
internal enum GeneratorKind
{
    /// <summary>Von Neumann's middle-square method on four-digit numbers (it quickly gets stuck).</summary>
    MiddleSquare,

    /// <summary>IBM's notorious RANDU linear congruential generator, whose triples fall on 15 planes.</summary>
    Randu,

    /// <summary>The linear congruential generator from the ANSI C standard's example.</summary>
    AnsiC,

    /// <summary>Marsaglia's 32-bit xorshift.</summary>
    Xorshift32,

    /// <summary>The SplitMix64 generator.</summary>
    SplitMix64,

    /// <summary>O'Neill's PCG-XSH-RR 32-bit generator (stream 54).</summary>
    Pcg32,
}

/// <summary>Runs small pseudo-random number generators from a seed.</summary>
internal static class PseudoRandom
{
    /// <summary>The most numbers that can be drawn at once.</summary>
    public const int MostCount = 100_000;

    /// <summary>Gets the number of bits in each output of a generator.</summary>
    /// <param name="kind">The generator.</param>
    /// <returns>The width, so outputs lie in 0 up to 2^width (or 0 to 9999 for middle-square).</returns>
    public static int Bits(GeneratorKind kind) => kind switch
    {
        GeneratorKind.Randu or GeneratorKind.AnsiC => 31,
        GeneratorKind.SplitMix64 => 64,
        GeneratorKind.MiddleSquare => 14,
        _ => 32,
    };

    /// <summary>Gets the exclusive upper limit of a generator's outputs.</summary>
    /// <param name="kind">The generator.</param>
    /// <returns>The limit: 10000 for middle-square, else 2 to the power of <see cref="Bits" />.</returns>
    public static decimal Limit(GeneratorKind kind) => kind == GeneratorKind.MiddleSquare ? 10_000m : (decimal)Math.Pow(2, Bits(kind));

    /// <summary>Draws numbers from a generator.</summary>
    /// <param name="kind">The generator.</param>
    /// <param name="seed">The starting value; the output starts with the first number after it (middle-square and RANDU also reduce it to their valid range).</param>
    /// <param name="count">1 to <see cref="MostCount" />.</param>
    /// <returns>The raw outputs.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is out of range.</exception>
    public static IReadOnlyList<ulong> Draw(GeneratorKind kind, ulong seed, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MostCount);
        var next = Stepper(kind, seed);
        return [.. Enumerable.Range(0, count).Select(_ => next())];
    }

    /// <summary>Plots consecutive pairs of outputs as points on a grid, which exposes the lattice patterns of weak generators.</summary>
    /// <param name="kind">The generator.</param>
    /// <param name="values">Outputs from <see cref="Draw" />.</param>
    /// <param name="width">Grid columns, at least 2.</param>
    /// <param name="height">Grid rows, at least 2.</param>
    /// <returns>The rows of the plot, top row being the highest second value; <c>·</c> for one point, <c>o</c> for a few, <c>#</c> for many.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The grid is too small.</exception>
    public static IReadOnlyList<string> Scatter(GeneratorKind kind, IReadOnlyList<ulong> values, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 2);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 2);
        var limit = Limit(kind);
        var hits = new int[height, width];
        for (var index = 0; index + 1 < values.Count; index++)
        {
            var column = (int)(values[index] / limit * width);
            var row = (int)(values[index + 1] / limit * height);
            hits[Math.Min(row, height - 1), Math.Min(column, width - 1)]++;
        }

        return [.. Enumerable.Range(0, height).Reverse().Select(row => new string([.. Enumerable.Range(0, width).Select(column => hits[row, column] switch { 0 => ' ', 1 => '·', < 4 => 'o', _ => '#' })]))];
    }

    private static Func<ulong> Stepper(GeneratorKind kind, ulong seed)
    {
        switch (kind)
        {
            case GeneratorKind.MiddleSquare:
                var middle = seed % 10_000;
                return () =>
                {
                    middle = middle * middle / 100 % 10_000;
                    return middle;
                };
            case GeneratorKind.Randu:
                var randu = (seed % (1UL << 31)) | 1;
                return () => randu = randu * 65539 % (1UL << 31);
            case GeneratorKind.AnsiC:
                var ansi = seed % (1UL << 31);
                return () => ansi = ((ansi * 1103515245) + 12345) % (1UL << 31);
            case GeneratorKind.Xorshift32:
                var xor = (uint)seed == 0 ? 1u : (uint)seed;
                return () =>
                {
                    xor ^= xor << 13;
                    xor ^= xor >> 17;
                    xor ^= xor << 5;
                    return xor;
                };
            case GeneratorKind.SplitMix64:
                var split = seed;
                return () =>
                {
                    split += 0x9E3779B97F4A7C15UL;
                    var z = split;
                    z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                    z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                    return z ^ (z >> 31);
                };
            default:
                const ulong multiplier = 6364136223846793005UL;
                const ulong increment = (54UL << 1) | 1;
                var state = 0UL;
                state = (state * multiplier) + increment;
                state += seed;
                state = (state * multiplier) + increment;
                return () =>
                {
                    var old = state;
                    state = (old * multiplier) + increment;
                    var xorshifted = (uint)(((old >> 18) ^ old) >> 27);
                    var rotation = (int)(old >> 59);
                    return (xorshifted >> rotation) | (xorshifted << (-rotation & 31));
                };
        }
    }
}
