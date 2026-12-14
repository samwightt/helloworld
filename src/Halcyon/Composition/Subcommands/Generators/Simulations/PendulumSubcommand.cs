using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon pendulum</c>: simulates a chaotic double pendulum and draws the path of its lower mass.</summary>
internal sealed class PendulumSubcommand : OptionsSubcommand<(double First, double Second, double Seconds, double? Twin, int Width, int Height)>
{
    private const string First = "--first";
    private const string Second = "--second";
    private const string Seconds = "--seconds";
    private const string Twin = "--twin";
    private const string Width = "--width";
    private const string Height = "--height";

    /// <inheritdoc />
    public override string Name => "pendulum";

    /// <inheritdoc />
    public override string Summary => "Simulate a chaotic double pendulum and draw its path, optionally beside a near-identical twin.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon pendulum [{First} <degrees>] [{Second} <degrees>] [{Seconds} <n>] [{Twin} <degrees>] [{Width} <n>] [{Height} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [First, Second, Seconds, Twin, Width, Height];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double First, double Second, double Seconds, double? Twin, int Width, int Height) options, out string? problem)
    {
        options = default;
        double? twin = null;
        if (!parsed.TryGetBoundedDouble(First, -360, 360, 120, out var first, out problem)
            || !parsed.TryGetBoundedDouble(Second, -360, 360, -10, out var second, out problem)
            || !parsed.TryGetBoundedDouble(Seconds, 0.1, DoublePendulum.MostSeconds, 20, out var seconds, out problem)
            || !parsed.TryGetBoundedNumber(Width, DoublePendulum.LeastSide, DoublePendulum.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, DoublePendulum.LeastSide, DoublePendulum.MostSide, 28, out var height, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Twin, out _))
        {
            if (!parsed.TryGetBoundedDouble(Twin, 0.000001, 90, 0.001, out var offset, out problem))
            {
                return false;
            }

            twin = offset;
        }

        options = (first, second, seconds, twin, width, height);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double First, double Second, double Seconds, double? Twin, int Width, int Height) options, SubcommandIo io)
    {
        var pendulum = DoublePendulum.Release(options.First, options.Second, options.Seconds);
        var twin = options.Twin is { } offset ? DoublePendulum.Release(options.First + offset, options.Second, options.Seconds) : null;
        foreach (var line in pendulum.Render(options.Width, options.Height, twin))
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Seconds:0.##} s from {options.First:0.###}° and {options.Second:0.###}°  (o path, S start{(twin is null ? string.Empty : ", x twin")})"));
        if (twin is not null)
        {
            var diverged = pendulum.DivergenceTime(twin, 1);
            io.Out.WriteLine(diverged is { } time
                ? string.Create(CultureInfo.InvariantCulture, $"a {options.Twin:0.######}° difference grew to over 1 unit apart after {time:0.##} s")
                : string.Create(CultureInfo.InvariantCulture, $"the twin stayed within 1 unit for all {options.Seconds:0.##} s"));
        }

        return ExitCode.Success;
    }
}
