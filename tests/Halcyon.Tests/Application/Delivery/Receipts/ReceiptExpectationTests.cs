using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class ReceiptExpectationTests
{
    private static readonly Greeting Other = Salutation.Hello.Greet(new Recipient("Sam"));

    private static readonly ReceiptExpectation Expectation = ReceiptExpectation.For(Greeting.HelloWorld);

    [Fact]
    public void Judge_AcceptsAReceiptForTheExpectedGreeting() =>
        Assert.Same(ReceiptVerdict.Accepted, Expectation.Judge(DeliveryReceipt.For(Greeting.HelloWorld)));

    [Fact]
    public void Judge_ReportsAMissingReceipt() =>
        Assert.Same(ReceiptVerdict.Missing, Expectation.Judge(null));

    [Fact]
    public void Judge_ReportsAReceiptForAnotherGreeting() =>
        Assert.Same(ReceiptVerdict.Mismatched, Expectation.Judge(DeliveryReceipt.For(Other)));

    [Fact]
    public void Judge_AgreesWithTheVerdictFactory()
    {
        var receipt = DeliveryReceipt.For(Other);

        Assert.Same(ReceiptVerdict.On(receipt, Expectation), Expectation.Judge(receipt));
    }

    [Fact]
    public void For_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptExpectation.For(null!));
}
