using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class NumberingOptionsTests
{
    private static (bool Ok, LineNumbering Numbering, int From, string? Problem) Read(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = NumberingOptions.TryRead(values, out var numbering, out var from, out var problem);
        return (ok, numbering, from, problem);
    }

    [Fact]
    public void TryRead_WithNoOptions_DoesNotNumber() =>
        Assert.Equal((true, LineNumbering.None, 1, (string?)null), Read());

    [Fact]
    public void TryRead_WithANumbering_StartsAtOne() =>
        Assert.Equal((true, LineNumbering.Roman, 1, (string?)null), Read("--number", "roman"));

    [Fact]
    public void TryRead_WithAStart_UsesIt() =>
        Assert.Equal((true, LineNumbering.Dot, 5, (string?)null), Read("--number", "dot", "--number-from", "5"));

    [Fact]
    public void TryRead_WithAStartButNoNumbering_IsRefused() =>
        Assert.Equal("--number-from needs --number, to say how the lines are numbered.", Read("--number-from", "5").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("x")]
    public void TryRead_WithABadStart_IsRefused(string start) =>
        Assert.Equal($"--number-from needs a whole number from 1 to {GreetingRequest.MostNumberFrom}, not '{start}'.", Read("--number", "dot", "--number-from", start).Problem);

    [Fact]
    public void TryRead_WithAnUnknownNumbering_ListsTheChoices() =>
        Assert.StartsWith("Unknown numbering 'hex'. Choose one of: none, dot,", Read("--number", "hex").Problem);

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryRead(null!, out _, out _, out _));
}
