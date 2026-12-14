using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Templates;

namespace Halcyon.Tests.Domain.Rendering.Templates;

public class LineTokensCompactTests
{
    private static string Fill(IEnumerable<ILineToken> tokens)
    {
        var parts = LineParts.Of("a", "b");
        var line = new System.Text.StringBuilder();
        foreach (var token in tokens)
        {
            token.AppendTo(line, parts);
        }

        return line.ToString();
    }

    [Fact]
    public void Compact_JoinsAdjacentLiteralsIntoOne()
    {
        var compact = LineTokens.Compact([LineTokens.Literal("x"), LineTokens.Literal("y"), LineTokens.Literal("z")]);

        Assert.Single(compact);
        Assert.Equal("xyz", Fill(compact));
    }

    [Fact]
    public void Compact_DropsEmptyLiterals() => Assert.Empty(LineTokens.Compact([LineTokens.Literal(""), LineTokens.Literal("")]));

    [Fact]
    public void Compact_KeepsSlotsInPlaceBetweenJoinedLiterals()
    {
        var compact = LineTokens.Compact([LineTokens.Literal("("), LineTokens.Literal("<"), LineTokens.Second, LineTokens.Literal(""), LineTokens.First, LineTokens.Literal(">"), LineTokens.Literal(")")]);

        Assert.Equal(4, compact.Count);
        Assert.Equal("(<ba>)", Fill(compact));
    }

    [Fact]
    public void Compact_OfNothingIsNothing() => Assert.Empty(LineTokens.Compact([]));

    [Fact]
    public void Compact_RejectsNull() => Assert.Throws<ArgumentNullException>(() => LineTokens.Compact(null!));
}
