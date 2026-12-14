namespace Halcyon.Domain.Analysis;

/// <summary>What <see cref="FrequencyCounter" /> counts.</summary>
internal enum FrequencyUnit
{
    /// <summary>Every visible character, punctuation and digits included.</summary>
    Characters,

    /// <summary>Letters only.</summary>
    Letters,

    /// <summary>Words, as <see cref="Halcyon.Domain.Text.Tokenizing.WordTokenizer" /> reads them.</summary>
    Words,

    /// <summary>Whole non-blank lines.</summary>
    Lines,

    /// <summary>Pairs of neighbouring letters inside words (the "th" of "the").</summary>
    Pairs,
}
