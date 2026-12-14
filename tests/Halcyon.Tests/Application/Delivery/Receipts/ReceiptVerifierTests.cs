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

    [Fact]
    public void IsAlreadyAccepted_IsFalseUntilTheReceiptHasBeenVerified()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var verifier = ReceiptVerifier.Expecting(Greeting.HelloWorld);

        Assert.False(verifier.IsAlreadyAccepted(receipt));
        verifier.Verify(receipt);

        Assert.True(verifier.IsAlreadyAccepted(receipt));
    }

    [Fact]
    public void IsAlreadyAccepted_IsSharedByVerifiersForAnEqualGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(receipt);

        Assert.True(ReceiptVerifier.Expecting(Greeting.Of(new Salutation("Hello"), Recipient.World)).IsAlreadyAccepted(receipt));
    }

    [Fact]
    public void IsAlreadyAccepted_IsFalseForAnotherGreetingAndForNothing()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(receipt);

        Assert.False(ReceiptVerifier.Expecting(Other).IsAlreadyAccepted(receipt));
        Assert.False(ReceiptVerifier.Expecting(Greeting.HelloWorld).IsAlreadyAccepted(null));
    }

    [Fact]
    public void Verify_StillRefusesAReceiptForAnotherGreetingAfterItWasAcceptedForOne()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        ReceiptVerifier.Expecting(Greeting.HelloWorld).Verify(receipt);

        Assert.Throws<InvalidOperationException>(() => ReceiptVerifier.Expecting(Other).Verify(receipt));
    }

    [Fact]
    public void Verify_AcceptsTheSameReceiptAgainAndAMissingOneIsStillRefused()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var verifier = ReceiptVerifier.Expecting(Greeting.HelloWorld);

        Assert.Same(receipt, verifier.Verify(receipt));
        Assert.Same(receipt, verifier.Verify(receipt));
        Assert.Throws<InvalidOperationException>(() => verifier.Verify(null));
    }

    [Fact]
    public void VerifyIssued_RemembersTheReceiptToo()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var verifier = ReceiptVerifier.Expecting(Greeting.HelloWorld);

        verifier.VerifyIssued(receipt);

        Assert.True(verifier.IsAlreadyAccepted(receipt));
    }

    [Fact]
    public void Expecting_RefusesNull() => Assert.Throws<ArgumentNullException>(() => ReceiptVerifier.Expecting(null!));

    [Fact]
    public void NullArguments_SayWhatWasMissing()
    {
        var greeting = Assert.Throws<ArgumentNullException>(() => ReceiptVerifier.Expecting(null!));
        var issued = Assert.Throws<ArgumentNullException>(() => ReceiptVerifier.Expecting(Greeting.HelloWorld).VerifyIssued(null!));

        Assert.Equal("expected", greeting.ParamName);
        Assert.Contains("needs the greeting whose receipt", greeting.Message);
        Assert.Equal("issued", issued.ParamName);
        Assert.Contains("No receipt was issued for \"Hello World\".", issued.Message);
    }
}
