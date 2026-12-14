using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon newton</c>: draws the Newton fractal of <c>z^n - 1</c>, colouring each point by the root Newton's method finds from there.</summary>
internal sealed class NewtonSubcommand : OptionsSubcommand<(int Degree, int Width, int Height, double Relaxation, double Real, double Imaginary, double Zoom)>
{
    private const string Degree = "--degree";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Relaxation = "--relaxation";
    private const string Real = "--real";
    private const string Imaginary = "--imaginary";
    private const string Zoom = "--zoom";

    /// <inheritdoc />
    public override string Name => "newton";

    /// <inheritdoc />
    public override string Summary => "Draw the Newton fractal of z^n - 1: which root does Newton's method find from each point?";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon newton [{Degree} <2-8>] [{Relaxation} <a>] [{Real} <x>] [{Imaginary} <y>] [{Zoom} <factor>] [{Width} <n>] [{Height} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Degree, Width, Height, Relaxation, Real, Imaginary, Zoom];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Degree, int Width, int Height, double Relaxation, double Real, double Imaginary, double Zoom) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Degree, NewtonFractal.LeastDegree, NewtonFractal.MostDegree, 3, out var degree, out problem)
            || !parsed.TryGetBoundedNumber(Width, NewtonFractal.LeastSize, NewtonFractal.MostSize, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, NewtonFractal.LeastSize, NewtonFractal.MostSize, 28, out var height, out problem)
            || !parsed.TryGetBoundedDouble(Relaxation, 0.01, 3, 1, out var relaxation, out problem)
            || !parsed.TryGetBoundedDouble(Real, -10, 10, 0, out var real, out problem)
            || !parsed.TryGetBoundedDouble(Imaginary, -10, 10, 0, out var imaginary, out problem)
            || !parsed.TryGetBoundedDouble(Zoom, 0.1, 1e6, 1, out var zoom, out problem))
        {
            return false;
        }

        options = (degree, width, height, relaxation, real, imaginary, zoom);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Degree, int Width, int Height, double Relaxation, double Real, double Imaginary, double Zoom) options, SubcommandIo io)
    {
        var fractal = NewtonFractal.Compute(options.Degree, options.Width, options.Height, options.Relaxation, options.Real, options.Imaginary, options.Zoom);
        foreach (var line in fractal.Render())
        {
            io.Out.WriteLine(line);
        }

        var shares = fractal.BasinShares();
        var roots = NewtonFractal.Roots(options.Degree);
        var legend = string.Join(", ", roots.Select((root, k) => string.Create(CultureInfo.InvariantCulture, $"{NewtonFractal.Glyphs[k]} = {root.Real:0.###}{(root.Imaginary < 0 ? '-' : '+')}{Math.Abs(root.Imaginary):0.###}i ({shares[k] * 100:0}%)")));
        io.Out.WriteLine($"z^{options.Degree} - 1: {legend}");
        return ExitCode.Success;
    }
}
