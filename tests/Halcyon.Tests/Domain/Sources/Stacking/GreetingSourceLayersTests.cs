using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain.Sources.Stacking;

public class GreetingSourceLayersTests
{
    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void Checked_WrapsInTheCheckedSource() =>
        Assert.IsType<CheckedGreetingSource>(GreetingSourceLayers.Checked.Wrap(new EmptySource()));

    [Fact]
    public void Safe_FailsWhenTheSourceSuppliesNoGreeting() =>
        Assert.Throws<InvalidOperationException>(() => GreetingSourceStack.Safe(new EmptySource()).Next());

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => GreetingSourceStack.Safe(null!));
}
