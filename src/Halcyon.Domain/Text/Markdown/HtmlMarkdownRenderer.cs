using System.Net;

namespace Halcyon.Domain.Text.Markdown;

/// <summary>Renders Markdown as HTML.</summary>
internal sealed class HtmlMarkdownRenderer : IMarkdownRenderer
{
    /// <inheritdoc />
    public string Heading(int level, string inline) => $"<h{level}>{inline}</h{level}>";

    /// <inheritdoc />
    public string Paragraph(string inline) => $"<p>{inline}</p>";

    /// <inheritdoc />
    public string Quote(string inline) => $"<blockquote>{inline}</blockquote>";

    /// <inheritdoc />
    public string Code(IReadOnlyList<string> lines) => $"<pre><code>{WebUtility.HtmlEncode(string.Join('\n', lines))}</code></pre>";

    /// <inheritdoc />
    public string List(bool ordered, IReadOnlyList<string> items)
    {
        var tag = ordered ? "ol" : "ul";
        return $"<{tag}>\n{string.Join('\n', items.Select(item => $"<li>{item}</li>"))}\n</{tag}>";
    }

    /// <inheritdoc />
    public string Rule() => "<hr>";

    /// <inheritdoc />
    public string Text(string text) => WebUtility.HtmlEncode(text);

    /// <inheritdoc />
    public string CodeSpan(string code) => $"<code>{WebUtility.HtmlEncode(code)}</code>";

    /// <inheritdoc />
    public string Bold(string text) => $"<strong>{WebUtility.HtmlEncode(text)}</strong>";

    /// <inheritdoc />
    public string Italic(string text) => $"<em>{WebUtility.HtmlEncode(text)}</em>";

    /// <inheritdoc />
    public string Link(string text, string target) => $"<a href=\"{WebUtility.HtmlEncode(target)}\">{WebUtility.HtmlEncode(text)}</a>";
}
