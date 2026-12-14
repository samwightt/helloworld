using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon mtf</c>: move-to-front transforms text into a line of small numbers, or reverses it with <c>--decode</c>.
/// </summary>
internal sealed class MtfSubcommand : FlagTextSubcommand
{
    private const string Decode = "--decode";

    /// <inheritdoc />
    public override string Name => "mtf";

    /// <inheritdoc />
    public override string Summary => "Move-to-front transform text into small numbers (nnbaaa becomes 110 0 99 99 0 0), or reverse it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon mtf [<file> | -] [{Decode}]   (encodes the UTF-8 bytes; {Decode} reads whitespace-separated numbers from 0 to 255)";

    /// <inheritdoc />
    protected override string Flag => Decode;

    /// <inheritdoc />
    protected override ExitCode Execute(string text, bool decode, SubcommandIo io)
    {
        if (!decode)
        {
            io.Out.WriteLine(string.Join(' ', MoveToFront.Encode(System.Text.Encoding.UTF8.GetBytes(text.TrimEnd('\r', '\n')))));
            return ExitCode.Success;
        }

        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var positions = new List<int>(words.Length);
        foreach (var word in words)
        {
            if (!int.TryParse(word, NumberStyles.None, CultureInfo.InvariantCulture, out var position) || position > 255)
            {
                return SubcommandCatalog.Refuse(this, io, $"'{word}' is not a number from 0 to 255.");
            }

            positions.Add(position);
        }

        io.Out.WriteLine(System.Text.Encoding.UTF8.GetString(MoveToFront.Decode(positions)));
        return ExitCode.Success;
    }
}
