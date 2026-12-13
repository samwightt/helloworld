using Halcyon.Output.Formatting.Stacking;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting.Stacking;

public class FormatterStackTests
{
    private sealed class Formatter(string? text) : ITextFormatter<string>
    {
        public string Format(string value) => text!;
    }

    [Fact]
    public void Safe_ReturnsTheFormattersText() =>
        Assert.Equal("text", FormatterStack.Safe<string>(new Formatter("text")).Format("x"));

    [Fact]
    public void Safe_FailsWhenTheFormatterReturnsNoText() =>
        Assert.Throws<InvalidOperationException>(() => FormatterStack.Safe<string>(new Formatter(null)).Format("x"));

    [Fact]
    public void Safe_RejectsANullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => FormatterStack.Safe<string>(null!));

    [Fact]
    public void Safe_EndsInTheGuardLayer() =>
        Assert.IsType<GuardedTextFormatter<string>>(FormatterStack.Safe<string>(new Formatter("x")));
}
