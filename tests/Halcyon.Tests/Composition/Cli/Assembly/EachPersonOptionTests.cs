using Halcyon.Composition.Cli.Assembly;

namespace Halcyon.Tests.Composition.Cli.Assembly;

public class EachPersonOptionTests
{
    private static bool ReadWords(string text, out IReadOnlyList<string> value, out string? problem)
    {
        value = text.Split(',');
        problem = text == "bad" ? "no good" : null;
        return problem is null;
    }

    private static IReadOnlyDictionary<string, string> Values(params string[] pairs) =>
        Enumerable.Range(0, pairs.Length / 2).ToDictionary(i => pairs[2 * i], i => pairs[2 * i + 1]);

    [Fact]
    public void TryRead_WhenTheOptionWasNotTyped_GivesTheAbsentValue()
    {
        Assert.True(EachPersonOption.TryRead<IReadOnlyList<string>>(Values(), "--x", "to do x", false, ReadWords, ["none"], out var result, out var problem));

        Assert.Equal(["none"], result);
        Assert.Null(problem);
    }

    [Fact]
    public void TryRead_WithoutEachPerson_SaysSo()
    {
        Assert.False(EachPersonOption.TryRead<IReadOnlyList<string>>(Values("--x", "a"), "--x", "to do x", false, ReadWords, [], out _, out var problem));

        Assert.Equal("--x needs --group each, to do x.", problem);
    }

    [Fact]
    public void TryRead_WithEachPerson_ReadsTheText()
    {
        Assert.True(EachPersonOption.TryRead<IReadOnlyList<string>>(Values("--x", "a,b"), "--x", "to do x", true, ReadWords, [], out var result, out _));

        Assert.Equal(["a", "b"], result);
    }

    [Fact]
    public void TryRead_PassesTheReadersProblemOn()
    {
        Assert.False(EachPersonOption.TryRead<IReadOnlyList<string>>(Values("--x", "bad"), "--x", "to do x", true, ReadWords, [], out _, out var problem));

        Assert.Equal("no good", problem);
    }

    [Theory]
    [InlineData("each", true)]
    [InlineData("all", false)]
    [InlineData("nonsense", false)]
    public void IsEachPerson_FollowsTheGroupOption(string group, bool expected) =>
        Assert.Equal(expected, EachPersonOption.IsEachPerson(Values("--group", group)));

    [Fact]
    public void IsEachPerson_WithoutAGroup_IsFalse() =>
        Assert.False(EachPersonOption.IsEachPerson(Values()));

    [Fact]
    public void Argument_Checks()
    {
        Assert.Throws<ArgumentNullException>(() => EachPersonOption.IsEachPerson(null!));
        Assert.Throws<ArgumentNullException>(() => EachPersonOption.NeedsEachPerson(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => EachPersonOption.NeedsEachPerson("--x", null!));
    }
}
