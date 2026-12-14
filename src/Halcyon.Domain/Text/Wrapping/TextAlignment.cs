namespace Halcyon.Domain.Text.Wrapping;

/// <summary>How <see cref="TextWrapper" /> places each wrapped line within the width.</summary>
internal enum TextAlignment
{
    /// <summary>Lines start at the left edge and are ragged on the right.</summary>
    Left,

    /// <summary>Lines are padded on the left so they end at the right edge.</summary>
    Right,

    /// <summary>Lines are padded on both sides so they sit in the middle.</summary>
    Center,

    /// <summary>Spaces are spread between the words so every line but the last of a paragraph fills the width exactly.</summary>
    Justify,
}
