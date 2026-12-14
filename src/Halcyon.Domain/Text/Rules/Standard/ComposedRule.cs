using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule behind <see cref="TextRules.Composed"/>.</summary>
internal sealed class ComposedRule() : Named("Composed"), ITextRule
{
    /// <inheritdoc />
    /// <exception cref="ArgumentException">The text is not valid Unicode (for example a lone surrogate); the parameter is named "value".</exception>
    public string? Apply(string? text)
    {
        if (text is null)
        {
            return null;
        }

        try
        {
            return Normalizes(text) ? text : text.Normalize(System.Text.NormalizationForm.FormC);
        }
        catch (ArgumentException problem)
        {
            throw new ArgumentException($"Text must be valid Unicode. {problem.Message}{Locate(text)}", "value", problem);
        }
    }

    /// <summary>Tells whether text is already in form C, so the common case of plain text allocates nothing.</summary>
    /// <param name="text">The text to inspect.</param>
    /// <returns><see langword="true"/> when normalizing would change nothing.</returns>
    /// <exception cref="ArgumentException">The text is not valid Unicode.</exception>
    internal static bool Normalizes(string text) =>
        System.Text.Ascii.IsValid(text) || text.IsNormalized(System.Text.NormalizationForm.FormC);

    /// <summary>Finds the first unpaired surrogate, so a refusal can point at the bad character instead of the whole text.</summary>
    /// <param name="text">The text that failed to normalize.</param>
    /// <returns>A sentence naming the zero-based position, or nothing when no unpaired surrogate is found.</returns>
    internal static string Locate(string text)
    {
        for (var index = 0; index < text.Length; index++)
        {
            if (char.IsHighSurrogate(text[index]) && index + 1 < text.Length && char.IsLowSurrogate(text[index + 1]))
            {
                index++;
            }
            else if (char.IsSurrogate(text[index]))
            {
                return $" The first unpaired surrogate is at position {index}.";
            }
        }
        return string.Empty;
    }
}
