using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class PatternTests
{
    private static string Make(string pattern, int seed = 1) => Pattern.Parse(pattern).Generate(new Random(seed));

    [Fact]
    public void LiteralText_IsKeptAndDoubledBracesAreLiteral() =>
        Assert.Equal("a {b} c", Make("a {{b}} c"));

    [Fact]
    public void Word_IsALoremWord() =>
        Assert.Matches("^[a-z]+$", Make("{word}"));

    [Fact]
    public void Int_StaysWithinItsRangeAndReachesBothEnds()
    {
        var pattern = Pattern.Parse("{int:3-5}");
        var random = new Random(4);
        var seen = Enumerable.Range(0, 200).Select(_ => pattern.Generate(random)).ToHashSet();

        Assert.Equal(["3", "4", "5"], seen.OrderBy(value => value));
    }

    [Fact]
    public void Int_WithEqualBounds_IsThatNumber() =>
        Assert.Equal("7", Make("{int:7-7}"));

    [Fact]
    public void Pick_ChoosesOneOfTheChoices()
    {
        var pattern = Pattern.Parse("{pick:red|green|blue}");
        var random = new Random(2);
        var seen = Enumerable.Range(0, 100).Select(_ => pattern.Generate(random)).ToHashSet();

        Assert.Equal(["blue", "green", "red"], seen.OrderBy(value => value));
    }

    [Fact]
    public void HexAndAlpha_MakeTheRequestedLength()
    {
        Assert.Matches("^[0-9a-f]{12}$", Make("{hex:12}"));
        Assert.Matches("^[a-z]{5}$", Make("{alpha:5}"));
        Assert.Equal(Pattern.MostLength, Make($"{{alpha:{Pattern.MostLength}}}").Length);
    }

    [Fact]
    public void TheSameSeed_GivesTheSameString()
    {
        Assert.Equal(Make("{alpha:8}-{int:1-999}", 3), Make("{alpha:8}-{int:1-999}", 3));
        Assert.NotEqual(Make("{alpha:8}-{int:1-999}", 3), Make("{alpha:8}-{int:1-999}", 4));
    }

    [Fact]
    public void TheGeneratorsList_NamesEveryGenerator() =>
        Assert.Equal(["word", "int", "pick", "hex", "alpha"], Pattern.Generators);

    [Theory]
    [InlineData("{", "The '{' at position 1 is never closed")]
    [InlineData("abc }", "Unexpected '}' at position 5")]
    [InlineData("{nope}", "Unknown generator '{nope}' at position 1. Use one of: word, int, pick, hex, alpha.")]
    [InlineData("{word:3}", "Unknown generator '{word:3}'")]
    [InlineData("{int}", "{int:...} at position 1 needs a range")]
    [InlineData("{int:5-1}", "needs a range")]
    [InlineData("{int:a-b}", "needs a range")]
    [InlineData("{pick}", "{pick:...} at position 1 needs choices")]
    [InlineData("{pick:a||b}", "needs choices")]
    [InlineData("{hex:0}", "{hex:...} at position 1 needs a length from 1 to 256")]
    [InlineData("{alpha:257}", "needs a length from 1 to 256")]
    [InlineData("{alpha}", "needs a length")]
    public void BadPatterns_AreRefusedWithAMessageSayingWhere(string pattern, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => Pattern.Parse(pattern)).Message);

    [Fact]
    public void Nulls_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Pattern.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => Pattern.Parse("x").Generate(null!));
    }
}
