namespace Halcyon.Domain.Text.Spelling;

/// <summary>A word that is not in the dictionary.</summary>
/// <param name="Line">The 1-based line the word is on.</param>
/// <param name="Column">The 1-based column where it starts.</param>
/// <param name="Word">The word as written.</param>
/// <param name="Suggestions">Dictionary words that are close to it, nearest first (possibly none).</param>
internal sealed record Misspelling(int Line, int Column, string Word, IReadOnlyList<string> Suggestions);
