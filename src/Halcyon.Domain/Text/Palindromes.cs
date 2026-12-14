namespace Halcyon.Domain.Text;

/// <summary>Decides whether a name reads the same backwards as forwards, like <c>Ada</c> or <c>Anna</c>.</summary>
internal static class Palindromes
{
    /// <summary>Says whether some text is a palindrome, looking only at its letters and digits and ignoring case.</summary>
    /// <param name="text">The text, such as a name.</param>
    /// <returns><see langword="true"/> when it has at least two letters or digits and they read the same in both directions (<c>Ada</c>, <c>Never odd or even</c>); a single character is not counted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool Is(string text)
    {
        var characters = Argument.NotNull(text, typeof(Palindromes)).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray();
        return characters.Length >= 2 && characters.SequenceEqual(characters.Reverse());
    }
}
