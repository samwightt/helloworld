using System.Text;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Markdown;

/// <summary>Converts a small, common subset of Markdown (headings, paragraphs, lists, quotes, fenced code, rules, and inline code, bold, italic and links) to another format.</summary>
internal static partial class MarkdownConverter
{
    /// <summary>Parses a document into blocks.</summary>
    /// <param name="markdown">The Markdown text.</param>
    /// <returns>The blocks in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="markdown" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<MarkdownBlock> Parse(string markdown)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        var blocks = new List<MarkdownBlock>();
        var paragraph = new List<string>();
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                Flush(blocks, paragraph);
                var code = new List<string>();
                for (index++; index < lines.Length && !lines[index].TrimStart().StartsWith("```", StringComparison.Ordinal); index++)
                {
                    code.Add(lines[index]);
                }

                blocks.Add(new MarkdownBlock.Code(code));
            }
            else if (line.Trim().Length == 0)
            {
                Flush(blocks, paragraph);
            }
            else if (RulePattern().IsMatch(line))
            {
                Flush(blocks, paragraph);
                blocks.Add(new MarkdownBlock.Rule());
            }
            else if (HeadingPattern().Match(line) is { Success: true } heading)
            {
                Flush(blocks, paragraph);
                blocks.Add(new MarkdownBlock.Heading(heading.Groups[1].Length, heading.Groups[2].Value.Trim()));
            }
            else if (line.StartsWith('>'))
            {
                Flush(blocks, paragraph);
                var quote = new List<string>();
                for (; index < lines.Length && lines[index].StartsWith('>'); index++)
                {
                    quote.Add(lines[index][1..].Trim());
                }

                index--;
                blocks.Add(new MarkdownBlock.Quote(string.Join(' ', quote)));
            }
            else if (ItemPattern().IsMatch(line))
            {
                Flush(blocks, paragraph);
                var ordered = char.IsDigit(line.TrimStart()[0]);
                var items = new List<string>();
                for (; index < lines.Length && ItemPattern().Match(lines[index]) is { Success: true } item && char.IsDigit(lines[index].TrimStart()[0]) == ordered; index++)
                {
                    items.Add(item.Groups[1].Value.Trim());
                }

                index--;
                blocks.Add(new MarkdownBlock.ListBlock(ordered, items));
            }
            else
            {
                paragraph.Add(line.Trim());
            }
        }

        Flush(blocks, paragraph);
        return blocks;
    }

    /// <summary>Converts a document.</summary>
    /// <param name="markdown">The Markdown text.</param>
    /// <param name="renderer">The output format.</param>
    /// <returns>The converted blocks separated by blank lines.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    public static string Convert(string markdown, IMarkdownRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        var rendered = Parse(markdown).Select(block => block switch
        {
            MarkdownBlock.Heading heading => renderer.Heading(heading.Level, Inline(heading.Text, renderer)),
            MarkdownBlock.Paragraph paragraph => renderer.Paragraph(Inline(paragraph.Text, renderer)),
            MarkdownBlock.Quote quote => renderer.Quote(Inline(quote.Text, renderer)),
            MarkdownBlock.Code code => renderer.Code(code.Lines),
            MarkdownBlock.ListBlock list => renderer.List(list.Ordered, list.Items.Select(item => Inline(item, renderer)).ToArray()),
            _ => renderer.Rule(),
        });
        return string.Join("\n\n", rendered);
    }

    private static void Flush(List<MarkdownBlock> blocks, List<string> paragraph)
    {
        if (paragraph.Count > 0)
        {
            blocks.Add(new MarkdownBlock.Paragraph(string.Join(' ', paragraph)));
            paragraph.Clear();
        }
    }

    private static string Inline(string text, IMarkdownRenderer renderer)
    {
        var result = new StringBuilder();
        var last = 0;
        foreach (Match match in InlinePattern().Matches(text))
        {
            result.Append(renderer.Text(text[last..match.Index]));
            result.Append(
                match.Groups[1].Success ? renderer.CodeSpan(match.Groups[1].Value)
                : match.Groups[2].Success ? renderer.Bold(match.Groups[2].Value)
                : match.Groups[3].Success ? renderer.Italic(match.Groups[3].Value)
                : renderer.Link(match.Groups[4].Value, match.Groups[5].Value));
            last = match.Index + match.Length;
        }

        result.Append(renderer.Text(text[last..]));
        return result.ToString();
    }

    [GeneratedRegex(@"^\s{0,3}(-{3,}|\*{3,}|_{3,})\s*$")]
    private static partial Regex RulePattern();

    [GeneratedRegex(@"^(#{1,6})\s+(.*)$")]
    private static partial Regex HeadingPattern();

    [GeneratedRegex(@"^\s*(?:[-*+]|\d+[.)])\s+(.*)$")]
    private static partial Regex ItemPattern();

    [GeneratedRegex(@"`([^`]+)`|\*\*(.+?)\*\*|\*(.+?)\*|\[([^\]]+)\]\(([^)\s]+)\)")]
    private static partial Regex InlinePattern();
}
