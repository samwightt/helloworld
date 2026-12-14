using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class ReceiptVerdictTests
{
    private static readonly ReceiptExpectation Expecting = ReceiptExpectation.For(Greeting.HelloWorld);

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

        Assert.Same(receipt, ReceiptVerdict.Accepted.Enforce(receipt, Expecting));
    }

    [Fact]
    public void Enforce_RefusesWithTheVerdictsWording()
    {
        var missing = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Missing.Enforce(null, Expecting));
        var mismatched = Assert.Throws<InvalidOperationException>(() =>
            ReceiptVerdict.Mismatched.Enforce(DeliveryReceipt.For(Other), Expecting));

        Assert.StartsWith("The deliverer issued no receipt.", missing.Message);
        Assert.StartsWith("The deliverer issued a receipt for a different greeting than it delivered.", mismatched.Message);
    }

    [Fact]
    public void ToString_IsTheRefusalWordingOrEmpty()
    {
        Assert.Equal("The deliverer issued no receipt.", ReceiptVerdict.Missing.ToString());
        Assert.Equal(string.Empty, ReceiptVerdict.Accepted.ToString());
    }

    [Fact]
    public void Enforce_WhenAccepted_RejectsAMissingReceipt() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.Accepted.Enforce(null, Expecting));

    [Fact]
    public void Enforce_WhenRefusing_RefusesEvenIfAReceiptExists()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Missing.Enforce(receipt, Expecting));
    }

    [Fact]
    public void Enforce_QuotesWhatWasExpectedAndWhatArrived()
    {
        var missing = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Missing.Enforce(null, Expecting));
        var mismatched = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Mismatched.Enforce(DeliveryReceipt.For(Other), Expecting));

        Assert.EndsWith("Expected a receipt for \"Hello World\" (checked: issued, then for the greeting); none was issued.", missing.Message);
        Assert.EndsWith($"Expected a receipt for \"Hello World\" (checked: issued, then for the greeting); it was for \"{Other.Salutation} {Other.Recipient}\". Differs in: salutation.", mismatched.Message);
    }

    [Fact]
    public void Enforce_WhenRefusing_RejectsAMissingExpectation() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.Missing.Enforce(null, null!));

    [Fact]
    public void Enforce_NamesEveryPartThatDiffers()
    {
        var wholly = Greeting.Of(new Salutation("Bye"), new Recipient("Sam"));

        var failure = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Mismatched.Enforce(DeliveryReceipt.For(wholly), Expecting));

        Assert.EndsWith("Differs in: salutation, recipient.", failure.Message);
    }

    [Fact]
    public void Enforce_SaysNothingDiffersWhenARefusalIsForAMatchingReceipt()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => ReceiptVerdict.Mismatched.Enforce(DeliveryReceipt.For(Greeting.HelloWorld), Expecting));

        Assert.EndsWith("Differs in: nothing.", failure.Message);
    }

    [Fact]
    public void On_NamesTheMissingExpectation()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.On(null, null!));

        Assert.Equal("expectation", failure.ParamName);
        Assert.Contains("without an expectation to judge the receipt against", failure.Message);
    }

    [Fact]
    public void AcceptedEnforce_NamesTheMissingReceipt()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ReceiptVerdict.Accepted.Enforce(null, Expectation));

        Assert.Equal("receipt", failure.ParamName);
        Assert.Contains("accepting verdict", failure.Message);
    }
}
