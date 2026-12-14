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

    private static readonly (string Name, CodecFormat Format)[] Formats =
        [("base64", CodecFormat.Base64), ("base64url", CodecFormat.Base64Url), ("hex", CodecFormat.Hex), ("binary", CodecFormat.Binary), ("url", CodecFormat.Url)];

    /// <inheritdoc />
    public string Name => "codec";

    /// <inheritdoc />
    public string Summary => "Encode or decode text as base64, base64url, hex, binary or percent-encoding.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon codec [<file> | -] [{Format} {string.Join("|", Formats.Select(format => format.Name))}] [{Decode}]";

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

        var format = CodecFormat.Base64;
        if (parsed.TryGet(Format, out var name))
        {
            var found = Formats.Where(candidate => candidate.Name == name.ToLowerInvariant()).ToList();
            if (found.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, $"Unknown format '{name}'. Choose one of: {string.Join(", ", Formats.Select(candidate => candidate.Name))}.");
            }

            format = found[0].Format;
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
