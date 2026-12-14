using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon ising</c>: simulates a magnet's spins cooling or heating and draws the domains they form.</summary>
internal sealed class IsingSubcommand : OptionsSubcommand<(int Size, double Temperature, int Sweeps, bool Ordered, int Seed)>
{
    private const string Size = "--size";
    private const string Temperature = "--temperature";
    private const string Sweeps = "--sweeps";
    private const string Ordered = "--ordered";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "ising";

    /// <inheritdoc />
    public override string Summary => "Simulate the Ising model of a magnet: spins form domains below the critical temperature 2.269.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ising [{Size} <n>] [{Temperature} <t>] [{Sweeps} <n>] [{Ordered}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Temperature, Sweeps, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Ordered];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, double Temperature, int Sweeps, bool Ordered, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, IsingModel.LeastSize, IsingModel.MostSize, 40, out var size, out problem)
            || !parsed.TryGetBoundedDouble(Temperature, 0.01, IsingModel.MostTemperature, 2.0, out var temperature, out problem)
            || !parsed.TryGetBoundedNumber(Sweeps, 0, IsingModel.MostSweeps, 200, out var sweeps, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (size, temperature, sweeps, parsed.Has(Ordered), seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, double Temperature, int Sweeps, bool Ordered, int Seed) options, SubcommandIo io)
    {
        var model = IsingModel.Create(options.Size, options.Ordered, new Random(options.Seed));
        model.Run(options.Sweeps, options.Temperature);
        foreach (var line in model.Render())
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"T = {options.Temperature:0.###} (critical {IsingModel.CriticalTemperature:0.###}), {options.Sweeps} sweeps: magnetisation {model.Magnetisation:0.###}, energy per spin {model.EnergyPerSpin:0.###}  (# up, . down)"));
        return ExitCode.Success;
    }
}
