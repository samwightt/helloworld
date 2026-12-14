namespace Halcyon.Domain.Ciphers;

/// <summary>A reversible way of disguising text: whatever <see cref="Encode"/> writes, <see cref="Decode"/> turns back into the original.</summary>
internal interface ITextCipher
{
    /// <summary>Disguises text.</summary>
    /// <param name="text">The text to encode.</param>
    /// <returns>The encoded text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The cipher cannot handle a character of the text.</exception>
    string Encode(string text);

    /// <summary>Recovers the text <see cref="Encode"/> was given.</summary>
    /// <param name="text">The encoded text.</param>
    /// <returns>The original text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The text is not something this cipher could have written.</exception>
    string Decode(string text);
}
