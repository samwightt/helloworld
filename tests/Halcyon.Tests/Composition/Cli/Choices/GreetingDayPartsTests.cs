using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingDayPartsTests
{
    [Theory]
    [InlineData(0, "night")]
    [InlineData(4, "night")]
    [InlineData(5, "morning")]
    [InlineData(11, "morning")]
    [InlineData(12, "afternoon")]
    [InlineData(16, "afternoon")]
    [InlineData(17, "evening")]
    [InlineData(20, "evening")]
    [InlineData(21, "night")]
    [InlineData(23, "night")]
    public void At_NamesThePartOfTheDay(int hour, string part) =>
        Assert.Equal(part, GreetingDayParts.At(hour));

    [Theory]
    [InlineData(-1)]
    [InlineData(24)]
    public void At_RefusesAnHourOutsideTheDay(int hour) =>
        Assert.Equal("hour", Assert.Throws<ArgumentOutOfRangeException>(() => GreetingDayParts.At(hour)).ParamName);

    [Fact]
    public void EveryHour_LandsOnAListedPart()
    {
        for (var hour = 0; hour < 24; hour++)
        {
            Assert.Contains(GreetingDayParts.At(hour), GreetingDayParts.Names);
        }
    }

    [Fact]
    public void EveryListedName_HasWords()
    {
        foreach (var name in GreetingDayParts.Names)
        {
            Assert.True(GreetingDayParts.TryFind(name, out var words), name);
            Assert.StartsWith("Good ", words);
        }
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingDayParts.TryFind("noon", out _));
}
