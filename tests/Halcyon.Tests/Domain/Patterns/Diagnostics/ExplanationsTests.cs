using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class ExplanationsTests
{
    private sealed class Phrased : IExplained
    {
        public string Explain() => "does a thing";
    }

    private sealed class Plain;

    [Fact]
    public void Of_UsesTheSubjectsOwnPhraseWhenItHasOne() =>
        Assert.Equal("does a thing", Explanations.Of(new Phrased()));

    [Fact]
    public void Of_FallsBackToTheReadableTypeName() =>
        Assert.Equal("Plain", Explanations.Of(new Plain()));

    [Fact]
    public void Of_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Explanations.Of(null!));

    private sealed class Exhausted : IExplained
    {
        public string Explain() => throw new OutOfMemoryException();
    }

    [Fact]
    public void Of_DoesNotSwallowAFatalFailureWhileExplaining() =>
        Assert.Throws<OutOfMemoryException>(() => Explanations.Of(new Exhausted()));
}
