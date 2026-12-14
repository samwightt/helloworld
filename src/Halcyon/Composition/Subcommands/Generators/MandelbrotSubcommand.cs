using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon mandelbrot</c>: draws the Mandelbrot set in text, with a size, a centre, a zoom and an iteration limit to explore it.
/// </summary>
internal sealed class MandelbrotSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Real = "--real";
    private const string Imaginary = "--imaginary";
    private const string Zoom = "--zoom";
    private const string Iterations = "--iterations";

    /// <inheritdoc />
    public string Name => "mandelbrot";

    /// <inheritdoc />
    public string Summary => "Draw the Mandelbrot set in text; pick a centre and zoom to explore it.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon mandelbrot [{Width} <n>] [{Height} <n>] [{Real} <x>] [{Imaginary} <y>] [{Zoom} <factor>] [{Iterations} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Height, Real, Imaginary, Zoom, Iterations], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Width, Mandelbrot.LeastSize, Mandelbrot.MostSize, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Mandelbrot.LeastSize, Mandelbrot.MostSize, 24, out var height, out problem)
            || !parsed.TryGetBoundedDouble(Real, -10, 10, -0.5, out var real, out problem)
            || !parsed.TryGetBoundedDouble(Imaginary, -10, 10, 0, out var imaginary, out problem)
            || !parsed.TryGetBoundedDouble(Zoom, 0.1, 1e12, 1, out var zoom, out problem)
            || !parsed.TryGetBoundedNumber(Iterations, Mandelbrot.LeastIterations, Mandelbrot.MostIterations, 100, out var iterations, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        io.Out.WriteLine(Mandelbrot.Render(width, height, real, imaginary, zoom, iterations));
        return ExitCode.Success;
    }
}
