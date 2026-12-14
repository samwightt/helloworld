using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Tests.Domain.Text.Tokenizing;

public class ShellWordsTests
{
    private static string Show(string line) => string.Join("|", ShellWords.Split(line));

    [Theory]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData("a b  c", "a|b|c")]
    [InlineData("  lorem --words 5 ", "lorem|--words|5")]
    [InlineData("'a b' c", "a b|c")]
    [InlineData("\"a b\" c", "a b|c")]
    [InlineData("say \"he said \\\"hi\\\"\"", "say|he said \"hi\"")]
    [InlineData("\"back\\\\slash\"", "back\\slash")]
    [InlineData("\"keep \\n\"", "keep \\n")]
    [InlineData("'a\\b'", "a\\b")]
    [InlineData("a\\ b", "a b")]
    [InlineData("pre'fix 1'post", "prefix 1post")]
    [InlineData("a '' b", "a||b")]
    [InlineData("a \"\" b", "a||b")]
    [InlineData("{x} 'it'\\''s'", "{x}|it's")]
    public void ItSplitsLikeAShell(string line, string expected) => Assert.Equal(expected, Show(line));

    [Theory]
    [InlineData("'open", "single quote")]
    [InlineData("\"open", "double quote")]
    [InlineData("a\\", "backslash")]
    public void BadLinesAreRefused(string line, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => ShellWords.Split(line)).Message);

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => ShellWords.Split(null!));
}
