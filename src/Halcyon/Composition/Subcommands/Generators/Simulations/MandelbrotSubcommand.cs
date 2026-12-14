using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon mandelbrot</c>: draws the Mandelbrot set in text, with a size, a centre, a zoom and an iteration limit to explore it.
/// </summary>
internal sealed class MandelbrotSubcommand : OptionsSubcommand<(int Width, int Height, double Real, double Imaginary, double Zoom, int Iterations)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Real = "--real";
    private const string Imaginary = "--imaginary";
    private const string Zoom = "--zoom";
    private const string Iterations = "--iterations";

    /// <inheritdoc />
    public override string Name => "mandelbrot";

    /// <inheritdoc />
    public override string Summary => "Draw the Mandelbrot set in text; pick a centre and zoom to explore it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon mandelbrot [{Width} <n>] [{Height} <n>] [{Real} <x>] [{Imaginary} <y>] [{Zoom} <factor>] [{Iterations} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Real, Imaginary, Zoom, Iterations];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, double Real, double Imaginary, double Zoom, int Iterations) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, Mandelbrot.LeastSize, Mandelbrot.MostSize, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Mandelbrot.LeastSize, Mandelbrot.MostSize, 24, out var height, out problem)
            || !parsed.TryGetBoundedDouble(Real, -10, 10, -0.5, out var real, out problem)
            || !parsed.TryGetBoundedDouble(Imaginary, -10, 10, 0, out var imaginary, out problem)
            || !parsed.TryGetBoundedDouble(Zoom, 0.1, 1e12, 1, out var zoom, out problem)
            || !parsed.TryGetBoundedNumber(Iterations, Mandelbrot.LeastIterations, Mandelbrot.MostIterations, 100, out var iterations, out problem))
        {
            return false;
        }

        options = (width, height, real, imaginary, zoom, iterations);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, double Real, double Imaginary, double Zoom, int Iterations) options, SubcommandIo io)
    {
        io.Out.WriteLine(Mandelbrot.Render(options.Width, options.Height, options.Real, options.Imaginary, options.Zoom, options.Iterations));
        return ExitCode.Success;
    }
}
