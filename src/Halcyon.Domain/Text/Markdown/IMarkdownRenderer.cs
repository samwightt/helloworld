namespace Halcyon.Domain.Text.Markdown;

/// <summary>Turns the parts of a parsed Markdown document into one output format.</summary>
internal interface IMarkdownRenderer
{
    /// <summary>Renders a heading.</summary>
    /// <param name="level">The level, 1 to 6.</param>
    /// <param name="inline">The already-rendered heading text.</param>
    /// <returns>The rendered heading, possibly over several lines.</returns>
    string Heading(int level, string inline);

    /// <summary>Renders a paragraph.</summary>
    /// <param name="inline">The already-rendered text.</param>
    /// <returns>The rendered paragraph.</returns>
    string Paragraph(string inline);

    /// <summary>Renders a block quote.</summary>
    /// <param name="inline">The already-rendered text.</param>
    /// <returns>The rendered quote.</returns>
    string Quote(string inline);

    /// <summary>Renders a code block.</summary>
    /// <param name="lines">The raw lines of code.</param>
    /// <returns>The rendered block.</returns>
    string Code(IReadOnlyList<string> lines);

    /// <summary>Renders a list.</summary>
    /// <param name="ordered"><see langword="true" /> for a numbered list.</param>
    /// <param name="items">The already-rendered items.</param>
    /// <returns>The rendered list.</returns>
    string List(bool ordered, IReadOnlyList<string> items);

    /// <summary>Renders a horizontal rule.</summary>
    /// <returns>The rendered rule.</returns>
    string Rule();

    /// <summary>Renders plain text inside a line.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text, escaped if the format needs it.</returns>
    string Text(string text);

    /// <summary>Renders a code span.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The rendered span.</returns>
    string CodeSpan(string code);

    /// <summary>Renders strong emphasis.</summary>
    /// <param name="text">The emphasised text.</param>
    /// <returns>The rendered span.</returns>
    string Bold(string text);

    /// <summary>Renders emphasis.</summary>
    /// <param name="text">The emphasised text.</param>
    /// <returns>The rendered span.</returns>
    string Italic(string text);

    /// <summary>Renders a link.</summary>
    /// <param name="text">The link text.</param>
    /// <param name="target">The address it points to.</param>
    /// <returns>The rendered link.</returns>
    string Link(string text, string target);
}
