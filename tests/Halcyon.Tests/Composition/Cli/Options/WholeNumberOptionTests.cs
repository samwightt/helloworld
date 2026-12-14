using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class WholeNumberOptionTests
{
    private static bool Read(string? value, out int? number, out string? problem) =>
        WholeNumberOption.TryRead(value is null ? new Dictionary<string, string>() : new Dictionary<string, string> { ["--n"] = value }, "--n", 1, 9, out number, out problem);

    [Fact]
    public void TryRead_WithoutTheOption_IsFineAndEmpty()
    {
        Assert.True(Read(null, out var number, out var problem));
        Assert.Null(number);
        Assert.Null(problem);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("9", 9)]
    public void TryRead_ReadsANumberInRange(string text, int expected)
    {
        Assert.True(Read(text, out var number, out _));
        Assert.Equal(expected, number);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("10")]
    [InlineData("-1")]
    [InlineData("many")]
    [InlineData("")]
    public void TryRead_RefusesAnythingElse(string text)
    {
        Assert.False(Read(text, out var number, out var problem));
        Assert.Null(number);
        Assert.Equal($"--n needs a whole number from 1 to 9, not '{text}'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => WholeNumberOption.TryRead(null!, "--n", 1, 2, out _, out _));
        Assert.Throws<ArgumentNullException>(() => WholeNumberOption.TryRead(new Dictionary<string, string>(), null!, 1, 2, out _, out _));
    }
}
