using HelloWorld.Application;
using HelloWorld.Domain;

namespace HelloWorld.Tests.Application;

public class DeliveryExitCodePolicyTests
{
    private static DeliveryReceipt Receipt() => new(Greeting.HelloWorld);

    [Fact]
    public void CodeFor_AReceiptIsSuccessByDefault() =>
        Assert.Equal(ExitCode.Success, new DeliveryExitCodePolicy().CodeFor(Receipt()));

    [Fact]
    public void CodeFor_UsesTheConfiguredCode() =>
        Assert.Equal(new ExitCode(3), new DeliveryExitCodePolicy(new ExitCode(3)).CodeFor(Receipt()));

    [Fact]
    public void CodeFor_RejectsANullReceipt() =>
        Assert.Throws<ArgumentNullException>(() => new DeliveryExitCodePolicy().CodeFor(null!));

    [Fact]
    public void Constructor_RejectsANullCode() =>
        Assert.Throws<ArgumentNullException>(() => new DeliveryExitCodePolicy(null!));
}
