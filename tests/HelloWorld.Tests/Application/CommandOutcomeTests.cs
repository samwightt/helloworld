using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class CommandOutcomeTests
{
    private sealed class LengthPolicy : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => new(result.Length);
    }

    [Fact]
    public void CodeUnder_AsksThePolicyAboutTheResult() =>
        Assert.Equal(new ExitCode(3), CommandOutcome<string>.Of("abc").CodeUnder(new LengthPolicy()));

    [Fact]
    public void CodeUnder_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => CommandOutcome<string>.Of("abc").CodeUnder(null!));

    [Fact]
    public void CodeUnder_PropagatesWhatThePolicyThrows() =>
        Assert.Throws<NullReferenceException>(() => CommandOutcome<string>.Of(null!).CodeUnder(new LengthPolicy()));

    [Fact]
    public void CodeUnder_OfADeliveryReceipt_IsSuccess() =>
        Assert.Equal(
            ExitCode.Success,
            CommandOutcome<DeliveryReceipt>.Of(DeliveryReceipt.For(HelloWorld.Domain.Greeting.HelloWorld))
                .CodeUnder(new DeliveryExitCodePolicy()));
}
