using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Codecs;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon codec</c>: encodes a file or standard input as Base64, URL-safe Base64, hexadecimal, binary or percent-encoding, or decodes it back with <c>--decode</c>.
/// </summary>
internal sealed class CodecSubcommand : ISubcommand
{
    private const string Format = "--format";
    private const string Decode = "--decode";

    private static readonly NamedChoices<CodecFormat> Formats =
        new("format", ("base64", CodecFormat.Base64), ("base64url", CodecFormat.Base64Url), ("hex", CodecFormat.Hex), ("binary", CodecFormat.Binary), ("url", CodecFormat.Url));

    /// <inheritdoc />
    public string Name => "codec";

    /// <inheritdoc />
    public string Summary => "Encode or decode text as base64, base64url, hex, binary or percent-encoding.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon codec [<file> | -] [{Format} {Formats.Usage}] [{Decode}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Format], [Decode], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Formats.TryResolve(parsed, Format, CodecFormat.Base64, out var format, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            if (parsed.Has(Decode))
            {
                io.Out.Write(TextCodec.Decode(text.Trim(), format));
            }
            else
            {
                io.Out.WriteLine(TextCodec.Encode(text.TrimEnd('\r', '\n'), format));
            }
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        return ExitCode.Success;
    }
}
