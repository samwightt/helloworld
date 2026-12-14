using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.BurrowsWheeler;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon bwt</c>: applies the Burrows–Wheeler transform to one line of text, writing <c>row:transformed</c>, or reverses it with <c>--decode</c>.
/// </summary>
internal sealed class BwtSubcommand : FlagTextSubcommand
{
    private const string Decode = "--decode";

    /// <inheritdoc />
    public override string Name => "bwt";

    /// <inheritdoc />
    public override string Summary => "Burrows-Wheeler transform a line of text (banana becomes 3:nnbaaa), or reverse it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bwt [<file> | -] [{Decode}]   (one line of up to {BurrowsWheelerTransform.MostLength} characters; the output is row:text)";

    /// <inheritdoc />
    protected override string Flag => Decode;

    /// <inheritdoc />
    protected override ExitCode Execute(string text, bool decode, SubcommandIo io)
    {
        var line = text.TrimEnd('\r', '\n');
        try
        {
            if (decode)
            {
                var colon = line.IndexOf(':', StringComparison.Ordinal);
                if (colon < 1 || !int.TryParse(line[..colon], NumberStyles.None, CultureInfo.InvariantCulture, out var row))
                {
                    return SubcommandCatalog.Refuse(this, io, "Expected row:text, such as 3:nnbaaa.");
                }

                io.Out.WriteLine(BurrowsWheelerTransform.Decode(line[(colon + 1)..], row));
                return ExitCode.Success;
            }

            if (line.Contains('\n', StringComparison.Ordinal))
            {
                return SubcommandCatalog.Refuse(this, io, "Give a single line of text.");
            }

            var (last, index) = BurrowsWheelerTransform.Encode(line);
            io.Out.WriteLine($"{index}:{last}");
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception is ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }
    }
}
