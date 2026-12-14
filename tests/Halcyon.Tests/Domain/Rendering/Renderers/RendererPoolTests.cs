using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers;

public class RendererPoolTests
{
    [Fact]
    public void For_GivesTheSameRendererForEqualPunctuation()
    {
        var first = RendererPool.Shared.For(new Punctuation("<rp-a>", "."));
        var second = RendererPool.Shared.For(new Punctuation("<rp-a>", "."));

        Assert.Same(first, second);
    }

    [Fact]
    public void For_GivesDifferentRenderersForDifferentPunctuationThatRenderAccordingly()
    {
        var comma = RendererPool.Shared.For(new Punctuation("<rp-b>", "!"));
        var dash = RendererPool.Shared.For(new Punctuation("<rp-c>", "!"));

        Assert.NotSame(comma, dash);
        Assert.Equal("Hello<rp-b>World!", comma.Render(Greeting.HelloWorld).ToString());
        Assert.Equal("Hello<rp-c>World!", dash.Render(Greeting.HelloWorld).ToString());
    }

    [Fact]
    public void Render_ThroughAPunctuation_UsesTheSharedRendererSoEqualGreetingsGiveTheSameText()
    {
        var punctuation = new Punctuation("<rp-d>", "?");

        var first = Greeting.HelloWorld.Render(punctuation);
        var second = Greeting.HelloWorld.Render(punctuation);

        Assert.Same(first, second);
    }

    [Fact]
    public void For_RejectsAMissingPunctuation() =>
        Assert.Throws<ArgumentNullException>(() => RendererPool.Shared.For(null!));
}
