using Halcyon.Domain.Ciphers;
using Halcyon.Domain.Text.Barcodes;
using Halcyon.Domain.Text.Codecs;
using Halcyon.Domain.Text.Compression;
using Halcyon.Domain.Text.RunLength;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that convert text to and from another representation: the Lua counterparts of <c>codec</c> and <c>rle</c>.</summary>
internal static class LuaEncodingFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("codec", args => Convert(() => Flag(args, 2)
            ? TextCodec.Decode(Text(args, 1), Choice<CodecFormat>(args, 0, CodecFormat.Base64))
            : TextCodec.Encode(Text(args, 1), Choice<CodecFormat>(args, 0, CodecFormat.Base64)))),
        new("rle", args => Convert(() => Flag(args, 1) ? RunLengthCodec.Decode(Text(args, 0)) : RunLengthCodec.Encode(Text(args, 0)))),
        new("bwt", args => Convert(() => Flag(args, 1) ? Unbwt(Text(args, 0)) : Bwt(Text(args, 0)))),
        new("mtf", args => Convert(() => Flag(args, 1) ? Unmtf(Text(args, 0)) : Mtf(Text(args, 0)))),
        new("lzw", args => Convert(() => Flag(args, 1) ? Unlzw(Text(args, 0)) : string.Join(' ', LzwCodec.Encode(System.Text.Encoding.UTF8.GetBytes(Text(args, 0))).Select(step => step.Code)))),
        new("hamming", args => Convert(() => Flag(args, 1) ? Unhamming(Text(args, 0)) : Hamming(args))),
        new("cryptogram", Cryptogram),
        new("barcode", args => Convert(() => string.Join('\n', Code39.Render(Text(args, 0), CountOr(args, 1, 1), CountOr(args, 2, 5), Flag(args, 3) ? '#' : '█')))),
        new("barcode_read", args => Convert(() => Code39Reader.Read(Text(args, 0)))),
    ];

    private static string Bwt(string text)
    {
        var (last, row) = BurrowsWheelerTransform.Encode(text);
        return $"{row}:{last}";
    }

    private static string Unbwt(string text)
    {
        var colon = text.IndexOf(':', StringComparison.Ordinal);
        return colon < 1 || !int.TryParse(text[..colon], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var row)
            ? throw new FormatException("expected row:text, such as 3:nnbaaa")
            : BurrowsWheelerTransform.Decode(text[(colon + 1)..], row);
    }

    private static string Mtf(string text) => string.Join(' ', MoveToFront.Encode(System.Text.Encoding.UTF8.GetBytes(text)));

    private static string Unmtf(string text) =>
        System.Text.Encoding.UTF8.GetString(MoveToFront.Decode([.. text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => int.TryParse(word, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var position) ? position : throw new FormatException($"'{word}' is not a number from 0 to 255"))]));

    private static string Unlzw(string text) =>
        System.Text.Encoding.UTF8.GetString(LzwCodec.Decode([.. text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => int.TryParse(word, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var code) ? code : throw new FormatException($"'{word}' is not a code"))]));

    private static string Hamming(IReadOnlyList<object?> args)
    {
        var words = HammingCode.Encode(System.Text.Encoding.UTF8.GetBytes(Text(args, 0)));
        var damaged = CountOr(args, 2, 0);
        return string.Join(' ', damaged > 0 ? HammingCode.Damage(words, damaged, new Random(Seed(args, 3))) : words);
    }

    private static string Unhamming(string text) =>
        System.Text.Encoding.UTF8.GetString(HammingCode.Decode(text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Data);

    private static object? Cryptogram(IReadOnlyList<object?> args)
    {
        var text = Text(args, 0);
        var cipher = args.Count > 1 && args[1] is string key ? new SubstitutionCipher(key) : new SubstitutionCipher(SubstitutionCipher.RandomKey(new Random(Seed(args, 1))));
        return Flag(args, 2) ? cipher.Decode(text) : cipher.Encode(text);
    }

    private static object? Convert(Func<string> conversion)
    {
        try
        {
            return conversion();
        }
        catch (FormatException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }
}
