using Halcyon.Composition.Cli;
using Xunit;

namespace Halcyon.Tests.Composition.Cli;

public class NameSelectionTests
{
    private static NameSelection.Selected Run(string[] names, params string[] options)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < options.Length; i++)
        {
            var flag = options[i] is "--unique" or "--initials" or "--first-names" or "--last-names" or "--surname-first" or "--reverse-words" or "--ascii-only" or "--unaccent" or "--tidy";
            values[options[i]] = flag ? "" : options[++i];
        }

        return NameSelection.Apply(values, names);
    }

    [Fact]
    public void Apply_WithNoOptions_KeepsTheNames() =>
        Assert.Equal(["B", "A"], Run(["B", "A"]).Names);

    [Fact]
    public void Apply_WithEvery_KeepsEveryNthNameFromTheFirst() =>
        Assert.Equal(["a", "c", "e"], Run(["a", "b", "c", "d", "e"], "--every", "2").Names);

    [Fact]
    public void Apply_WithEveryOne_KeepsAllNames() =>
        Assert.Equal(["a", "b"], Run(["a", "b"], "--every", "1").Names);

    [Fact]
    public void Apply_WithEvery_RunsAfterSkipAndBeforeLimit() =>
        Assert.Equal(["b", "d"], Run(["a", "b", "c", "d", "e", "f"], "--skip", "1", "--every", "2", "--limit", "2").Names);

    [Theory]
    [InlineData("0")]
    [InlineData("x")]
    [InlineData("-1")]
    public void Apply_WithABadEvery_IsAProblem(string value) =>
        Assert.Equal($"--every needs a whole number from 1 to {CommandLine.MostNames}, not '{value}'.", Run(["a"], "--every", value).Problem);

    [Theory]
    [InlineData("Ada Lovelace", "Ada")]
    [InlineData("Ada", "Ada")]
    [InlineData("Mary Ann Evans", "Mary")]
    [InlineData(" Ada", " Ada")]
    public void Apply_WithFirstNames_KeepsTheFirstWord(string name, string expected) =>
        Assert.Equal([expected], Run([name], "--first-names").Names);

    [Fact]
    public void Apply_WithFirstNamesAndInitials_ShortensTheFirstNameToo() =>
        Assert.Equal(["A."], Run(["Ada Lovelace"], "--first-names", "--initials").Names);

    [Fact]
    public void Apply_WithMinLength_DropsShorterNames() =>
        Assert.Equal(["Ada", "Grace"], Run(["Al", "Ada", "Grace", "Bo"], "--min-length", "3").Names);

    [Fact]
    public void Apply_WithMinLength_RunsAfterExclude() =>
        Assert.Equal(["Grace"], Run(["Ada", "Grace", "Zed"], "--exclude", "Ada", "--min-length", "4").Names);

    [Fact]
    public void Apply_WithMinLengthThatLeavesNoOne_IsAProblem() =>
        Assert.Equal("--min-length leaves no one to greet.", Run(["Al"], "--min-length", "5").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("many")]
    public void Apply_WithABadMinLength_IsAProblem(string value) =>
        Assert.Equal($"--min-length needs a whole number from 1 to {CommandLine.MostNames}, not '{value}'.", Run(["a"], "--min-length", value).Problem);

    [Fact]
    public void Apply_WithMaxLength_DropsLongerNames() =>
        Assert.Equal(["Al", "Ada"], Run(["Al", "Ada", "Grace"], "--max-length", "3").Names);

    [Fact]
    public void Apply_WithMinAndMaxLength_KeepsTheRange() =>
        Assert.Equal(["Ada", "Zed"], Run(["Al", "Ada", "Zed", "Grace"], "--min-length", "3", "--max-length", "4").Names);

    [Fact]
    public void Apply_WithMaxLengthThatLeavesNoOne_IsAProblem() =>
        Assert.Equal("--max-length leaves no one to greet.", Run(["Grace"], "--max-length", "2").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("long")]
    public void Apply_WithABadMaxLength_IsAProblem(string value) =>
        Assert.Equal($"--max-length needs a whole number from 1 to {CommandLine.MostNames}, not '{value}'.", Run(["a"], "--max-length", value).Problem);

    [Fact]
    public void Apply_WithMaxWords_KeepsSingleWordNames() =>
        Assert.Equal(["Ada", "Zed"], Run(["Ada", "Grace Hopper", "Zed"], "--max-words", "1").Names);

    [Fact]
    public void Apply_WithMinWords_KeepsFullNames() =>
        Assert.Equal(["Grace Hopper"], Run(["Ada", "Grace Hopper", "Zed"], "--min-words", "2").Names);

    [Fact]
    public void Apply_WithMinWordsThatLeavesNoOne_IsAProblem() =>
        Assert.Equal("--min-words leaves no one to greet.", Run(["Ada"], "--min-words", "2").Problem);

    [Theory]
    [InlineData("--min-words", "0")]
    [InlineData("--max-words", "many")]
    public void Apply_WithABadWordCount_IsAProblem(string option, string value) =>
        Assert.Equal($"{option} needs a whole number from 1 to {CommandLine.MostNames}, not '{value}'.", Run(["a"], option, value).Problem);

    [Fact]
    public void Apply_WithContains_KeepsMatchingNamesIgnoringCase() =>
        Assert.Equal(["Ana", "Grant"], Run(["Ana", "Bo", "Grant"], "--contains", "AN").Names);

    [Fact]
    public void Apply_WithReverseWords_WritesTheWordsOfEachNameBackwards() =>
        Assert.Equal(["Lovelace Ada", "Bo", "Hopper Murray Grace"], Run(["Ada Lovelace", "Bo", "Grace Murray Hopper"], "--reverse-words").Names);

    [Fact]
    public void Apply_WithReverseWordsAndSurnameFirst_IsAProblem() =>
        Assert.Equal("--surname-first and --reverse-words cannot be used together.", Run(["Ada Lovelace"], "--surname-first", "--reverse-words").Problem);

    [Fact]
    public void Apply_WithAsciiOnly_DropsNamesWithOtherCharacters() =>
        Assert.Equal(["Ada", "O'Neil"], Run(["Ada", "Jos\u00e9", "\u674e\u96f7", "O'Neil"], "--ascii-only").Names);

    [Fact]
    public void Apply_WithUnaccentAndAsciiOnly_KeepsAccentedNamesButDropsOtherScripts() =>
        Assert.Equal(["Jose"], Run(["Jos\u00e9", "\u674e\u96f7"], "--unaccent", "--ascii-only").Names);

    [Fact]
    public void Apply_WithAsciiOnlyThatLeavesNoOne_IsAProblem() =>
        Assert.Equal("--ascii-only leaves no one to greet.", Run(["\u674e\u96f7"], "--ascii-only").Problem);

    [Fact]
    public void Apply_WithNotContains_DropsMatchingNamesIgnoringCase() =>
        Assert.Equal(["Bo"], Run(["Ana", "Bo", "Grant"], "--not-contains", "AN").Names);

    [Fact]
    public void Apply_WithNotContainsThatMatchesEveryone_IsAProblem() =>
        Assert.Equal("--not-contains leaves no one to greet.", Run(["Ada"], "--not-contains", "a").Problem);

    [Fact]
    public void Apply_WithContainsThatMatchesNoOne_IsAProblem() =>
        Assert.Equal("--contains leaves no one to greet.", Run(["Ada"], "--contains", "zz").Problem);

    [Theory]
    [InlineData("Ada Lovelace", "Lovelace")]
    [InlineData("Ada", "Ada")]
    [InlineData("Mary Ann Evans", "Evans")]
    [InlineData("Ada ", "Ada ")]
    public void Apply_WithLastNames_KeepsTheLastWord(string name, string expected) =>
        Assert.Equal([expected], Run([name], "--last-names").Names);

    [Fact]
    public void Apply_WithLastNamesAndInitials_ShortensTheLastName() =>
        Assert.Equal(["L."], Run(["Ada Lovelace"], "--last-names", "--initials").Names);

    [Fact]
    public void Apply_WithFirstAndLastNames_IsAProblem() =>
        Assert.Equal("--first-names and --last-names cannot be used together.", Run(["Ada Lovelace"], "--first-names", "--last-names").Problem);

    [Fact]
    public void Apply_WithStartsWith_KeepsNamesThatBeginWithTheTextIgnoringCase() =>
        Assert.Equal(["Grace", "gus"], Run(["Ada", "Grace", "Hugo", "gus"], "--starts-with", "G").Names);

    [Fact]
    public void Apply_WithStartsWith_DoesNotMatchInTheMiddle() =>
        Assert.Equal("--starts-with leaves no one to greet.", Run(["Grace"], "--starts-with", "ra").Problem);

    [Fact]
    public void Apply_WithInitialIn_KeepsNamesBeginningWithAnyOfTheLettersIgnoringCase() =>
        Assert.Equal(["Ada", "olga", "Ian"], Run(["Ada", "Grace", "olga", "Ian", "Hugo"], "--initial-in", "AEIOU").Names);

    [Fact]
    public void Apply_WithInitialInThatLeavesNoOne_IsAProblem() =>
        Assert.Equal("--initial-in leaves no one to greet.", Run(["Grace"], "--initial-in", "xyz").Problem);

    [Fact]
    public void Apply_WithEndsWith_KeepsNamesThatEndWithTheTextIgnoringCase() =>
        Assert.Equal(["Grace", "Alice"], Run(["Ada", "Grace", "Hugo", "Alice"], "--ends-with", "CE").Names);

    [Fact]
    public void Apply_WithNotStartsWith_DropsNamesThatBeginWithTheTextIgnoringCase() =>
        Assert.Equal(["Ada", "Hugo"], Run(["Ada", "Grace", "Hugo", "gus"], "--not-starts-with", "G").Names);

    [Fact]
    public void Apply_WithNotEndsWith_DropsNamesThatEndWithTheTextIgnoringCase() =>
        Assert.Equal(["Ada", "Hugo"], Run(["Ada", "Grace", "Hugo", "Alice"], "--not-ends-with", "CE").Names);

    [Theory]
    [InlineData("--not-starts-with")]
    [InlineData("--not-ends-with")]
    public void Apply_WithANotFilterThatDropsEveryone_IsAProblem(string option) =>
        Assert.Equal($"{option} leaves no one to greet.", Run(["aa"], option, "a").Problem);

    [Fact]
    public void Apply_WithEndsWithThatMatchesNoOne_IsAProblem() =>
        Assert.Equal("--ends-with leaves no one to greet.", Run(["Grace"], "--ends-with", "ra").Problem);

    [Fact]
    public void Apply_WithTextFilters_CombineThem() =>
        Assert.Equal(["Grace"], Run(["Grace", "Gus", "Alice"], "--starts-with", "g", "--ends-with", "e").Names);

    [Fact]
    public void Apply_WithNoNameShapingOptions_LeavesTheNamesAlone()
    {
        var result = NameSelection.Apply(new Dictionary<string, string> { ["--style"] = "formal" }, ["b", "a"]);

        Assert.Equal(["b", "a"], result.Names);
        Assert.Null(result.Problem);
    }

    [Fact]
    public void Apply_StopsAtTheFirstStepThatLeavesNoOne_WithoutRunningLaterSteps() =>
        Assert.Equal("--only leaves no one to greet.", Run(["Ada"], "--only", "Zed", "--skip", "1").Problem);

    [Fact]
    public void Apply_ReportsABadOptionValueBeforeRunningAnyStep() =>
        Assert.Equal($"--skip needs a whole number from 1 to {CommandLine.MostNames}, not 'x'.", Run(["Ada"], "--only", "Zed", "--skip", "x").Problem);

    [Fact]
    public void Apply_WithRename_SwapsMatchingNamesIgnoringCase() =>
        Assert.Equal(["Robert", "Ada", "Elizabeth"], Run(["bob", "Ada", "LIZ"], "--rename", "Bob=Robert, Liz = Elizabeth").Names);

    [Fact]
    public void Apply_WithRename_RunsAfterTheFilters() =>
        Assert.Equal(["Robert"], Run(["Bob", "Ada"], "--exclude", "Ada", "--rename", "Bob=Robert").Names);

    [Theory]
    [InlineData("Bob", "Bob")]
    [InlineData("Bob=", "Bob=")]
    [InlineData("=Robert", "=Robert")]
    [InlineData("a=b=c", "a=b=c")]
    [InlineData("a=b,,c=d", "")]
    public void Apply_WithABadRename_IsAProblem(string value, string shown) =>
        Assert.Equal($"--rename needs comma-separated old=new pairs, not '{shown}'.", Run(["a"], "--rename", value).Problem);

    [Fact]
    public void Apply_WithTitle_PutsItInFrontOfEveryName() =>
        Assert.Equal(["Dr Ada", "Dr Grace"], Run(["Ada", "Grace"], "--title", "Dr").Names);

    [Fact]
    public void Apply_WithTitle_RunsAfterInitials() =>
        Assert.Equal(["Ms A.L."], Run(["Ada Lovelace"], "--initials", "--title", "Ms").Names);

    [Fact]
    public void Apply_WithTitle_RunsAfterTruncate() =>
        Assert.Equal(["Ms Gra..."], Run(["Grace"], "--truncate", "3", "--title", "Ms").Names);

    private static readonly string[] Letters = ["a", "b", "c", "d", "e", "f", "g", "h", "i", "j"];

    [Fact]
    public void Apply_WithShuffle_KeepsEveryNameOnce() =>
        Assert.Equal(Letters, Run(Letters, "--shuffle", "7").Names.Order());

    [Fact]
    public void Apply_WithShuffle_GivesTheSameOrderForTheSameSeed() =>
        Assert.Equal(Run(Letters, "--shuffle", "42").Names, Run(Letters, "--shuffle", "42").Names);

    [Fact]
    public void Apply_WithShuffle_CanGiveDifferentOrdersForDifferentSeeds() =>
        Assert.Contains(Enumerable.Range(1, 20), seed => !Run(Letters, "--shuffle", seed.ToString()).Names.SequenceEqual(Letters));

    [Fact]
    public void Apply_WithShuffleOnOneName_KeepsIt() =>
        Assert.Equal(["a"], Run(["a"], "--shuffle", "0").Names);

    [Fact]
    public void Apply_WithShuffle_RunsAfterOrder() =>
        Assert.Equal(Run(Letters.Reverse().ToArray(), "--shuffle", "3").Names, Run(Letters.Reverse().ToArray(), "--order", "given", "--shuffle", "3").Names);

    [Theory]
    [InlineData("-1")]
    [InlineData("x")]
    [InlineData("2147483648")]
    public void Apply_WithABadShuffleSeed_IsAProblem(string value) =>
        Assert.Equal($"--shuffle needs a whole number from 0 to {int.MaxValue}, not '{value}'.", Run(["a"], "--shuffle", value).Problem);

    [Fact]
    public void Apply_WithTail_KeepsTheLastNames() =>
        Assert.Equal(["c", "d"], Run(["a", "b", "c", "d"], "--tail", "2").Names);

    [Fact]
    public void Apply_WithTailLargerThanTheList_KeepsEveryone() =>
        Assert.Equal(["a", "b"], Run(["a", "b"], "--tail", "5").Names);

    [Fact]
    public void Apply_WithTail_RunsAfterLimit() =>
        Assert.Equal(["b", "c"], Run(["a", "b", "c", "d"], "--limit", "3", "--tail", "2").Names);

    [Theory]
    [InlineData("0")]
    [InlineData("end")]
    public void Apply_WithABadTail_IsAProblem(string value) =>
        Assert.Equal($"--tail needs a whole number from 1 to {CommandLine.MostNames}, not '{value}'.", Run(["a"], "--tail", value).Problem);

    [Fact]
    public void Apply_RunsStepsInOrder_UniqueExcludeOrderSkipLimit()
    {
        var result = Run(["d", "b", "B", "a", "c", "x"], "--unique", "--exclude", "x", "--order", "ascending", "--skip", "1", "--limit", "2");

        Assert.Null(result.Problem);
        Assert.Equal(["b", "c"], result.Names);
    }

    [Theory]
    [InlineData("Unknown order 'zigzag'. Choose one of: given, ascending, descending, reversed, shortest, longest, surname, outside-in, length-alpha, interleaved, vowels, middle-out, short-long, rotated, consonants, palindromes, last-letter, distinct-letters.", "--order", "zigzag")]
    [InlineData("--exclude has an empty name in its list.", "--exclude", "a,")]
    [InlineData("--exclude leaves no one to greet.", "--exclude", "a,b")]
    [InlineData("--only leaves no one to greet.", "--only", "z")]
    [InlineData("--only has an empty name in its list.", "--only", "a,")]
    [InlineData("--skip leaves no one to greet.", "--skip", "2")]
    [InlineData("--limit needs a whole number from 1 to 1000, not '0'.", "--limit", "0")]
    public void Apply_ReportsTheProblem(string problem, params string[] options) =>
        Assert.Equal(problem, Run(["a", "b"], options).Problem);

    [Fact]
    public void Apply_RunsOnlyBeforeExclude() =>
        Assert.Equal(["b"], Run(["a", "b", "c"], "--exclude", "a", "--only", "a,b").Names);

    [Fact]
    public void Apply_Truncates_LastAfterTheOtherSteps() =>
        Assert.Equal(["Gra..."], Run(["Ada", "Grace", "Zed"], "--order", "ascending", "--skip", "1", "--limit", "1", "--truncate", "3").Names);

    [Fact]
    public void Apply_Truncate_LeavesNamesAtTheLengthAlone() =>
        Assert.Equal(["Ada"], Run(["Ada"], "--truncate", "3").Names);

    [Theory]
    [InlineData("Ada Lovelace", "A.L.")]
    [InlineData("ada", "A.")]
    [InlineData("Jean-Luc Picard", "J.L.P.")]
    [InlineData("  Grace   Brewster  Hopper ", "G.B.H.")]
    [InlineData("42", "42")]
    [InlineData("O'Brien", "O.")]
    public void Apply_WithInitials_ReducesEachNameToItsInitials(string name, string expected) =>
        Assert.Equal([expected], Run([name], "--initials").Names);

    [Fact]
    public void Apply_WithInitialsAndTruncate_ShortensTheInitials() =>
        Assert.Equal(["A.B...."], Run(["Ada Byron Lovelace"], "--initials", "--truncate", "4").Names);

    [Fact]
    public void Apply_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NameSelection.Apply(null!, ["a"]));
        Assert.Throws<ArgumentNullException>(() => NameSelection.Apply(new Dictionary<string, string>(), null!));
    }
}
