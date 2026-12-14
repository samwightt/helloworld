using Halcyon.Domain.Text.Casing;

namespace Halcyon.Tests.Domain.Text;

public class LetterCasesTests
{
    private static readonly Dictionary<string, Func<string, string>> Rules = new()
    {
        ["upper"] = LetterCases.Upper, ["lower"] = LetterCases.Lower, ["title"] = LetterCases.Title,
        ["swap"] = LetterCases.Swap, ["mocking"] = LetterCases.Mocking, ["snake"] = LetterCases.Snake,
        ["kebab"] = LetterCases.Kebab, ["camel"] = LetterCases.Camel, ["pascal"] = LetterCases.Pascal,
        ["reverse"] = LetterCases.Reverse, ["sentence"] = LetterCases.Sentence, ["train"] = LetterCases.Train, ["constant"] = LetterCases.Constant, ["dot"] = LetterCases.Dot, ["spaced"] = LetterCases.Spaced, ["slash"] = LetterCases.Slash, ["upper-dot"] = LetterCases.UpperDot, ["pipe"] = LetterCases.Pipe, ["colon"] = LetterCases.Colon, ["pascal-snake"] = LetterCases.PascalSnake, ["cobol"] = LetterCases.Cobol, ["flat"] = LetterCases.Flat,
    };

    [Theory]
    [InlineData("upper", "mixed CASE words", "MIXED CASE WORDS")]
    [InlineData("lower", "mixed CASE words", "mixed case words")]
    [InlineData("title", "mixed CASE words", "Mixed Case Words")]
    [InlineData("swap", "mixed CASE words", "MIXED case WORDS")]
    [InlineData("snake", "Good  Morning", "good_morning")]
    [InlineData("kebab", "Good Morning", "good-morning")]
    [InlineData("kebab", "Ada", "ada")]
    [InlineData("colon", "Good  MORNING", "good:morning")]
    [InlineData("colon", "  ", "")]
    [InlineData("snake", "  ", "")]
    [InlineData("camel", "Good  MORNING", "goodMorning")]
    [InlineData("camel", "Ada", "ada")]
    [InlineData("pascal", "good morning", "GoodMorning")]
    [InlineData("pascal", "  ", "")]
    [InlineData("reverse", "Hello Ada", "adA olleH")]
    [InlineData("reverse", "", "")]
    [InlineData("train", "GOOD  morning", "Good-Morning")]
    [InlineData("train", "  ", "")]
    [InlineData("sentence", "GOOD MORNING", "Good morning")]
    [InlineData("sentence", "good morning", "Good morning")]
    [InlineData("sentence", "42 apples", "42 Apples")]
    [InlineData("sentence", "123", "123")]
    [InlineData("sentence", "", "")]
    [InlineData("reverse", "e\u0301a", "ae\u0301")]
    [InlineData("mocking", "hello world", "hElLo WoRlD")]
    [InlineData("mocking", "a-b c", "a-B c")]
    public void EachCase_RewritesText(string name, string text, string expected)
    {
        Assert.Equal(expected, Rules[name](text));
    }

    [Fact]
    public void EveryRule_RejectsNull()
    {
        foreach (var rule in Rules.Values)
        {
            Assert.Throws<ArgumentNullException>(() => rule(null!));
        }
    }
}
