using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon ulam</c>: draws the Ulam spiral of prime numbers.</summary>
internal sealed class UlamSubcommand : OptionsSubcommand<(int Size, long Start)>
{
    private const string Size = "--size";
    private const string Start = "--start";

    /// <inheritdoc />
    public override string Name => "ulam";

    /// <inheritdoc />
    public override string Summary => "Draw the Ulam spiral: numbers in a square spiral with the primes picked out.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ulam [{Size} <n>] [{Start} <number>]   (size {UlamSpiral.LeastSize} to {UlamSpiral.MostSize}, default 31; the centre is {Start}, default 1)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Start];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, long Start) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, UlamSpiral.LeastSize, UlamSpiral.MostSize, 31, out var size, out problem))
        {
            return false;
        }

        var start = 1L;
        if (parsed.TryGet(Start, out var text) && (!long.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out start) || start < 1 || start > UlamSpiral.MostStart))
        {
            problem = $"{Start} needs a whole number from 1 to {UlamSpiral.MostStart}, not '{text}'.";
            return false;
        }

        options = (size, start);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, long Start) options, SubcommandIo io)
    {
        foreach (var line in UlamSpiral.Render(options.Size, options.Start, '#', '.'))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
