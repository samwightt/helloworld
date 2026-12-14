using Halcyon.Domain.Ciphers;
using Halcyon.Domain.Text.Codecs;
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
        new("cryptogram", Cryptogram),
    ];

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
