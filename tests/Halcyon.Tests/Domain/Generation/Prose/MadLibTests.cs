using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class MadLibTests
{
    [Fact]
    public void EveryKind_PicksFromItsOwnList()
    {
        var random = new Random(1);

        foreach (var kind in WordBank.Kinds)
        {
            Assert.NotEmpty(WordBank.Pick(kind, random));
        }

        Assert.Equal(["noun", "verb", "adjective", "adverb", "animal", "color", "place", "name"], WordBank.Kinds);
    }

    [Fact]
    public void ABlankWithoutALabel_IsFilledIndependently()
    {
        var story = MadLib.Parse("{noun} {noun} {noun} {noun} {noun} {noun}");

        Assert.True(story.Fill(new Random(1)).Split(' ').Distinct().Count() > 1);
    }

    [Fact]
    public void BlanksWithTheSameLabel_GetTheSameWord()
    {
        var story = MadLib.Parse("{animal:a} {animal:a} {animal:a} and {animal:b} {animal:b}");
        var words = story.Fill(new Random(3)).Split(' ');

        Assert.Single(words[..3].Distinct());
        Assert.Equal(words[^2], words[^1]);
        Assert.Equal(["a", "b"], story.Labels.OrderBy(label => label));
    }

    [Fact]
    public void ALabelCanBePinnedToTheUsersWord()
    {
        var story = MadLib.Parse("{name:who} met {name:who} and {noun}");

        Assert.StartsWith("Zed met Zed and ", story.Fill(new Random(1), new Dictionary<string, string> { ["who"] = "Zed" }));
    }

    [Fact]
    public void TheSameSeed_GivesTheSameStory()
    {
        var story = MadLib.Parse("{adjective} {noun} {verb}");

        Assert.Equal(story.Fill(new Random(7)), story.Fill(new Random(7)));
    }

    [Fact]
    public void LiteralBraces_ArePreserved() =>
        Assert.Equal("{x}", MadLib.Parse("{{x}}").Fill(new Random(1)));

    [Fact]
    public void APinForAnUnusedLabel_IsRefused() =>
        Assert.Contains("no blank labelled 'zzz'", Assert.Throws<ArgumentException>(() => MadLib.Parse("{noun:a}").Fill(new Random(1), new Dictionary<string, string> { ["zzz"] = "x" })).Message);

    [Theory]
    [InlineData("{nope}", "Unknown kind of word '{nope}' at position 1. Use one of: noun, verb")]
    [InlineData("{noun:}", "has an empty label")]
    [InlineData("{noun", "never closed")]
    public void BadStories_AreRefused(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => MadLib.Parse(text)).Message);

    [Fact]
    public void WordBank_RefusesAnUnknownKindAndNulls()
    {
        Assert.Equal("kind", Assert.Throws<ArgumentException>(() => WordBank.Pick("nope", new Random(1))).ParamName);
        Assert.Throws<ArgumentNullException>(() => WordBank.Pick(null!, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => WordBank.Pick("noun", null!));
        Assert.Throws<ArgumentNullException>(() => MadLib.Parse("x").Fill(null!));
    }
}
