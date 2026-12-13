using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Templates;

namespace Halcyon.Tests.Domain.Rendering.Templates;

public class LineTemplatePoolTests
{
    [Fact]
    public void Framed_GivesTheSameTemplateForEqualPunctuation()
    {
        var first = LineTemplatePool.Shared.Framed(new Separator("<pool-a>"), new Terminator("."));
        var second = LineTemplatePool.Shared.Framed(new Separator("<pool-a>"), new Terminator("."));

        Assert.Same(first, second);
    }

    [Fact]
    public void Framed_GivesDifferentTemplatesForDifferentPunctuation()
    {
        var comma = LineTemplatePool.Shared.Framed(new Separator("<pool-b>"), new Terminator("!"));
        var dash = LineTemplatePool.Shared.Framed(new Separator("<pool-c>"), new Terminator("!"));

        Assert.NotSame(comma, dash);
        Assert.Equal("a<pool-b>b!", comma.Fill(LineParts.Of("a", "b")));
        Assert.Equal("a<pool-c>b!", dash.Fill(LineParts.Of("a", "b")));
    }

    [Fact]
    public void Framed_UnderRacingCallers_SharesOneTemplate()
    {
        var templates = Enumerable.Range(0, 8).AsParallel()
            .Select(_ => LineTemplatePool.Shared.Framed(new Separator("<pool-d>"), new Terminator("?")))
            .ToArray();

        Assert.All(templates, template => Assert.Same(templates[0], template));
    }

    [Fact]
    public void Framed_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LineTemplatePool.Shared.Framed(null!, new Terminator("!")));
        Assert.Throws<ArgumentNullException>(() => LineTemplatePool.Shared.Framed(new Separator(", "), null!));
    }

    [Fact]
    public void Framing_FramesLinesThroughTheSharedPool()
    {
        var framing = Framing.Of("<pool-e>", "~");

        Assert.Equal("a<pool-e>b~", framing.Frame(LineParts.Of("a", "b")));
        Assert.Equal("a<pool-e>b~", Framing.Of("<pool-e>", "~").Frame(LineParts.Of("a", "b")));
    }
}
