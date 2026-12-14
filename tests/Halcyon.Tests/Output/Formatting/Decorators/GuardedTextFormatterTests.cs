using Halcyon.Output.Formatting.Stacking;
using Halcyon.Output.Formatting.Decorators;

namespace Halcyon.Tests.Output.Formatting.Decorators;

public class GuardedTextFormatterTests
{
    private sealed class RecordingFormatter : ITextFormatter<string>
    {
        public int Calls { get; private set; }

        public string Format(string value)
        {
            Calls++;
            return value.ToUpperInvariant();
        }
    }

    [Fact]
    public void Format_PassesPresentValuesToTheWrappedFormatter()
    {
        var inner = new RecordingFormatter();

        Assert.Equal("HI", GuardedTextFormatter<string>.Over(inner).Format("hi"));
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Format_RefusesAMissingValueBeforeTheFormatterSeesIt()
    {
        var inner = new RecordingFormatter();

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedTextFormatter<string>.Over(inner).Format(null!));

        Assert.Equal("value", failure.ParamName);
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Over_RejectsANullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => GuardedTextFormatter<string>.Over(null!));

    [Fact]
    public void Guarded_Layer_ProducesAGuardedFormatter() =>
        Assert.IsType<GuardedTextFormatter<string>>(TextFormatterLayers.Guarded.Wrap<string>(new RecordingFormatter()));

    [Fact]
    public void Checked_Layer_ProducesACheckedFormatter() =>
        Assert.IsType<CheckedTextFormatter<string>>(TextFormatterLayers.Checked.Wrap<string>(new RecordingFormatter()));

    [Fact]
    public void Stack_GuardsOutsideTheCheck_SoAMissingValueNeverReachesTheFormatter()
    {
        var inner = new RecordingFormatter();

        Assert.Throws<ArgumentNullException>(() => FormatterStack.Safe<string>(inner).Format(null!));
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Layers_RejectANullFormatter()
    {
        Assert.Throws<ArgumentNullException>(() => TextFormatterLayers.Guarded.Wrap<string>(null!));
        Assert.Throws<ArgumentNullException>(() => TextFormatterLayers.Checked.Wrap<string>(null!));
    }

    [Fact]
    public void Format_NamesTheFormatterChainAndTheMissingValueType()
    {
        var failure = Assert.Throws<ArgumentNullException>(() =>
            GuardedTextFormatter<string>.Over(GuardedTextFormatter<string>.Over(new RecordingFormatter())).Format(null!));

        Assert.Equal("value", failure.ParamName);
        Assert.Contains("was asked to format a missing String.", failure.Message);
    }
}
