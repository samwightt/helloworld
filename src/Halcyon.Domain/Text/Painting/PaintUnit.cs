namespace Halcyon.Domain.Text.Painting;

/// <summary>How much text gets one colour from <see cref="TextPainter" />.</summary>
internal enum PaintUnit
{
    /// <summary>Each visible character has its own colour.</summary>
    Characters,

    /// <summary>Each word (run of non-whitespace) has its own colour.</summary>
    Words,

    /// <summary>Each line has its own colour.</summary>
    Lines,
}
