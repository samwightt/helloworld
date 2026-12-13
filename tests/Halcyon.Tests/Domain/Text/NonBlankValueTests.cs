using Halcyon.Domain;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

public class NonBlankValueTests
{
    private sealed record Probe : NonBlankValue
    {
        public Probe(string raw) : base(raw)
        {
        }

        public string Exposed => Value;
    }

    private sealed record OtherProbe : NonBlankValue
    {
        public OtherProbe(string raw) : base(raw)
        {
        }
    }

    [Fact]
    public void Constructor_StoresValue() =>
        Assert.Equal("hi", new Probe("hi").Exposed);

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace() =>
        Assert.Equal("hi", new Probe("  hi\t").Exposed);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankValue(string value) =>
        Assert.Throws<ArgumentException>(() => new Probe(value));

    [Fact]
    public void Constructor_RejectsNullValue() =>
        Assert.Throws<ArgumentNullException>(() => new Probe(null!));

    [Fact]
    public void Values_WithSameTrimmedText_AreEqual() =>
        Assert.Equal(new Probe("hi"), new Probe(" hi "));

    [Fact]
    public void ToString_ReturnsValue() =>
        Assert.Equal("hi", new Probe("hi").ToString());

    [Fact]
    public void DifferentSubtypes_WithSameText_AreNotEqual() =>
        Assert.NotEqual<object>(new Recipient("Sam"), new Salutation("Sam"));

    [Fact]
    public void DifferentSubtypes_OfTheBase_AreNotEqual() =>
        Assert.NotEqual<NonBlankValue>(new Probe("a"), new OtherProbe("a"));
}
