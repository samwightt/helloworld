using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class ReceiptVerifierTests
{
    private static readonly Greeting Other = Greeting.Of(new Salutation("Goodbye"), Recipient.World);

    [Fact]
    public void Verify_AcceptsAReceiptForTheExpectedGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(receipt));
    }

    [Fact]
    public void Verify_RefusesAMissingReceipt()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() =>
            ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(null));

        Assert.StartsWith("The deliverer issued no receipt.", thrown.Message);
    }

    [Fact]
    public void Verify_RefusesAReceiptForADifferentGreeting()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() =>
            ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(DeliveryReceipt.For(Other)));

        Assert.StartsWith("The deliverer issued a receipt for a different greeting than it delivered.", thrown.Message);
    }

    [Fact]
    public void Expecting_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptVerifier.Expecting(null!));

    [Fact]
    public void VerifyIssued_AcceptsAReceiptForTheExpectedGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, ReceiptVerifier.Expecting(Greeting.HelloWorld).VerifyIssued(receipt));
    }

    [Fact]
    public void VerifyIssued_RefusesAReceiptForAnotherGreeting() =>
        Assert.Throws<InvalidOperationException>(() =>
            ReceiptVerifier.Expecting(Greeting.HelloWorld).VerifyIssued(DeliveryReceipt.For(Other)));

    [Fact]
    public void VerifyIssued_RejectsANullReceipt() =>
        Assert.Throws<ArgumentNullException>(() =>
            ReceiptVerifier.Expecting(Greeting.HelloWorld).VerifyIssued(null!));

    [Fact]
    public void Judge_ReturnsTheVerdictWithoutThrowing()
    {
        var verifier = ReceiptVerifier.Expecting(Greeting.HelloWorld);

        Assert.Same(ReceiptVerdict.Accepted, verifier.Judge(DeliveryReceipt.For(Greeting.HelloWorld)));
        Assert.Same(ReceiptVerdict.Missing, verifier.Judge(null));
        Assert.Same(ReceiptVerdict.Mismatched, verifier.Judge(DeliveryReceipt.For(Other)));
    }
}
