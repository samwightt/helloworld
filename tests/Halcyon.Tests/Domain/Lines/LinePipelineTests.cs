using Halcyon.Domain.Lines;

namespace Halcyon.Tests.Domain.Lines;

public class LinePipelineTests
{
    private static string Run(LinePipeline pipeline, string text) => string.Join("/", pipeline.Apply(text));

    [Fact]
    public void ByDefaultItOnlySplitsLines() => Assert.Equal("b/a/b", Run(new LinePipeline(), "b\r\na\nb\n"));

    [Fact]
    public void ItKeepsInteriorBlankLinesButNotTheFinalBreak() => Assert.Equal("a//b", Run(new LinePipeline(), "a\n\nb\n"));

    [Fact]
    public void EmptyTextHasNoLines() => Assert.Empty(new LinePipeline().Apply(""));

    [Fact]
    public void Unique_KeepsTheFirstOfEach() => Assert.Equal("b/a", Run(new LinePipeline { Unique = true }, "b\na\nb\n"));

    [Fact]
    public void Sort_IgnoresCaseThenBreaksTiesOrdinally() =>
        Assert.Equal("a/B/b/c", Run(new LinePipeline { Sort = true }, "c\nb\nB\na"));

    [Fact]
    public void Reverse_FollowsSort() => Assert.Equal("c/b/a", Run(new LinePipeline { Sort = true, Reverse = true }, "b\nc\na"));

    [Fact]
    public void Shuffle_IsSeededAndKeepsEveryLine()
    {
        var text = string.Join("\n", Enumerable.Range(1, 20));
        var first = new LinePipeline { ShuffleSeed = 7 }.Apply(text);

        Assert.Equal(first, new LinePipeline { ShuffleSeed = 7 }.Apply(text));
        Assert.NotEqual(first, new LinePipeline { ShuffleSeed = 8 }.Apply(text));
        Assert.Equal(Enumerable.Range(1, 20).Select(n => n.ToString()).Order(), first.Order());
    }

    [Fact]
    public void Take_KeepsTheFirstLines()
    {
        Assert.Equal("a/b", Run(new LinePipeline { Take = 2 }, "a\nb\nc"));
        Assert.Equal("a/b/c", Run(new LinePipeline { Take = 9 }, "a\nb\nc"));
        Assert.Equal("", Run(new LinePipeline { Take = 0 }, "a"));
    }

    [Fact]
    public void Number_RightAlignsTheNumbers()
    {
        var text = string.Join("\n", Enumerable.Range(1, 10).Select(n => "x"));
        var lines = new LinePipeline { Number = true }.Apply(text);

        Assert.Equal(" 1  x", lines[0]);
        Assert.Equal("10  x", lines[9]);
    }

    [Fact]
    public void TheStepsRunInOrder() =>
        Assert.Equal("1  c/2  b", Run(new LinePipeline { Unique = true, Sort = true, Reverse = true, Take = 2, Number = true }, "a\nb\nc\nb"));

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => new LinePipeline().Apply(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LinePipeline { Take = -1 }.Apply("a"));
    }
}
