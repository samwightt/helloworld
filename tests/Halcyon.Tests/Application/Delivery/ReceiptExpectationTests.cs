using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;

namespace Halcyon.Tests.Application.Delivery;

public class ReceiptExpectationTests
{
    private static readonly Greeting Other = Greeting.Of(new Salutation("Goodbye"), Recipient.World);

    [Fact]
    public void IsMetBy_IsTrueForAReceiptForTheGreeting() =>
        Assert.True(ReceiptExpectation.For(Greeting.HelloWorld).IsMetBy(DeliveryReceipt.For(Greeting.HelloWorld)));

    [Fact]
    public void IsMetBy_IsFalseForAReceiptForAnotherGreeting() =>
        Assert.False(ReceiptExpectation.For(Greeting.HelloWorld).IsMetBy(DeliveryReceipt.For(Other)));

    [Fact]
    public void IsMetBy_RejectsANullReceipt() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptExpectation.For(Greeting.HelloWorld).IsMetBy(null!));

    [Fact]
    public void For_RejectsANullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptExpectation.For(null!));
}
