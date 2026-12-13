using Halcyon.Domain.Rendering.Renderers;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering.Renderers;

public class GreetingRendererTests
{
    [Fact]
    public void Render_AppliesSeparatorAndTerminator()
    {
        var text = GreetingRenderer.Using(Punctuation.Standard()).Render(Greeting.HelloWorld);

        Assert.Equal("Hello, World!", text.ToString());
    }

    [Fact]
    public void Render_UsesTheGivenPunctuation()
    {
        var text = GreetingRenderer.Using(new Punctuation("; ", "?")).Render(Greeting.HelloWorld);

        Assert.Equal("Hello; World?", text.ToString());
    }

    [Fact]
    public void Render_IsTheSameAsGreetingRender()
    {
        var punctuation = new Punctuation(" - ", ".");

        Assert.Equal(Greeting.HelloWorld.Render(punctuation), GreetingRenderer.Using(punctuation).Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Using_RejectsNullPunctuation() =>
        Assert.Throws<ArgumentNullException>(() => GreetingRenderer.Using(null!));

    [Fact]
    public void Render_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => GreetingRenderer.Using(Punctuation.Standard()).Render(null!));

    [Fact]
    public void ToRenderer_RendersWithThePunctuationItCameFrom()
    {
        var renderer = new Punctuation(" / ", ".").ToRenderer();

        Assert.Equal("Hello / World.", renderer.Render(Greeting.HelloWorld).ToString());
    }

    [Fact]
    public void ToRenderer_ForStandardPunctuation_MatchesGreetingRender() =>
        Assert.Equal(
            Greeting.HelloWorld.Render(Punctuation.Standard()),
            Punctuation.Standard().ToRenderer().Render(Greeting.HelloWorld));
}
