using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class NumberSequenceTests
{
    private static string Run(NumberSequence sequence, int count) =>
        string.Concat(Enumerable.Range(0, count).Select(index => sequence.Prefix(LineNumbering.Dot, index, count)));

    [Fact]
    public void Plain_CountsUpFromOne() =>
        Assert.Equal("1. 2. 3. ", Run(NumberSequence.Plain, 3));

    [Fact]
    public void Prefix_FollowsFromAndStep() =>
        Assert.Equal("10. 15. 20. ", Run(new NumberSequence(From: 10, Step: 5), 3));

    [Fact]
    public void Prefix_PadsToTheWidth() =>
        Assert.Equal("001. 002. ", Run(new NumberSequence(Width: 3), 2));

    [Theory]
    [InlineData(2, 5, "1. 2. 1. 2. 1. ")]
    [InlineData(10, 3, "1. 2. 3. ")]
    public void Prefix_StartsOverAfterRestartLines(int restart, int count, string expected) =>
        Assert.Equal(expected, Run(new NumberSequence(Restart: restart), count));

    [Theory]
    [InlineData(0, 4, "4. 3. 2. 1. ")]
    [InlineData(3, 4, "3. 2. 1. 1. ")]
    public void Prefix_WithDown_CountsDownWithinEachBlock(int restart, int count, string expected) =>
        Assert.Equal(expected, Run(new NumberSequence(Restart: restart, Down: true), count));

    [Fact]
    public void Prefix_WithNoNumbering_IsEmpty() =>
        Assert.Equal("", NumberSequence.Plain.Prefix(LineNumbering.None, 0, 1));

    [Theory]
    [InlineData(-1, 3)]
    [InlineData(3, 3)]
    public void Prefix_WithALineOutsideTheRound_Throws(int index, int count) =>
        Assert.Equal("index", Assert.Throws<ArgumentOutOfRangeException>(() => NumberSequence.Plain.Prefix(LineNumbering.Dot, index, count)).ParamName);

    [Fact]
    public void Sequences_AreEqualWhenTheirValuesAre()
    {
        Assert.Equal(new NumberSequence(2, 3), new NumberSequence(2, 3));
        Assert.NotEqual(new NumberSequence(2, 3), new NumberSequence(2, 4));
    }
}
