using Halcyon.Domain;
using Halcyon.Domain.Construction;

namespace Halcyon.Tests.Domain.Construction;

public class GreetingBuilderTests
{
    [Fact]
    public void Build_PairsTheChosenSalutationAndRecipient() =>
        Assert.Equal(
            Greeting.Of(new Salutation("Hi"), new Recipient("Sam")),
            GreetingBuilder.Create().Saying(new Salutation("Hi")).To(new Recipient("Sam")).Build());

    [Fact]
    public void Steps_CanBeTakenInEitherOrder() =>
        Assert.Equal(
            Greeting.HelloWorld,
            GreetingBuilder.Create().To(Recipient.World).Saying(Salutation.Hello).Build());

    [Fact]
    public void Build_WithoutASalutationNamesTheMissingPart()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingBuilder.Create().To(Recipient.World).Build());

        Assert.Contains("salutation", failure.Message);
    }

    [Fact]
    public void Build_WithoutARecipientNamesTheMissingPart()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingBuilder.Create().Saying(Salutation.Hello).Build());

        Assert.Contains("recipient", failure.Message);
    }

    [Fact]
    public void Build_WithoutARecipient_SaysWhatWasChosen()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingBuilder.Create().Saying(new Salutation("Hi")).Build());

        Assert.Equal("A greeting needs a recipient. So far, the salutation is \"Hi\".", failure.Message);
    }

    [Fact]
    public void Build_WithoutAnything_SaysNothingWasChosen()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingBuilder.Create().Build());

        Assert.Equal("A greeting needs a salutation and a recipient. Nothing has been chosen yet.", failure.Message);
    }

    [Fact]
    public void Build_WithoutASalutation_QuotesALongRecipientCutShort()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingBuilder.Create().To(new Recipient(new string('x', 100))).Build());

        Assert.Contains("the recipient is \"xxxxxxxxxxxxxxxxxxxxxxxxxxxxx…\"", failure.Message);
    }

    [Fact]
    public void Steps_ReturnNewBuildersAndLeaveTheOriginalUnchanged()
    {
        var empty = GreetingBuilder.Create();
        var withSalutation = empty.Saying(Salutation.Hello);

        Assert.NotSame(empty, withSalutation);
        Assert.Throws<InvalidOperationException>(() => empty.To(Recipient.World).Build());
        Assert.Equal(Greeting.HelloWorld, withSalutation.To(Recipient.World).Build());
        Assert.Equal(Greeting.Of(Salutation.Hello, new Recipient("Sam")), withSalutation.To(new Recipient("Sam")).Build());
    }

    [Fact]
    public void Steps_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingBuilder.Create().Saying(null!));
        Assert.Throws<ArgumentNullException>(() => GreetingBuilder.Create().To(null!));
    }

    [Fact]
    public void Default_BuildsHelloWorldUnchanged() =>
        Assert.Equal(Salutation.Hello.Greet(Recipient.World), GreetingBuilder.Default().Build());

    [Fact]
    public void Default_CanHaveEitherPartOverridden()
    {
        Assert.Equal(Greeting.Of(Salutation.Hello, new Recipient("Sam")), GreetingBuilder.Default().To(new Recipient("Sam")).Build());
        Assert.Equal(Greeting.Of(new Salutation("Hi"), Recipient.World), GreetingBuilder.Default().Saying(new Salutation("Hi")).Build());
    }

    [Fact]
    public void MissingPart_NamesTheFirstPartNotYetChosen()
    {
        Assert.Same(GreetingPart.Salutation, GreetingBuilder.Create().MissingPart());
        Assert.Same(GreetingPart.Salutation, GreetingBuilder.Create().To(Recipient.World).MissingPart());
        Assert.Same(GreetingPart.Recipient, GreetingBuilder.Create().Saying(Salutation.Hello).MissingPart());
    }

    [Fact]
    public void MissingPart_IsNullOnceTheGreetingIsComplete() =>
        Assert.Null(GreetingBuilder.Default().MissingPart());

    [Fact]
    public void NullParts_AreNamed()
    {
        var salutation = Assert.Throws<ArgumentNullException>(() => GreetingBuilder.Create().Saying(null!));
        var recipient = Assert.Throws<ArgumentNullException>(() => GreetingBuilder.Create().To(null!));

        Assert.Contains("cannot say a missing salutation", salutation.Message);
        Assert.Contains("cannot address a missing recipient", recipient.Message);
    }
}
