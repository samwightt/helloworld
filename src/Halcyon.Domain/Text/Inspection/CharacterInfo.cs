namespace Halcyon.Domain.Text.Inspection;

/// <summary>What <see cref="CharacterInspector" /> reports about one Unicode character.</summary>
/// <param name="CodePoint">The code point written the usual way, such as <c>U+00E9</c> (at least four hex digits).</param>
/// <param name="Display">How to show the character: itself, or an escape such as <c>\n</c> for controls and <c>␣</c> for a space.</param>
/// <param name="Category">The Unicode general category, such as <c>LowercaseLetter</c>.</param>
/// <param name="Utf8">The character's UTF-8 bytes in lower-case hex, separated by spaces.</param>
internal sealed record CharacterInfo(string CodePoint, string Display, string Category, string Utf8);
