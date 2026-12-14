using Halcyon.Domain.Ciphers;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>Chooses a cipher by its name; shared by <c>halcyon cipher</c> and the Lua <c>halcyon.cipher</c> function so both offer the same methods.</summary>
internal static class CipherFactory
{
    /// <summary>The method names, in the order they are documented.</summary>
    public static IReadOnlyList<string> Methods { get; } = ["caesar", "rot13", "atbash", "vigenere", "morse"];

    /// <summary>Builds a cipher.</summary>
    /// <param name="method">One of <see cref="Methods"/>.</param>
    /// <param name="shift">The shift for <c>caesar</c>.</param>
    /// <param name="key">The key word for <c>vigenere</c>; <see langword="null"/> when none was given.</param>
    /// <returns>The cipher.</returns>
    /// <exception cref="ArgumentException">The method is unknown, or <c>vigenere</c> has no valid key.</exception>
    public static ITextCipher Create(string method, int shift, string? key) => method switch
    {
        "caesar" => new ShiftCipher(shift),
        "rot13" => new ShiftCipher(13),
        "atbash" => new AtbashCipher(),
        "vigenere" => new VigenereCipher(key ?? throw new ArgumentException("vigenere needs a key word.")),
        "morse" => new MorseCode(),
        _ => throw new ArgumentException($"Unknown method '{method}'. Choose one of: {string.Join(", ", Methods)}."),
    };
}
