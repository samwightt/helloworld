using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Codecs;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon codec</c>: encodes a file or standard input as Base64, URL-safe Base64, hexadecimal, binary or percent-encoding, or decodes it back with <c>--decode</c>.
/// </summary>
internal sealed class CodecSubcommand : TextInputSubcommand<(CodecFormat Format, bool Decode)>
{
    private const string Format = "--format";
    private const string Decode = "--decode";

    private static readonly NamedChoices<CodecFormat> Formats =
        new("format", ("base64", CodecFormat.Base64), ("base64url", CodecFormat.Base64Url), ("hex", CodecFormat.Hex), ("binary", CodecFormat.Binary), ("url", CodecFormat.Url));

    /// <inheritdoc />
    public override string Name => "codec";

    /// <inheritdoc />
    public override string Summary => "Encode or decode text as base64, base64url, hex, binary or percent-encoding.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon codec [<file> | -] [{Format} {Formats.Usage}] [{Decode}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Format];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Decode];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (CodecFormat Format, bool Decode) options, out string? problem)
    {
        options = (CodecFormat.Base64, parsed.Has(Decode));
        if (!Formats.TryResolve(parsed, Format, CodecFormat.Base64, out var format, out problem))
        {
            return false;
        }

        options = (format, options.Decode);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((CodecFormat Format, bool Decode) options, string text, SubcommandIo io)
    {
        try
        {
            if (options.Decode)
            {
                io.Out.Write(TextCodec.Decode(text.Trim(), options.Format));
            }
            else
            {
                io.Out.WriteLine(TextCodec.Encode(text.TrimEnd('\r', '\n'), options.Format));
            }
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        return ExitCode.Success;
    }
}
