namespace Halcyon.Domain.Text.Scrambling;

/// <summary>How <see cref="Scrambler" /> mixes text up.</summary>
internal enum ScrambleMode
{
    /// <summary>Shuffle the middle letters of each word, keeping its first and last letters, so the text stays readable.</summary>
    Inner,

    /// <summary>Shuffle all the letters of each word.</summary>
    Letters,

    /// <summary>Shuffle the words among their places, leaving spaces and punctuation where they are.</summary>
    Words,
}
