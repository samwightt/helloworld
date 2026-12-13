using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting.Stacking;

namespace Halcyon.Tests.Output.Formatting.Decorators;

public class NonReentrantTextFormatterTests
{
    private sealed class FuncFormatter(Func<string, string> work) : ITextFormatter<string>
    {
        public string Format(string value) => work(value);
    }

    [Fact]
    public void Format_ForwardsSequentialValues()
    {
        var formatter = NonReentrantTextFormatter<string>.Over(new FuncFormatter(v => v.ToUpperInvariant()));

        Assert.Equal("A", formatter.Format("a"));
        Assert.Equal("B", formatter.Format("b"));
    }

    [Fact]
    public void Format_WhenTheInnerFormatterFormatsAgain_NamesTheLoop()
    {
        NonReentrantTextFormatter<string>? formatter = null;
        formatter = NonReentrantTextFormatter<string>.Over(new FuncFormatter(v => formatter!.Format(v)));

        var ex = Assert.Throws<InvalidOperationException>(() => formatter.Format("x"));

        Assert.Contains("already formatting", ex.Message);
    }

    [Fact]
    public void Format_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var formatter = NonReentrantTextFormatter<string>.Over(new FuncFormatter(v => fail ? throw new IOException("x") : v));

        Assert.Throws<IOException>(() => formatter.Format("a"));
        fail = false;

        Assert.Equal("a", formatter.Format("a"));
    }

    [Fact]
    public void Stack_Safe_IsIdempotent_AndStillRejectsAMissingValue()
    {
        var once = FormatterStack.Safe<string>(new FuncFormatter(v => v));

        Assert.Same(once, FormatterStack.Safe(once));
        Assert.Throws<ArgumentNullException>(() => once.Format(null!));
    }

    [Fact]
    public void Over_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantTextFormatter<string>.Over(null!));
}
