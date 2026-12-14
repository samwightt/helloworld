using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon lzw</c>: LZW-compresses text into a line of dictionary codes, shows the dictionary growing with <c>--steps</c>, or decompresses with <c>--decode</c>.
/// </summary>
internal sealed class LzwSubcommand : TextInputSubcommand<(bool Decode, bool Steps)>
{
    private const string Decode = "--decode";
    private const string Steps = "--steps";

    /// <inheritdoc />
    public override string Name => "lzw";

    /// <inheritdoc />
    public override string Summary => "LZW-compress text into dictionary codes (watch the dictionary grow), or decompress it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon lzw [<file> | -] [{Decode} | {Steps}]   (codes are whitespace-separated numbers; up to {LzwCodec.MostBytes} bytes)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Decode, Steps];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Decode, bool Steps) options, out string? problem)
    {
        options = (parsed.Has(Decode), parsed.Has(Steps));
        problem = options.Decode && options.Steps ? $"{Decode} and {Steps} cannot be used together." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Decode, bool Steps) options, string text, SubcommandIo io)
    {
        try
        {
            return options.Decode ? RunDecode(text, io) : RunEncode(text.TrimEnd('\r', '\n'), options.Steps, io);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }
    }

    private static ExitCode RunEncode(string text, bool steps, SubcommandIo io)
    {
        var encoded = LzwCodec.Encode(System.Text.Encoding.UTF8.GetBytes(text));
        if (!steps)
        {
            io.Out.WriteLine(string.Join(' ', encoded.Select(step => step.Code)));
            return ExitCode.Success;
        }

        foreach (var step in encoded)
        {
            var learned = step.Learned is { } entry ? $"   learn {entry.Code} = '{Show(entry.Bytes)}'" : string.Empty;
            io.Out.WriteLine($"emit {step.Code} for '{Show(step.Phrase)}'{learned}");
        }

        return ExitCode.Success;
    }

    private ExitCode RunDecode(string text, SubcommandIo io)
    {
        var codes = new List<int>();
        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(word, NumberStyles.None, CultureInfo.InvariantCulture, out var code))
            {
                return SubcommandCatalog.Refuse(this, io, $"'{word}' is not a code (a whole number).");
            }

            codes.Add(code);
        }

        io.Out.WriteLine(System.Text.Encoding.UTF8.GetString(LzwCodec.Decode(codes)));
        return ExitCode.Success;
    }

    private static string Show(byte[] bytes) =>
        System.Text.Encoding.UTF8.GetString(bytes).Replace("\n", "\\n", StringComparison.Ordinal).Replace("\r", "\\r", StringComparison.Ordinal);
}
