using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class NamedTests
{
    private sealed class Thing(string name) : Named(name);

    private sealed class Silent : IExplained
    {
        public string Explain() => "  ";
    }

    private sealed class Padded : IExplained
    {
        public string Explain() => "  padded  ";
    }

    private sealed class Broken : IExplained
    {
        public string Explain() => throw new InvalidOperationException("no words");
    }

    [Fact]
    public void Explanations_FallBackToTheTypeNameWhenExplainingThrows() => Assert.Equal("Broken", Explanations.Of(new Broken()));

    [Fact]
    public void Explain_GivesTheName() => Assert.Equal("Checked", new Thing("Checked").Explain());

    [Fact]
    public void Constructor_TrimsTheName() => Assert.Equal("Checked", new Thing("  Checked ").Explain());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RefusesABlankName(string name) => Assert.Throws<ArgumentException>(() => new Thing(name));

    [Fact]
    public void Constructor_RefusesANameWithALineBreak() => Assert.Throws<ArgumentException>(() => new Thing("two\nlines"));

    [Fact]
    public void Constructor_RefusesANullName() => Assert.ThrowsAny<ArgumentException>(() => new Thing(null!));

    [Fact]
    public void Explanations_FallBackToTheTypeNameWhenTheExplanationIsBlank() => Assert.Equal("Silent", Explanations.Of(new Silent()));

    [Fact]
    public void Explanations_TrimTheExplanation() => Assert.Equal("padded", Explanations.Of(new Padded()));

    [Fact]
    public void Explanations_UseTheNameOfANamedThing() => Assert.Equal("Guarded", Explanations.Of(new Thing("Guarded")));

    [Fact]
    public void Constructor_AcceptsANameOfExactlyTheLongestLengthAndRefusesOneMore()
    {
        Assert.Equal(Named.LongestName, new Thing(new string('n', Named.LongestName)).Explain().Length);
        Assert.Contains("1 too many", Assert.Throws<ArgumentException>(() => new Thing(new string('n', Named.LongestName + 1))).Message);
    }

    [Fact]
    public void Constructor_RefusesANameWithAnEscapeCharacter() =>
        Assert.Throws<ArgumentException>(() => new Thing("Bold\u001b[1m"));
}
