using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NamePartsAndOrdersTests
{
    [Theory]
    [InlineData("Ada Lovelace", "Ada", "Lovelace", "Lovelace", "A.L.")]
    [InlineData("Ada", "Ada", "Ada", "Ada", "A.")]
    [InlineData(" Ada", " Ada", "Ada", "Ada", "A.")]
    [InlineData("Ada ", "Ada", "Ada ", "", "A.")]
    [InlineData("Mary-Jane Watson", "Mary-Jane", "Watson", "Watson", "M.J.W.")]
    [InlineData("42", "42", "42", "42", "42")]
    public void Parts_ReduceANameAsDocumented(string name, string first, string last, string surname, string initials)
    {
        Assert.Equal(first, NameParts.First(name));
        Assert.Equal(last, NameParts.Last(name));
        Assert.Equal(surname, NameParts.Surname(name));
        Assert.Equal(initials, NameParts.Initials(name));
    }

    private static readonly string[] Typed = ["Dionne", "Al", "cyd", "Bo"];

    [Theory]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("a b", "a b")]
    [InlineData("a b c", "a c b")]
    [InlineData("a b c d", "a d b c")]
    [InlineData("a b c d e", "a e b d c")]
    public void OutsideIn_AlternatesBetweenTheEnds(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.OutsideIn(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("a b", "a b")]
    [InlineData("a b c", "a c b")]
    [InlineData("a b c d", "a c b d")]
    [InlineData("a b c d e f", "a d b e c f")]
    [InlineData("a b c d e", "a d b e c")]
    public void Interleaved_WeavesTheTwoHalves(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.Interleaved(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Bob Ada Eve", "Ada Eve Bob")]
    [InlineData("Lynn Ian Oui", "Oui Ian Lynn")]
    [InlineData("AEIOU xyz", "AEIOU xyz")]
    public void MostVowelsFirst_SortsByVowelCountKeepingTheGivenOrderOfTies(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.MostVowelsFirst(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("a b", "b a")]
    [InlineData("a b c d", "c b d a")]
    [InlineData("a b c d e", "c d b e a")]
    public void MiddleOut_StartsInTheMiddleAndWorksOutwards(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.MiddleOut(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Al", "Al")]
    [InlineData("Dorothy Al Bobby Cy", "Al Dorothy Cy Bobby")]
    [InlineData("Bo Al Cy", "Bo Cy Al")]
    public void ShortAndLongAlternating_TakesFromTheShortAndLongEndsInTurn(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.ShortAndLongAlternating(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Al", "Al")]
    [InlineData("Al Bo Cy Di", "Bo Cy Di Al")]
    public void Rotated_MovesTheFirstNameToTheEnd(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.Rotated(names));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Ada Bryn Eve", "Bryn Ada Eve")]
    [InlineData("Al Bo Cy", "Cy Al Bo")]
    public void MostConsonantsFirst_PutsTheMostConsonantsFirstAndKeepsTies(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.MostConsonantsFirst(names));
    }

    [Fact]
    public void MostConsonantsFirst_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.MostConsonantsFirst(null!));

    [Theory]
    [InlineData("", "")]
    [InlineData("Bo Ada Grace Anna", "Ada Anna Bo Grace")]
    [InlineData("Bo Cy", "Bo Cy")]
    public void PalindromesFirst_PutsPalindromicNamesFirstAndKeepsEachGroupInOrder(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.PalindromesFirst(names));
    }

    [Fact]
    public void PalindromesFirst_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.PalindromesFirst(null!));

    [Theory]
    [InlineData("", "")]
    [InlineData("Bo Ada Cy", "Ada Bo Cy")]
    [InlineData("Zed Al Ann", "Zed Al Ann")]
    [InlineData("Eve Ada", "Ada Eve")]
    [InlineData("Ada! Bob?", "Ada! Bob?")]
    public void ByLastLetter_SortsByTheLastLetterIgnoringCaseAndPunctuation(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.ByLastLetter(names));
    }

    [Fact]
    public void ByLastLetter_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.ByLastLetter(null!));

    [Theory]
    [InlineData("", "")]
    [InlineData("Anna Grace", "Grace Anna")]
    [InlineData("Bo Al", "Bo Al")]
    [InlineData("AAA Bo Cy-d", "Cy-d Bo AAA")]
    public void MostDistinctLettersFirst_PutsTheMostDifferentLettersFirstAndKeepsTies(string typed, string expected)
    {
        var names = typed.Length == 0 ? [] : typed.Split(' ');

        Assert.Equal(expected.Length == 0 ? [] : expected.Split(' '), NameOrders.MostDistinctLettersFirst(names));
    }

    [Fact]
    public void MostDistinctLettersFirst_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.MostDistinctLettersFirst(null!));

    [Fact]
    public void Rotated_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.Rotated(null!));

    [Fact]
    public void ShortAndLongAlternating_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.ShortAndLongAlternating(null!));

    [Fact]
    public void MiddleOut_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.MiddleOut(null!));

    [Fact]
    public void MostVowelsFirst_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.MostVowelsFirst(null!));

    [Fact]
    public void Interleaved_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.Interleaved(null!));

    [Theory]
    [InlineData("Ada Lovelace", "Lovelace Ada")]
    [InlineData("Ada  Byron   Lovelace", "Lovelace Byron Ada")]
    [InlineData("Ada", "Ada")]
    [InlineData("", "")]
    public void ReverseWords_WritesTheWordsBackwards(string name, string expected) =>
        Assert.Equal(expected, NameParts.ReverseWords(name));

    [Fact]
    public void ByLengthThenAlphabet_SortsByLengthThenAlphabeticallyIgnoringCase()
    {
        Assert.Equal(["Al", "Bo", "cyd", "Dionne"], NameOrders.ByLengthThenAlphabet(Typed));
        Assert.Equal(["al", "Bo", "Ann", "Zed", "Grace"], NameOrders.ByLengthThenAlphabet(["Grace", "Zed", "Bo", "Ann", "al"]));
        Assert.Equal(["\u00e9", "ab"], NameOrders.ByLengthThenAlphabet(["ab", "\u00e9"]));
    }

    [Fact]
    public void Orders_PutNamesInOrder()
    {
        Assert.Equal(Typed, NameOrders.Given(Typed));
        Assert.Equal(["Al", "Bo", "cyd", "Dionne"], NameOrders.Ascending(Typed));
        Assert.Equal(["Dionne", "cyd", "Bo", "Al"], NameOrders.Descending(Typed));
        Assert.Equal(["Bo", "cyd", "Al", "Dionne"], NameOrders.Reversed(Typed));
        Assert.Equal(["Al", "Bo", "cyd", "Dionne"], NameOrders.Shortest(Typed));
        Assert.Equal(["Dionne", "cyd", "Al", "Bo"], NameOrders.Longest(Typed));
    }

    [Fact]
    public void BySurname_SortsByTheLastWordKeepingTiesInOrder() =>
        Assert.Equal(["Grace Hopper", "Bo Lovelace", "Ada Lovelace", "Zed"], NameOrders.BySurname(["Bo Lovelace", "Zed", "Ada Lovelace", "Grace Hopper"]));

    [Fact]
    public void Shuffled_IsRepeatableAndDoesNotChangeTheInput()
    {
        var names = new[] { "a", "b", "c", "d", "e", "f" };

        Assert.Equal(NameOrders.Shuffled(names, 3), NameOrders.Shuffled(names, 3));
        Assert.Equal(["a", "b", "c", "d", "e", "f"], names);
    }

    [Fact]
    public void Orders_RejectNull() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.Ascending(null!));

    [Theory]
    [InlineData("Jos\u00e9", "Jose")]
    [InlineData("\u00c5ngstr\u00f6m", "Angstrom")]
    [InlineData("Stra\u00dfe", "Strasse")]
    [InlineData("\u00d8rsted \u00c6", "Orsted AE")]
    [InlineData("Jose\u0301", "Jose")]
    [InlineData("\u4f60\u597d", "\u4f60\u597d")]
    [InlineData("Ada", "Ada")]
    [InlineData("", "")]
    public void Unaccented_RemovesAccentsAndSpellsOutSpecialLetters(string name, string expected) =>
        Assert.Equal(expected, NameParts.Unaccented(name));

    [Fact]
    public void Unaccented_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => NameParts.Unaccented(null!));

    [Theory]
    [InlineData("Ada Lovelace", "Lovelace, Ada")]
    [InlineData("Ada King Lovelace", "Lovelace, Ada King")]
    [InlineData("Ada", "Ada")]
    [InlineData(" Ada", " Ada")]
    [InlineData("Ada ", "Ada ")]
    [InlineData("", "")]
    public void SurnameFirst_WritesTheLastWordFirst(string name, string expected) =>
        Assert.Equal(expected, NameParts.SurnameFirst(name));

    [Fact]
    public void SurnameFirst_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => NameParts.SurnameFirst(null!));

    [Theory]
    [InlineData("Ada   Lovelace", "Ada Lovelace")]
    [InlineData("  Ada\t Lovelace  ", "Ada Lovelace")]
    [InlineData("Ada", "Ada")]
    [InlineData("   ", "")]
    [InlineData("", "")]
    public void Tidied_CollapsesWhiteSpace(string name, string expected) =>
        Assert.Equal(expected, NameParts.Tidied(name));

    [Fact]
    public void Tidied_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => NameParts.Tidied(null!));

    [Fact]
    public void Prioritised_PutsListedPeopleFirstInTheListsOrderAndKeepsTheRest()
    {
        var names = new[] { "Bo", "Ada", "Al", "Grace", "Cy" };
        Assert.Equal(["Grace", "Ada", "Al", "Bo", "Cy"], NameOrders.Prioritised(names, ["Grace", "A*"]));
        Assert.Equal(["Ada", "Al", "Grace", "Bo", "Cy"], NameOrders.Prioritised(names, ["A*", "Grace"]));
    }

    [Fact]
    public void Prioritised_PlacesEachNameUnderTheFirstEntryThatPicksItOut() =>
        Assert.Equal(["Ada", "Al", "Bo"], NameOrders.Prioritised(["Bo", "Al", "Ada"], ["Ada", "A*"]));

    [Fact]
    public void Prioritised_WithAnEntryMatchingNobody_ChangesNothing() =>
        Assert.Equal(["Bo", "Ada"], NameOrders.Prioritised(["Bo", "Ada"], ["Zed"]));

    [Fact]
    public void Prioritised_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => NameOrders.Prioritised(null!, []));
        Assert.Throws<ArgumentNullException>(() => NameOrders.Prioritised([], null!));
    }
}
