using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests.Output.Formatting.Decorators;

public class TextFormatterDecoratorTests
{
    private sealed class Echo : ITextFormatter<int>
    {
        public int Calls { get; private set; }

        public string Format(int value)
        {
            Calls++;
            return $"n{value}";
        }
    }

    private sealed class Reviewing(ITextFormatter<int> inner) : TextFormatterDecorator<int>(inner)
    {
        public string? Reviewed { get; private set; }

        public ITextFormatter<int> Wrapped => Inner;

        protected override string Review(string? text)
        {
            Reviewed = text;
            return $"[{text}]";
        }
    }

    [Fact]
    public void Format_PassesTheInnerTextToReviewAndReturnsItsResult()
    {
        var inner = new Echo();
        var decorator = new Reviewing(inner);

        Assert.Equal("[n7]", decorator.Format(7));
        Assert.Equal("n7", decorator.Reviewed);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Inner_IsTheWrappedFormatter()
    {
        var inner = new Echo();

        Assert.Same(inner, new Reviewing(inner).Wrapped);
    }

    [Fact]
    public void Constructor_RejectsANullInnerFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new Reviewing(null!));

    [Fact]
    public void CheckedTextFormatter_IsADecoratorOfItsInner() =>
        Assert.IsAssignableFrom<TextFormatterDecorator<int>>(CheckedTextFormatter<int>.Over(new Echo()));
}
