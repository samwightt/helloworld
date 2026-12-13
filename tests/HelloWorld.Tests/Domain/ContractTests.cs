using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class ContractTests
{
    [Fact]
    public void Honoured_ReturnsThePromisedValue()
    {
        var value = new object();

        Assert.Same(value, Contract.Honoured(value, "breach"));
    }

    [Fact]
    public void Honoured_FailsWithTheGivenMessageWhenNothingWasSupplied()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Contract.Honoured<string>(null, "nothing was supplied"));

        Assert.Equal("nothing was supplied", failure.Message);
    }

    [Fact]
    public void Honoured_AcceptsAnEmptyButPresentValue() =>
        Assert.Equal("", Contract.Honoured("", "breach"));
}
