using Halcyon.Domain.Text.Markdown;

namespace Halcyon.Tests.Domain.Text.Markdown;

public class MarkdownConverterTests
{
    private static string Html(string markdown) => MarkdownConverter.Convert(markdown, new HtmlMarkdownRenderer());

    private static string Plain(string markdown) => MarkdownConverter.Convert(markdown, new PlainMarkdownRenderer());

    [Fact]
    public void Parse_FindsEachKindOfBlock()
    {
        var blocks = MarkdownConverter.Parse("# Title\n\ntext\nmore\n\n- a\n- b\n\n1. x\n\n> quote\n\n---\n\n```\ncode\n```");

        Assert.Equal(
            [typeof(MarkdownBlock.Heading), typeof(MarkdownBlock.Paragraph), typeof(MarkdownBlock.ListBlock), typeof(MarkdownBlock.ListBlock), typeof(MarkdownBlock.Quote), typeof(MarkdownBlock.Rule), typeof(MarkdownBlock.Code)],
            blocks.Select(block => block.GetType()));
        Assert.Equal(new MarkdownBlock.Paragraph("text more"), blocks[1]);
        Assert.True(((MarkdownBlock.ListBlock)blocks[3]).Ordered);
    }

    [Fact]
    public void Html_RendersBlocks() =>
        Assert.Equal(
            "<h2>Hi</h2>\n\n<p>a b</p>\n\n<ul>\n<li>x</li>\n<li>y</li>\n</ul>\n\n<ol>\n<li>one</li>\n</ol>\n\n<blockquote>q</blockquote>\n\n<hr>\n\n<pre><code>1 &lt; 2</code></pre>",
            Html("## Hi\n\na\nb\n\n- x\n* y\n\n1. one\n\n> q\n\n***\n\n```\n1 < 2\n```"));

    [Fact]
    public void Html_RendersInlineMarkupAndEscapesTheRest() =>
        Assert.Equal(
            "<p>a &amp; <strong>b</strong> <em>c</em> <code>x&lt;y</code> <a href=\"http://e.x/?a=1&amp;b=2\">link</a></p>",
            Html("a & **b** *c* `x<y` [link](http://e.x/?a=1&b=2)"));

    [Fact]
    public void Plain_UnderlinesHeadingsAndStripsMarkup() =>
        Assert.Equal(
            "Big\n===\n\nSmall\n-----\n\nTiny\n\nbold it code link (u) here",
            Plain("# Big\n\n## Small\n\n### Tiny\n\n**bold** *it* `code` [link](u) here"));

    [Fact]
    public void Plain_RendersListsQuotesCodeAndRules() =>
        Assert.Equal(
            "- a\n- b\n\n1. x\n2. y\n\n> hi there\n\n    let x;\n\n--------------------",
            Plain("- a\n- b\n\n1. x\n2. y\n\n> hi\n> there\n\n```\nlet x;\n```\n\n---"));

    [Fact]
    public void Plain_WritesLinksWithTheirAddress() => Assert.Equal("see site (http://x.y)", Plain("see [site](http://x.y)"));

    [Fact]
    public void Convert_OfAnEmptyDocumentIsEmpty() => Assert.Equal("", Html("\n \n"));

    [Fact]
    public void Convert_HandlesWindowsLineEndings() => Assert.Equal("<p>a b</p>", Html("a\r\nb"));

    [Fact]
    public void Convert_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => MarkdownConverter.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => MarkdownConverter.Convert("a", null!));
    }
}
