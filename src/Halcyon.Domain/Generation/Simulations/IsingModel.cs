namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The two-dimensional Ising model of a magnet: a wrapping grid of spins that are up or down, each preferring to agree with its four neighbours, updated by the Metropolis rule at a temperature. Below the critical temperature of about 2.269 the spins line up into large domains; above it they stay disordered.</summary>
internal sealed class IsingModel
{
    /// <summary>The critical temperature of the infinite square-lattice model, 2 / ln(1 + √2), in units of the coupling over Boltzmann's constant.</summary>
    public static readonly double CriticalTemperature = 2 / Math.Log(1 + Math.Sqrt(2));

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSize = 4;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSize = 200;

    /// <summary>The most sweeps.</summary>
    public const int MostSweeps = 20_000;

    /// <summary>The highest temperature.</summary>
    public const double MostTemperature = 100;

    private readonly bool[,] spins;
    private readonly Random random;

    private IsingModel(bool[,] spins, Random random)
    {
        this.spins = spins;
        this.random = random;
    }

    /// <summary>Gets the grid's side.</summary>
    public int Size => spins.GetLength(0);

    /// <summary>Gets the magnetisation per spin, from -1 (all down) to 1 (all up).</summary>
    public double Magnetisation
    {
        get
        {
            var up = spins.Cast<bool>().Count(spin => spin);
            return (2.0 * up - spins.Length) / spins.Length;
        }
    }

    /// <summary>Gets the energy per spin, from -2 (every neighbour agrees) up to 2, with the coupling set to 1.</summary>
    public double EnergyPerSpin
    {
        get
        {
            var total = 0;
            for (var row = 0; row < Size; row++)
            {
                for (var column = 0; column < Size; column++)
                {
                    total -= Spin(row, column) * (Spin(row, column + 1) + Spin(row + 1, column));
                }
            }

            return (double)total / spins.Length;
        }
    }

    /// <summary>Creates a grid.</summary>
    /// <param name="size">The side of the grid, <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="allUp">Start with every spin up (an ordered magnet) rather than random (a disordered one).</param>
    /// <param name="random">The source of randomness for the start and for every later update.</param>
    /// <returns>The model.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range.</exception>
    public static IsingModel Create(int size, bool allUp, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        var spins = new bool[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                spins[row, column] = allUp || random.Next(2) == 0;
            }
        }

        return new IsingModel(spins, random);
    }

    /// <summary>Runs sweeps of the Metropolis algorithm: each sweep tries to flip as many randomly chosen spins as there are spins, accepting a flip that lowers the energy always and one that raises it by ΔE with probability e^(−ΔE/T).</summary>
    /// <param name="sweeps">How many sweeps, 0 to <see cref="MostSweeps" />.</param>
    /// <param name="temperature">The temperature, above 0 and at most <see cref="MostTemperature" />.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public void Run(int sweeps, double temperature)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sweeps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sweeps, MostSweeps);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(temperature, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(temperature, MostTemperature);
        var chances = new[] { Math.Exp(-4 / temperature), Math.Exp(-8 / temperature) };
        for (var sweep = 0; sweep < sweeps; sweep++)
        {
            for (var attempt = 0; attempt < spins.Length; attempt++)
            {
                int row = random.Next(Size), column = random.Next(Size);
                var neighbours = Spin(row - 1, column) + Spin(row + 1, column) + Spin(row, column - 1) + Spin(row, column + 1);
                var change = 2 * Spin(row, column) * neighbours;
                if (change <= 0 || random.NextDouble() < chances[change / 4 - 1])
                {
                    spins[row, column] = !spins[row, column];
                }
            }
        }
    }

    /// <summary>Draws the grid, up spins as <c>#</c> and down spins as <c>.</c>.</summary>
    /// <returns>One line per row.</returns>
    public IReadOnlyList<string> Render() =>
        [.. Enumerable.Range(0, Size).Select(row => new string([.. Enumerable.Range(0, Size).Select(column => spins[row, column] ? '#' : '.')]))];

    private int Spin(int row, int column) => spins[((row % Size) + Size) % Size, ((column % Size) + Size) % Size] ? 1 : -1;
}
