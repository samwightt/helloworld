using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Commands;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.Commands;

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
    public void CodeUnder_NamesThePolicyAndResultWhenThePolicyThrows()
    {
        var failure = Assert.Throws<CommandOutcomeException>(() => CommandOutcome<string>.Of(null!).CodeUnder(new LengthPolicy()));

        Assert.IsType<NullReferenceException>(failure.InnerException);
        Assert.Equal("LengthPolicy", failure.Policy);
        Assert.Equal("String", failure.ResultType);
        Assert.StartsWith("The exit code policy LengthPolicy could not choose a code for a String result: ", failure.Message);
    }

    private sealed class ThrowingPolicy(Exception failure) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => throw failure;
    }

    [Fact]
    public void CodeUnder_LetsFatalFailuresThrough() =>
        Assert.Throws<OutOfMemoryException>(() => CommandOutcome<string>.Of("x").CodeUnder(new ThrowingPolicy(new OutOfMemoryException())));

    [Fact]
    public void CodeUnder_DoesNotWrapAnOutcomeFailureAgain()
    {
        var already = new CommandOutcomeException("P", "R", new Exception("x"), "why");

        Assert.Same(already, Assert.Throws<CommandOutcomeException>(() => CommandOutcome<string>.Of("x").CodeUnder(new ThrowingPolicy(already))));
    }

    [Fact]
    public void CodeUnder_PutsAMultiLinePolicyFailureOnOneLine()
    {
        var failure = Assert.Throws<CommandOutcomeException>(() =>
            CommandOutcome<string>.Of("x").CodeUnder(new ThrowingPolicy(new InvalidOperationException("two\nlines"))));

        Assert.EndsWith("result: two lines", failure.Message);
    }

    [Fact]
    public void CodeUnder_OfADeliveryReceipt_IsSuccess() =>
        Assert.Equal(
            ExitCode.Success,
            CommandOutcome<DeliveryReceipt>.Of(DeliveryReceipt.For(Halcyon.Domain.Greeting.HelloWorld))
                .CodeUnder(new DeliveryExitCodePolicy()));
}
