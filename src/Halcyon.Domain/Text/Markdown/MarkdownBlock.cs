namespace Halcyon.Domain.Text.Markdown;

/// <summary>A block of a Markdown document.</summary>
internal abstract record MarkdownBlock
{
    /// <summary>A heading.</summary>
    /// <param name="Level">The level, 1 to 6.</param>
    /// <param name="Text">The heading text, with inline markup still in it.</param>
    internal sealed record Heading(int Level, string Text) : MarkdownBlock;

    /// <summary>A paragraph.</summary>
    /// <param name="Text">The lines of the paragraph joined by spaces, with inline markup still in it.</param>
    internal sealed record Paragraph(string Text) : MarkdownBlock;

    /// <summary>A block quote.</summary>
    /// <param name="Text">The quoted lines joined by spaces, with inline markup still in it.</param>
    internal sealed record Quote(string Text) : MarkdownBlock;

    /// <summary>A fenced code block.</summary>
    /// <param name="Lines">The lines between the fences, untouched.</param>
    internal sealed record Code(IReadOnlyList<string> Lines) : MarkdownBlock;

    /// <summary>A bulleted or numbered list.</summary>
    /// <param name="Ordered"><see langword="true" /> for a numbered list.</param>
    /// <param name="Items">The items, with inline markup still in them.</param>
    internal sealed record ListBlock(bool Ordered, IReadOnlyList<string> Items) : MarkdownBlock;

    /// <summary>A horizontal rule.</summary>
    internal sealed record Rule : MarkdownBlock;
}
