using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class ReceiptVerdictTests
{
    private static readonly Greeting Other = Greeting.Of(new Salutation("Goodbye"), Recipient.World);
    private static readonly ReceiptExpectation Expectation = ReceiptExpectation.For(Greeting.HelloWorld);

    [Fact]
    public void On_AcceptsAReceiptForTheExpectedGreeting() =>
        Assert.Same(ReceiptVerdict.Accepted, ReceiptVerdict.On(DeliveryReceipt.For(Greeting.HelloWorld), Expectation));

    [Fact]
    public void On_JudgesNoReceiptAsMissing() =>
        Assert.Same(ReceiptVerdict.Missing, ReceiptVerdict.On(null, Expectation));

    [Fact]
    public void On_JudgesAReceiptForAnotherGreetingAsMismatched() =>
        Assert.Same(ReceiptVerdict.Mismatched, ReceiptVerdict.On(DeliveryReceipt.For(Other), Expectation));

    [Fact]
    public void On_RejectsANullExpectation() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.On(null, null!));

    [Fact]
    public void IsAccepted_IsTrueOnlyForTheAcceptingVerdict()
    {
        Assert.True(ReceiptVerdict.Accepted.IsAccepted);
        Assert.False(ReceiptVerdict.Missing.IsAccepted);
        Assert.False(ReceiptVerdict.Mismatched.IsAccepted);
    }

    [Fact]
    public void Enforce_HandsBackTheReceiptWhenAccepted()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, ReceiptVerdict.Accepted.Enforce(receipt));
    }

    [Fact]
    public void Enforce_RefusesWithTheVerdictsWording()
    {
        var missing = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Missing.Enforce(null));
        var mismatched = Assert.Throws<InvalidOperationException>(() =>
            ReceiptVerdict.Mismatched.Enforce(DeliveryReceipt.For(Other)));

        Assert.Equal("The deliverer issued no receipt.", missing.Message);
        Assert.Equal("The deliverer issued a receipt for a different greeting than it delivered.", mismatched.Message);
    }

    [Fact]
    public void ToString_IsTheRefusalWordingOrEmpty()
    {
        Assert.Equal("The deliverer issued no receipt.", ReceiptVerdict.Missing.ToString());
        Assert.Equal(string.Empty, ReceiptVerdict.Accepted.ToString());
    }

    [Fact]
    public void Enforce_WhenAccepted_RejectsAMissingReceipt() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.Accepted.Enforce(null));

    [Fact]
    public void Enforce_WhenRefusing_RefusesEvenIfAReceiptExists()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Missing.Enforce(receipt));
    }
}
