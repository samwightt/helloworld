using Halcyon.Domain.Rendering.Renderers.Stacking;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Rendering.Renderers;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Tests.Domain.Rendering.Renderers.Stacking;

public class GreetingRendererLayersTests
{
    [Fact]
    public void EveryStandardLayerNamesItselfInWords()
    {
        Assert.Equal("Memoized (up to 32 greetings)", Explanations.Of(GreetingRendererLayers.Memoized));
        Assert.Equal("Synchronized", Explanations.Of(GreetingRendererLayers.Synchronized));
        Assert.Equal("NonReentrant", Explanations.Of(GreetingRendererLayers.NonReentrant));
        Assert.Equal("Checked", Explanations.Of(GreetingRendererLayers.Checked));
        Assert.Equal("Guarded", Explanations.Of(GreetingRendererLayers.Guarded));
    }

    [Fact]
    public void AStackOfLayersIsDescribedByTheirNames()
    {
        var chain = Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Checked, GreetingRendererLayers.Memoized, GreetingRendererLayers.Guarded]);

        Assert.Equal("Checked > Memoized (up to 32 greetings) > Guarded", chain.Describe());
    }

    [Fact]
    public void AnOrderBreachShowsTheLayersByTheirNames()
    {
        var chain = Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Guarded, GreetingRendererLayers.Synchronized]);

        var failure = Assert.Throws<InvalidOperationException>(
            () => chain.RequireOutside(GreetingRendererLayers.Guarded, GreetingRendererLayers.Synchronized, "locks outside guards."));

        Assert.EndsWith("Stack: Guarded > Synchronized.", failure.Message);
    }

    [Fact]
    public void EveryLayerStillWrapsARenderer()
    {
        IGreetingRenderer inner = GreetingRenderer.Using(Punctuation.Standard());

        foreach (var layer in new[] { GreetingRendererLayers.Memoized, GreetingRendererLayers.Synchronized, GreetingRendererLayers.NonReentrant, GreetingRendererLayers.Checked, GreetingRendererLayers.Guarded })
        {
            Assert.NotSame(inner, layer.Wrap(inner));
        }
    }
}
