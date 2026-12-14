using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon schelling</c>: simulates Schelling's segregation model and draws the neighbourhoods that emerge.</summary>
internal sealed class SchellingSubcommand : OptionsSubcommand<(int Size, double Vacancy, double Tolerance, int Rounds, int Seed)>
{
    private const string Size = "--size";
    private const string Vacancy = "--vacancy";
    private const string Tolerance = "--tolerance";
    private const string Rounds = "--rounds";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "schelling";

    /// <inheritdoc />
    public override string Summary => "Simulate Schelling's segregation model: mild preferences for like neighbours sort a mixed grid.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon schelling [{Size} <n>] [{Vacancy} <0.02-0.9>] [{Tolerance} <0-1>] [{Rounds} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Vacancy, Tolerance, Rounds, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, double Vacancy, double Tolerance, int Rounds, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, SchellingModel.LeastSize, SchellingModel.MostSize, 30, out var size, out problem)
            || !parsed.TryGetBoundedDouble(Vacancy, 0.02, 0.9, 0.1, out var vacancy, out problem)
            || !parsed.TryGetBoundedDouble(Tolerance, 0, 1, 0.4, out var tolerance, out problem)
            || !parsed.TryGetBoundedNumber(Rounds, 0, SchellingModel.MostRounds, 100, out var rounds, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (size, vacancy, tolerance, rounds, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, double Vacancy, double Tolerance, int Rounds, int Seed) options, SubcommandIo io)
    {
        var model = SchellingModel.Create(options.Size, options.Vacancy, new Random(options.Seed));
        var before = model.Segregation;
        var ran = model.Run(options.Rounds, options.Tolerance);
        foreach (var line in model.Render())
        {
            io.Out.WriteLine(line);
        }

        string Percent(double share) => (share * 100).ToString("0", CultureInfo.InvariantCulture) + "%";
        io.Out.WriteLine($"{ran} rounds at tolerance {options.Tolerance.ToString("0.##", CultureInfo.InvariantCulture)}: {Percent(model.ContentShare(options.Tolerance))} content; like neighbours {Percent(before)} -> {Percent(model.Segregation)}  (X and O residents, . empty)");
        return ExitCode.Success;
    }
}
