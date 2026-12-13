using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;

namespace Halcyon.Tests.Application.Delivery.Receipts;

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

    [Fact]
    public void Judge_AcceptsAReceiptForTheExpectedGreeting() =>
        Assert.Same(ReceiptVerdict.Accepted, ReceiptExpectation.For(Greeting.HelloWorld).Judge(DeliveryReceipt.For(Greeting.HelloWorld)));

    [Fact]
    public void Judge_ReportsAMissingReceipt() =>
        Assert.Same(ReceiptVerdict.Missing, ReceiptExpectation.For(Greeting.HelloWorld).Judge(null));

    [Fact]
    public void Judge_ReportsAReceiptForAnotherGreeting() =>
        Assert.Same(ReceiptVerdict.Mismatched, ReceiptExpectation.For(Greeting.HelloWorld).Judge(DeliveryReceipt.For(Other)));

    [Fact]
    public void Judge_AgreesWithTheVerdictFactory()
    {
        var receipt = DeliveryReceipt.For(Other);

        Assert.Same(ReceiptVerdict.On(receipt, ReceiptExpectation.For(Greeting.HelloWorld)), ReceiptExpectation.For(Greeting.HelloWorld).Judge(receipt));
    }
}
