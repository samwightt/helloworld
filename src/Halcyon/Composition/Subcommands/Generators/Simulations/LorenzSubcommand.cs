using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon lorenz</c>: integrates the Lorenz system and draws its butterfly-shaped strange attractor.</summary>
internal sealed class LorenzSubcommand : OptionsSubcommand<(double Sigma, double Rho, double Beta, double Dt, int Steps, LorenzPlane Plane, int Width, int Height)>
{
    private const string Sigma = "--sigma";
    private const string Rho = "--rho";
    private const string Beta = "--beta";
    private const string Dt = "--dt";
    private const string Steps = "--steps";
    private const string Plane = "--plane";
    private const string Width = "--width";
    private const string Height = "--height";

    private static readonly NamedChoices<LorenzPlane> Planes = new("plane", ("xz", LorenzPlane.XZ), ("xy", LorenzPlane.XY), ("yz", LorenzPlane.YZ));

    /// <inheritdoc />
    public override string Name => "lorenz";

    /// <inheritdoc />
    public override string Summary => "Integrate the chaotic Lorenz system and draw its butterfly attractor.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon lorenz [{Sigma} <n>] [{Rho} <n>] [{Beta} <n>] [{Dt} <n>] [{Steps} <n>] [{Plane} {Planes.Usage}] [{Width} <n>] [{Height} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Sigma, Rho, Beta, Dt, Steps, Plane, Width, Height];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Sigma, double Rho, double Beta, double Dt, int Steps, LorenzPlane Plane, int Width, int Height) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Sigma, -1000, 1000, 10, out var sigma, out problem)
            || !parsed.TryGetBoundedDouble(Rho, -1000, 1000, 28, out var rho, out problem)
            || !parsed.TryGetBoundedDouble(Beta, -1000, 1000, 8.0 / 3, out var beta, out problem)
            || !parsed.TryGetBoundedDouble(Dt, 0.0001, 0.05, 0.01, out var dt, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 0, LorenzAttractor.MostSteps, 30_000, out var steps, out problem)
            || !Planes.TryResolve(parsed, Plane, LorenzPlane.XZ, out var plane, out problem)
            || !parsed.TryGetBoundedNumber(Width, LorenzAttractor.LeastSide, LorenzAttractor.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, LorenzAttractor.LeastSide, LorenzAttractor.MostSide, 30, out var height, out problem))
        {
            return false;
        }

        options = (sigma, rho, beta, dt, steps, plane, width, height);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Sigma, double Rho, double Beta, double Dt, int Steps, LorenzPlane Plane, int Width, int Height) options, SubcommandIo io)
    {
        try
        {
            var attractor = LorenzAttractor.Integrate(options.Sigma, options.Rho, options.Beta, options.Steps, options.Dt);
            foreach (var line in attractor.Render(options.Plane, options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon lorenz: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
