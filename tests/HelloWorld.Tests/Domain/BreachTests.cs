using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class BreachTests
{
    [Fact]
    public void Message_IsTheGivenWording() => Assert.Equal("nothing came back", Breach.Of("nothing came back").Message);

    [Fact]
    public void Of_RejectsBlankWording()
    {
        Assert.Throws<ArgumentException>(() => Breach.Of(""));
        Assert.Throws<ArgumentException>(() => Breach.Of("   "));
        Assert.Throws<ArgumentNullException>(() => Breach.Of(null!));
    }

    [Fact]
    public void Unless_ReturnsThePromisedValue()
    {
        var value = new object();

        Assert.Same(value, Breach.Of("breach").Unless(value));
    }

    [Fact]
    public void Unless_FailsWithTheBreachWordingWhenNothingWasSupplied()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Breach.Of("nothing was supplied").Unless<string>(null));

        Assert.Equal("nothing was supplied", failure.Message);
    }

    [Fact]
    public void Unless_AcceptsAnEmptyButPresentValue() => Assert.Equal("", Breach.Of("breach").Unless(""));

    [Fact]
    public void Breaches_WithTheSameWordingAreEqual() => Assert.Equal(Breach.Of("x"), Breach.Of("x"));

    [Fact]
    public void ToString_IsTheMessage() => Assert.Equal("x", Breach.Of("x").ToString());
}
